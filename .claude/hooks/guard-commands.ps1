# guard-commands.ps1
# Claude Code PreToolUse hook for the Bash, PowerShell and Unity MCP RunCommand tools.
# Blocks commands that would break the project's git, design-vault and art rules (see CLAUDE.md).
# Exit code 2 blocks the call and shows stderr to Claude; exit code 0 leaves the decision to the
# normal permission flow. Test every change with .claude/hooks/test-guard.ps1.
# Keep this file ASCII-only: Windows PowerShell 5.1 reads BOM-less scripts in the ANSI code page.

$ErrorActionPreference = 'Continue'

$VaultName = 'Incremental Galaxy Game Design'
$VaultRx = '(?i)Incremental[\\\s]*Galaxy[\\\s]*Game[\\\s]*Design'
$ProtectedBranches = @('main', 'design')           # never commit, merge or push here
$SharedBranches = @('main', 'stage', 'design')     # never delete, rename, reset or force
$script:InterpreterRx = '(?i)(^|[\s;|&(])(bash|sh|zsh|dash|powershell(\.exe)?|pwsh|cmd(\.exe)?|python\d*(\.exe)?|py|node|perl|ruby|eval|source|xargs|iex|Invoke-Expression)(\s|$)'

function Block([string]$Reason) {
    [Console]::Error.WriteLine("Blocked by the project guard (.claude/hooks/guard-commands.ps1): $Reason")
    [Console]::Error.WriteLine('Do not work around this. If the task really needs it, stop and ask the user.')
    exit 2
}

try {
    $payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
} catch {
    exit 0
}
$toolName = [string]$payload.tool_name

$workDir = [string]$payload.cwd
if ([string]::IsNullOrWhiteSpace($workDir) -or -not (Test-Path -LiteralPath $workDir)) { $workDir = $env:CLAUDE_PROJECT_DIR }
if ([string]::IsNullOrWhiteSpace($workDir)) { $workDir = (Get-Location).Path }

# ---------------------------------------------------------------- attribution (hard rule 9)

$AttributionPatterns = @(
    '(?i)co-authored-by:[^\r\n]*(claude|anthropic|openai|chatgpt|copilot|gemini|cursor|\bai\b|\bllm\b)',
    '(?i)noreply@anthropic\.com',
    '(?i)\b(generated|written|created|authored|made|built|assisted|produced|drafted)\s+(with|by|using|via)\s+(an?\s+)?(claude|anthropic|chatgpt|openai|copilot|gemini|cursor|ai\b|llm|artificial intelligence)',
    '(?i)\b(ai|llm)[- ](generated|assisted|written|authored|created|drafted)\b',
    '(?i)(?<![.\w/\\$-])claude\b(?!(\.local)?\.md)',
    '(?i)\banthropic\b',
    '🤖'
)
$AttributionMessage = 'no attribution (hard rule 9): commits, PRs, code, docs and the vault must not credit Claude, Anthropic or AI in any form - no Co-Authored-By trailers, "Generated with" footers or AI mentions. Remove it and retry.'
function Test-Attribution([string]$Text) {
    if ([string]::IsNullOrEmpty($Text)) { return $false }
    foreach ($p in $AttributionPatterns) { if ($Text -match $p) { return $true } }
    return $false
}

# File edits: scan only the new text (removing attribution must stay possible). The rules files
# themselves (CLAUDE.md, .claude/) name the tool and are exempt.
if ($toolName -in @('Write', 'Edit', 'MultiEdit', 'NotebookEdit')) {
    $path = [string]$payload.tool_input.file_path
    if (-not $path) { $path = [string]$payload.tool_input.notebook_path }
    if ($path -match '(?i)(^|[\\/])CLAUDE(\.local)?\.md$' -or $path -match '(?i)(^|[\\/])\.claude([\\/]|$)') { exit 0 }
    $texts = New-Object System.Collections.Generic.List[string]
    foreach ($field in @('content', 'new_string', 'new_source')) {
        $val = $payload.tool_input.$field
        if ($val) { $texts.Add([string]$val) }
    }
    if ($payload.tool_input.edits) {
        foreach ($e in $payload.tool_input.edits) { if ($e.new_string) { $texts.Add([string]$e.new_string) } }
    }
    foreach ($t in $texts) { if (Test-Attribution $t) { Block $AttributionMessage } }
    exit 0
}

# ---------------------------------------------------------------- Unity MCP editor code

if ($toolName -like 'mcp__unity-mcp__*') {
    $code = $payload.tool_input | ConvertTo-Json -Depth 20 -Compress
    if (Test-Attribution $code) { Block $AttributionMessage }
    $fileWrites = '(?i)(File|Directory)\.(Write|Append|Create|Delete|Move|Copy|Replace)|AssetDatabase\.(CreateAsset|DeleteAsset|MoveAsset|RenameAsset|CopyAsset|CreateFolder|MoveAssetToTrash)|StreamWriter|FileStream|FileUtil\.'
    if ($code -match $VaultRx -and $code -match $fileWrites) { Block "editor code must not write in '$VaultName/', the designer's read-only vault." }
    if ($code -match '(?i)EncodeTo(PNG|JPG|TGA|EXR)') { Block 'encoding textures to image files is art creation, which is not allowed.' }
    if ($code -match '(?i)\.(png|jpe?g|tga|psd|exr|hdr|tiff?|bmp|gif|svg|webp|fbx|obj|blend|wav|mp3|ogg|aiff?|ttf|otf|mp4|mov)\b' -and $code -match $fileWrites) { Block 'writing image, model, audio, font or video files is art creation, which is not allowed.' }
    if ($code -match '(?i)CreateAsset\s*\(\s*[^,]*\b(Texture2D|Texture3D|Texture2DArray|Cubemap|RenderTexture|Sprite|Mesh|AudioClip|AnimationClip|Font|TMP_FontAsset)\b') { Block 'creating texture, sprite, mesh, audio, animation or font assets is art creation, which is not allowed.' }
    exit 0
}

$command = [string]$payload.tool_input.command
if ([string]::IsNullOrWhiteSpace($command)) { exit 0 }

# ---------------------------------------------------------------- helpers

function Invoke-Git([string[]]$GitArgs) {
    $out = & git -C $workDir @GitArgs 2>$null
    return [pscustomobject]@{ Code = $LASTEXITCODE; Out = (($out | Out-String).Trim()) }
}

$script:currentBranch = $null
function Get-CurrentBranch {
    if ($null -eq $script:currentBranch) { $script:currentBranch = (Invoke-Git @('branch', '--show-current')).Out }
    return $script:currentBranch
}

function Test-InMerge { return ((Invoke-Git @('rev-parse', '-q', '--verify', 'MERGE_HEAD')).Code -eq 0) }

function Test-AnyToken([string[]]$Tokens, [string]$Pattern) {
    foreach ($t in $Tokens) { if ($t -match $Pattern) { return $true } }
    return $false
}

function Split-Tokens([string]$Text) {
    $list = New-Object System.Collections.Generic.List[string]
    foreach ($m in [regex]::Matches($Text, '"([^"]*)"|''([^'']*)''|(\S+)')) {
        if ($m.Groups[1].Success) { $list.Add($m.Groups[1].Value) }
        elseif ($m.Groups[2].Success) { $list.Add($m.Groups[2].Value) }
        else { $list.Add($m.Groups[3].Value.Trim('"', "'", '`', ')', '(')) }
    }
    return , $list.ToArray()
}

function Get-OptionValue([string[]]$Tokens, [string[]]$Names) {
    for ($i = 0; $i -lt $Tokens.Count; $i++) {
        foreach ($n in $Names) {
            if ($Tokens[$i] -eq $n -and ($i + 1) -lt $Tokens.Count) { return $Tokens[$i + 1] }
            if ($Tokens[$i].StartsWith("$n=")) { return $Tokens[$i].Substring($n.Length + 1) }
        }
    }
    return $null
}

function Get-Rest([string[]]$Tokens, [int]$From) {
    if ($Tokens.Count -le $From) { return , @() }
    return , $Tokens[$From..($Tokens.Count - 1)]
}

# Prose (heredoc bodies, here-strings, -m/--title/--body values) is data, not commands, so it is
# blanked out before scanning. Heredocs fed to a shell or interpreter are kept: they are commands.
function Remove-InlineText([string]$Text) {
    $heredoc = '(?ms)^([^\n]*?)(<<-?[ \t]*[''"]?(\w+)[''"]?[^\n]*\n)(.*?\n)?[ \t]*\3[ \t]*$'
    $Text = [regex]::Replace($Text, $heredoc, {
            param($m)
            if ($m.Groups[1].Value -match $script:InterpreterRx) { return $m.Value }
            return $m.Groups[1].Value + $m.Groups[2].Value + 'TEXT'
        })
    $Text = [regex]::Replace($Text, "(?s)@'\r?\n.*?\r?\n'@", "@'TEXT'@")
    $Text = [regex]::Replace($Text, '(?s)@"\r?\n.*?\r?\n"@', '@"TEXT"@')
    $Text = [regex]::Replace($Text, '(?i)(\s(?:-m|--message|--title|--body|--subject|-t|-b))(\s+|=)("[^"]*"|''[^'']*'')', '$1 "TEXT"')
    return $Text
}

# A command "writes" if it redirects output, or uses a file-changing command or cmdlet.
$WritePatterns = @(
    '(?<![0-9&>=\-])>{1,2}(?![&>=])',
    '(^|[\s;|&(`"''])(tee|touch|mkdir|md|rmdir|rd|rm|mv|cp|truncate|dd|install|ln|chmod|chown|unlink|rsync|del|erase|move|copy|ren|ni|ri|mi|ci|cpi|sc|ac|rni)(?=\s)',
    '\bsed\b[^|;&]*\s(-[A-Za-z]*i|--in-place)',
    '\bperl\b[^|;&]*\s-[A-Za-z]*i',
    '(?i)\b(Set-Content|Add-Content|Out-File|New-Item|Remove-Item|Move-Item|Copy-Item|Rename-Item|Clear-Content|Clear-Item|Set-Item|Expand-Archive|Compress-Archive|Tee-Object|Export-[A-Za-z]+)\b',
    '(?i)\[(System\.)?IO\.(File|Directory|FileInfo|DirectoryInfo)\]::\s*(Write|Append|Create|Delete|Move|Copy|Replace|Open)'
)
function Test-Writes([string]$Text) {
    foreach ($p in $WritePatterns) { if ($Text -match $p) { return $true } }
    return $false
}

$scan = Remove-InlineText $command

# ---------------------------------------------------------------- attribution in commit / PR text

$textCommandRx = '(?i)(\bgit(\.exe)?\b[^\r\n;&|]*\b(commit|commit-tree|tag|notes|merge)\b|\bgh(\.exe)?\b[^\r\n;&|]*\b(pr|issue|release)\s+(create|edit|comment|review|merge)\b)'
if ($scan -match $textCommandRx) {
    $texts = New-Object System.Collections.Generic.List[string]
    $texts.Add($command)
    foreach ($m in [regex]::Matches($command, '(?:^|\s)(?:-F|--file|--body-file)(?:\s+|=)("[^"]+"|''[^'']+''|\S+)')) {
        $p = $m.Groups[1].Value.Trim('"', "'")
        if ($p -eq '-') { continue }
        if ($p -match '^/([a-zA-Z])/(.*)$') { $p = "$($Matches[1]):/$($Matches[2])" }
        if (-not [System.IO.Path]::IsPathRooted($p)) { $p = Join-Path $workDir $p }
        if (Test-Path -LiteralPath $p -PathType Leaf) { try { $texts.Add([System.IO.File]::ReadAllText($p)) } catch { } }
    }
    foreach ($t in $texts) { if (Test-Attribution $t) { Block $AttributionMessage } }
}

# ---------------------------------------------------------------- whole-command checks

if ($scan -match $VaultRx -and (Test-Writes $scan)) {
    Block "this command looks like it writes in '$VaultName/', the designer's read-only vault. Read vault notes with the Read tool. If the vault path only appears in commit or PR text, put that text in a file (git commit -F, gh pr create --body-file)."
}

$recursiveDelete = '(?i)((^|[\s;|&(])rm\s+(-[A-Za-z]*[rR][A-Za-z]*|--recursive)(\s|$)|Remove-Item\b[^;|&]*-Recurse|(^|[\s;|&(])(rd|rmdir)\s+/[sS])'
$keyFolders = '(?i)(^|[\s"''/\\])(Assets|ProjectSettings|Packages|Docs|\.git|\.claude|\.github)([\s"''/\\]|$)'
if ($scan -match $recursiveDelete -and $scan -match $keyFolders) {
    Block 'recursive deletes touching Assets/, ProjectSettings/, Packages/, Docs/, .git/, .claude/ or .github/ are not allowed. Delete assets through Unity, and ask the user first.'
}

if ($scan -match '(?i)(\.claude[\\/]+(settings(\.local)?\.json|hooks|scripts|rules)|CLAUDE(\.local)?\.md)' -and (Test-Writes $scan)) {
    Block 'rules, hooks and settings change only through the Edit tool (which asks the user), never through the shell.'
}

# ---------------------------------------------------------------- per-segment git / gh checks

$segments = $scan -split '&&|\|\||;|\||\r?\n'

foreach ($segment in $segments) {
    $seg = $segment.Trim()
    if (-not $seg) { continue }

    # ---- git
    $gm = [regex]::Match($seg, '(?:^|[\s(&;/\\"''`])git(?:\.exe)?\s+(.+)$')
    if ($gm.Success) {
        $tokens = Split-Tokens $gm.Groups[1].Value
        $i = 0
        while ($i -lt $tokens.Count) {
            $t = $tokens[$i]
            if ($t -eq '-C' -or $t -eq '-c') { $i += 2; continue }
            if ($t -match '^(--no-pager|-P|-p|--paginate|--bare|--literal-pathspecs|--no-replace-objects|--git-dir=.*|--work-tree=.*|--namespace=.*)$') { $i++; continue }
            break
        }
        if ($i -lt $tokens.Count) {
            $sub = $tokens[$i]
            $a = Get-Rest $tokens ($i + 1)
            $argText = $a -join ' '
            $branch = $null

            switch ($sub) {
                'push' {
                    if (Test-AnyToken $a '^--no-verify$') { Block 'git push --no-verify skips git hooks (LFS uploads depend on them).' }
                    if (Test-AnyToken $a '^(--force|--force-with-lease.*|--force-if-includes|-[A-Za-z]*f[A-Za-z]*)$') { Block 'force pushes are not allowed. Merge origin/stage into your branch instead of rebasing.' }
                    if (Test-AnyToken $a '^(--all|--mirror|--prune)$') { Block 'git push --all/--mirror/--prune can touch protected branches.' }
                    $isDelete = Test-AnyToken $a '^(-d|--delete)$'
                    $positional = @($a | Where-Object { $_ -notmatch '^-' })
                    $refspecs = Get-Rest $positional 1
                    foreach ($r in $refspecs) {
                        if ($r.StartsWith('+')) { Block "force refspec '$r' is not allowed." }
                        $dst = $r
                        if ($r.Contains(':')) { $dst = $r.Substring($r.LastIndexOf(':') + 1) }
                        $dst = $dst -replace '^refs/heads/', ''
                        if (($isDelete -or $r.StartsWith(':')) -and ($SharedBranches -contains $dst)) { Block "deleting the '$dst' branch is not allowed." }
                        if ($r -eq 'HEAD') { $dst = Get-CurrentBranch }
                        if ($ProtectedBranches -contains $dst) { Block "pushing to '$dst' is not allowed. main changes only through a stage -> main PR the user merges; design only through .claude/scripts/sync-design.ps1." }
                    }
                    if ($refspecs.Count -eq 0) {
                        $branch = Get-CurrentBranch
                        if ($ProtectedBranches -contains $branch) { Block "'$branch' is checked out, and pushing it is not allowed." }
                    }
                }
                'commit' {
                    $branch = Get-CurrentBranch
                    if ($ProtectedBranches -contains $branch) { Block "committing on '$branch' is not allowed. Work on a branch made from origin/stage." }
                    if (Test-AnyToken $a '^(--no-verify|-n)$') { Block 'git commit --no-verify skips git hooks.' }
                    if (Test-AnyToken $a '^(--all|-[A-Za-z]*a[A-Za-z]*)$') { Block 'git commit -a stages every tracked change, including the designer''s vault edits. Stage explicit paths with git add <path>.' }
                    $staged = Invoke-Git @('diff', '--cached', '--name-only', '--', $VaultName)
                    if ($staged.Out) {
                        if (-not (Test-InMerge)) { Block "the commit would include changes in '$VaultName/'. Unstage them with: git restore --staged -- `"$VaultName`"" }
                        foreach ($f in ($staged.Out -split "`r?`n")) {
                            if (-not $f) { continue }
                            $same = Invoke-Git @('diff', '--cached', '--quiet', 'MERGE_HEAD', '--', $f)
                            if ($same.Code -ne 0) { Block "this merge changes vault file '$f' beyond what the merged branches contain. Take the design branch's version." }
                        }
                    }
                }
                { $_ -in @('merge', 'rebase', 'cherry-pick', 'revert', 'am', 'pull') } {
                    $branch = Get-CurrentBranch
                    $harmless = Test-AnyToken $a '^(--ff-only|--abort|--quit|--continue)$'
                    if (($ProtectedBranches -contains $branch) -and -not $harmless) { Block "'git $sub' on '$branch' would add commits to a protected branch. Only fast-forward updates (--ff-only) are allowed there." }
                    if ($sub -eq 'rebase' -and $branch -eq 'stage' -and -not $harmless) { Block 'rebasing stage rewrites shared history.' }
                }
                'reset' {
                    if (Test-AnyToken $a '^(--hard|--merge|--keep)$') { Block 'git reset --hard/--merge/--keep can discard uncommitted work, including the designer''s vault edits.' }
                    $branch = Get-CurrentBranch
                    if ($SharedBranches -contains $branch) { Block "git reset on '$branch' is not allowed. Use git restore --staged <path> to unstage." }
                }
                'clean' { Block 'git clean deletes untracked files, which can include the designer''s new vault notes.' }
                'stash' {
                    $first = ''
                    if ($a.Count -gt 0) { $first = $a[0] }
                    if ($first -notin @('list', 'show')) { Block 'git stash would sweep up the designer''s uncommitted vault edits. Commit your work on your own branch instead.' }
                }
                'checkout' {
                    if (Test-AnyToken $a '^(-f|--force|--overwrite-ignore)$') { Block 'git checkout --force discards uncommitted changes.' }
                    if (Test-AnyToken $a '^(\.|:/|\*|\./)$') { Block 'git checkout . discards every working-tree change, including the designer''s.' }
                    $newBranch = Get-OptionValue $a @('-B')
                    if ($newBranch -and ($SharedBranches -contains $newBranch)) { Block "git checkout -B would reset '$newBranch'." }
                    if ($argText -match $VaultRx -and -not (Test-InMerge)) { Block 'checking out vault paths would overwrite the designer''s work.' }
                }
                'switch' {
                    if (Test-AnyToken $a '^(-f|--force|--discard-changes)$') { Block 'git switch --discard-changes/--force discards uncommitted changes.' }
                    $forced = Get-OptionValue $a @('-C', '--force-create')
                    if ($forced -and ($SharedBranches -contains $forced)) { Block "git switch -C would reset '$forced'." }
                }
                'restore' {
                    $onlyIndex = (Test-AnyToken $a '^(-S|--staged)$') -and -not (Test-AnyToken $a '^(-W|--worktree)$')
                    if (-not $onlyIndex) {
                        if (Test-AnyToken $a '^(\.|:/|\*|\./)$') { Block 'git restore . discards every working-tree change, including the designer''s.' }
                        if ($argText -match $VaultRx -and -not (Test-InMerge)) { Block 'restoring vault paths would overwrite the designer''s work.' }
                    }
                }
                'branch' {
                    if (Test-AnyToken $a '^(-d|-D|--delete|-m|-M|--move|-c|-C|--copy|-f|--force)$') {
                        foreach ($t in $a) { if ($SharedBranches -contains $t) { Block "deleting, renaming or force-moving '$t' is not allowed." } }
                    }
                }
                'add' {
                    if (Test-AnyToken $a '^(-A|--all|-u|--update|--no-ignore-removal|\.|:/|\*|\./)$') { Block 'stage explicit paths only (no -A, -u or .): the working tree can hold the designer''s uncommitted vault edits.' }
                    if ($argText -match $VaultRx -and -not (Test-InMerge)) { Block "staging files in '$VaultName/' is not allowed." }
                }
                { $_ -in @('rm', 'mv') } {
                    if ($argText -match $VaultRx) { Block "git $sub on vault files is not allowed." }
                }
                { $_ -in @('update-ref', 'filter-branch', 'filter-repo', 'replace', 'symbolic-ref') } { Block "'git $sub' rewrites refs or history directly." }
                'reflog' { if (Test-AnyToken $a '^(expire|delete)$') { Block 'expiring or deleting reflog entries is not allowed.' } }
                'tag' { if (Test-AnyToken $a '^(-d|--delete|-f|--force)$') { Block 'deleting or moving tags is not allowed.' } }
                'config' {
                    if (Test-AnyToken $a '^(--global|--system)$') { Block 'changing global or system git config is the user''s call.' }
                    if ($argText -match '(?i)core\.hooksPath') { Block 'changing core.hooksPath is not allowed.' }
                }
            }
        }
    }

    # ---- gh
    $hm = [regex]::Match($seg, '(?:^|[\s(&;/\\"''`])gh(?:\.exe)?\s+(.+)$')
    if ($hm.Success) {
        $g = Split-Tokens $hm.Groups[1].Value
        if ($g.Count -lt 1) { continue }
        $area = $g[0]
        $verb = ''
        if ($g.Count -gt 1) { $verb = $g[1] }
        $rest = Get-Rest $g 2

        if ($area -eq 'pr' -and $verb -in @('merge', 'review')) {
            if ($verb -eq 'review' -and -not (Test-AnyToken $rest '^(--approve|-a)$')) { continue }
            $selector = @()
            if ($rest.Count -gt 0 -and $rest[0] -notmatch '^-') { $selector = @($rest[0]) }
            $viewArgs = @('pr', 'view') + $selector + @('--json', 'baseRefName,headRefName')
            Push-Location -LiteralPath $workDir
            $out = & gh @viewArgs 2>$null
            $ghCode = $LASTEXITCODE
            Pop-Location
            $pr = $null
            if ($ghCode -eq 0 -and $out) { try { $pr = ($out | Out-String) | ConvertFrom-Json } catch { $pr = $null } }
            if ($null -eq $pr) { Block "could not determine this PR's base branch; pass the PR number explicitly (gh pr $verb <number>)." }
            if ($ProtectedBranches -contains $pr.baseRefName) { Block "PRs into '$($pr.baseRefName)' are approved and merged by the user only." }
            if ($verb -eq 'merge') {
                if (Test-AnyToken $rest '^(--admin|--auto)$') { Block 'gh pr merge --admin/--auto is not allowed.' }
                if ($SharedBranches -contains $pr.headRefName -and (Test-AnyToken $rest '^(--delete-branch|-d)$')) { Block "never delete the '$($pr.headRefName)' branch." }
                if ($pr.headRefName -eq 'design' -and -not (Test-AnyToken $rest '^(--merge|-m)$')) { Block 'design -> stage must merge with --merge (a merge commit). Squash or rebase would break the design fast-forward sync.' }
            }
        }
        elseif ($area -eq 'pr' -and $verb -eq 'create') {
            $base = Get-OptionValue $rest @('--base', '-B')
            if (-not $base) { Block 'always pass --base explicitly (stage for work PRs, main only for the stage -> main release PR).' }
            $head = Get-OptionValue $rest @('--head', '-H')
            if (-not $head) { $head = Get-CurrentBranch }
            if ($base -eq 'design') { Block 'never open PRs into design; it only fast-forwards to stage.' }
            if ($base -eq 'main' -and $head -ne 'stage') { Block 'PRs into main must come from stage.' }
        }
        elseif ($area -eq 'pr' -and $verb -eq 'edit') {
            $base = Get-OptionValue $rest @('--base', '-B')
            if ($base -and ($ProtectedBranches -contains $base)) { Block "retargeting a PR to '$base' is not allowed." }
        }
        elseif ($area -eq 'api') {
            $method = Get-OptionValue $g @('-X', '--method')
            $writes = ($method -and $method -notmatch '^(?i)GET$') -or (Test-AnyToken $g '^(-f|-F|--field|--raw-field|--input)$')
            if ($writes) { Block 'gh api writes are not allowed; use gh pr commands, or ask the user.' }
        }
        elseif ($area -eq 'repo' -and $verb -in @('edit', 'delete', 'rename', 'archive', 'unarchive', 'sync')) { Block "gh repo $verb changes repository settings; that is the user's call." }
        elseif ($area -eq 'release' -and $verb -in @('create', 'delete', 'edit', 'upload', 'delete-asset')) { Block 'releases are the user''s call.' }
        elseif ($area -in @('secret', 'variable', 'ruleset') -and $verb -in @('set', 'delete', 'remove', 'create', 'edit')) { Block "gh $area changes are the user's call." }
        elseif ($area -eq 'auth' -and $verb -in @('login', 'logout', 'refresh', 'switch', 'setup-git', 'token')) { Block 'gh auth changes are the user''s call.' }
    }
}

exit 0
