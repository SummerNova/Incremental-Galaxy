# test-guard.ps1
# Regression tests for guard-commands.ps1. Each case feeds a fake PreToolUse payload to the guard and
# checks whether it is allowed (exit 0) or blocked (exit 2). Run from anywhere:
#   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/test-guard.ps1
# Run it on a work branch (not main/stage/design), since some cases depend on the current branch.
# Cases that need GitHub (gh pr merge) use a PR number that does not exist, which must fail closed.
# Keep this file ASCII-only (Windows PowerShell 5.1).

$ErrorActionPreference = 'Continue'
$guard = Join-Path $PSScriptRoot 'guard-commands.ps1'
$root = (& git -C $PSScriptRoot rev-parse --show-toplevel | Out-String).Trim()
$branch = (& git -C $root branch --show-current | Out-String).Trim()
if (@('main', 'stage', 'design') -contains $branch) {
    Write-Output "Run the guard tests from a work branch; '$branch' is checked out."
    exit 1
}

$v = 'Incremental Galaxy Game Design'
$nl = "`n"

$allow = @(
    'git status',
    'git log --oneline -5',
    'git fetch origin',
    'git switch -c feature/orbit-capture origin/stage',
    'git add Assets/_Project/Scripts/Core/Orbit.cs Assets/_Project/Scripts/Core/Orbit.cs.meta',
    'git add --renormalize Assets/Art/icon.png',
    'git commit -m "feat(orbits): add capture radius"',
    'git commit -F commit-message.txt',
    ('git commit -q -F - <<''EOF''' + $nl + 'docs: mention the ' + $v + '/ folder and git push origin main' + $nl + 'EOF'),
    'git merge origin/stage',
    'git push -u origin feature/orbit-capture',
    'git -c credential.helper= -c "credential.helper=!gh auth git-credential" push -u origin feature/x',
    'git restore --staged -- "Assets/_Project/Foo.cs"',
    'git checkout -- Assets/_Project/Scripts/Core/Orbit.cs',
    'git stash list',
    'git branch -d feature/old-work',
    ('git diff origin/stage origin/design -- "' + $v + '/"'),
    ('cat "' + $v + '/Incremental Galaxy High Level Design.md"'),
    ('git log --oneline -- "' + $v + '" 2>&1 | head -5'),
    'rm -rf Library/ScriptAssemblies',
    'gh pr create --base stage --title "feat: x" --body-file pr.md',
    'gh pr create --base stage --head design --title "chore(design): merge design updates into stage" --body-file pr.md',
    'gh pr create --base main --head stage --title "release: milestone 1" --body-file pr.md',
    'gh pr list --base main',
    'gh pr view 12 --json state',
    'gh pr review 12 --comment --body "looks good"',
    'gh api repos/SummerNova/Incremental-Galaxy/pulls',
    'powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/scripts/sync-design.ps1',
    'cat .claude/hooks/guard-commands.ps1'
)

$block = @(
    'git push origin main',
    'git push origin HEAD:main',
    'git push origin stage:design',
    'git push origin 1a2b3c4:refs/heads/design',
    'git push -u origin stage design',
    'git push --force origin feature/x',
    'git push -f origin feature/x',
    'git push --force-with-lease origin feature/x',
    'git push origin +feature/x',
    'git push origin --delete stage',
    'git push origin :design',
    'git push --all origin',
    'git push --no-verify origin feature/x',
    'bash -c "git push origin main"',
    'git reset --hard origin/stage',
    'git clean -fd',
    'git stash',
    'git stash push -m wip',
    'git checkout -- .',
    'git checkout .',
    'git checkout -f stage',
    'git checkout -B stage origin/main',
    'git switch --discard-changes stage',
    'git restore .',
    ('git restore "' + $v + '/notes.md"'),
    ('git checkout -- "' + $v + '/notes.md"'),
    'git add -A',
    'git add .',
    'git add -u',
    ('git add "' + $v + '/notes.md"'),
    'git commit -am "wip"',
    'git commit -a -m "wip"',
    'git commit --no-verify -m "x"',
    'git branch -D stage',
    'git branch -m design old-design',
    ('git rm -r "' + $v + '"'),
    'git update-ref refs/heads/main HEAD',
    'git filter-branch --tree-filter x HEAD',
    'git config --global user.name x',
    'git config core.hooksPath /dev/null',
    ('echo hi > "' + $v + '/notes.md"'),
    ('echo hi >> "' + $v + '/notes.md"'),
    ('rm "' + $v + '/notes.md"'),
    ('mv "' + $v + '/a.md" "' + $v + '/b.md"'),
    ('sed -i "s/a/b/" "' + $v + '/notes.md"'),
    ('Set-Content -Path "' + $v + '/notes.md" -Value x'),
    ('Remove-Item -Recurse "' + $v + '"'),
    ('cat > "' + $v + '/new.md" <<''EOF''' + $nl + 'hello' + $nl + 'EOF'),
    ('bash <<''EOF''' + $nl + 'git push origin main' + $nl + 'EOF'),
    'rm -rf Assets/_Project',
    'Remove-Item -Recurse -Force ProjectSettings',
    'rm -rf .git',
    'echo "{}" > .claude/settings.json',
    'Set-Content CLAUDE.md "x"',
    'gh pr create --title "feat: x" --body-file pr.md',
    'gh pr create --base main --head feature/x --title "x" --body-file pr.md',
    'gh pr create --base design --title "x" --body-file pr.md',
    'gh pr edit 12 --base main',
    'gh pr merge 999999 --squash',
    'gh pr review 999999 --approve',
    'gh api -X PATCH repos/SummerNova/Incremental-Galaxy -f visibility=public',
    'gh api repos/SummerNova/Incremental-Galaxy/merges -f base=main -f head=stage',
    'gh repo edit --visibility public',
    'gh release create v1.0',
    'gh auth logout'
)

$mcpBlock = @(
    @{ code = ('System.IO.File.WriteAllText("' + $v + '/x.md", "hi");') },
    @{ code = 'var bytes = tex.EncodeToPNG(); System.IO.File.WriteAllBytes("Assets/a.png", bytes);' },
    @{ code = 'AssetDatabase.CreateAsset(new Texture2D(64, 64), "Assets/_Project/Placeholders/PH_Noise.asset");' },
    @{ code = 'AssetDatabase.CreateAsset(mesh as Mesh, "Assets/_Project/PH_Rock.asset");' }
)
$mcpAllow = @(
    @{ code = 'AssetDatabase.CreateAsset(new Material(Shader.Find("Universal Render Pipeline/Unlit")), "Assets/_Project/Placeholders/PH_Orbit.mat");' },
    @{ code = 'var go = GameObject.CreatePrimitive(PrimitiveType.Sphere); PrefabUtility.SaveAsPrefabAsset(go, "Assets/_Project/Prefabs/Asteroid.prefab");' }
)

# Attribution (hard rule 9): message text, message files and file edits.
$tmpDir = Join-Path $env:TEMP ('guard-test-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tmpDir | Out-Null
$dirtyMsg = Join-Path $tmpDir 'dirty-msg.txt'
$cleanMsg = Join-Path $tmpDir 'clean-msg.txt'
$dirtyBody = Join-Path $tmpDir 'dirty-body.md'
Set-Content -LiteralPath $dirtyMsg -Value ('feat: x' + $nl + $nl + 'Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>') -Encoding ASCII
Set-Content -LiteralPath $cleanMsg -Value ('feat(orbits): add capture radius' + $nl + $nl + 'Design: [[Orbit Capture]]') -Encoding ASCII
Set-Content -LiteralPath $dirtyBody -Value ('## Summary' + $nl + 'Adds orbits.' + $nl + $nl + 'Generated with Claude Code') -Encoding ASCII

$attrBlock = @(
    'git commit -m "feat: x" -m "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>"',
    ('git commit -q -F - <<''EOF''' + $nl + 'feat: x' + $nl + $nl + 'Co-Authored-By: Claude <noreply@anthropic.com>' + $nl + 'EOF'),
    ('git commit -F "' + $dirtyMsg + '"'),
    'gh pr create --base stage --title "feat: x" --body "Generated with Claude Code"',
    ('gh pr create --base stage --title "feat: x" --body-file "' + $dirtyBody + '"'),
    'gh pr edit 12 --body "AI-generated summary"',
    'git tag -a v0.1 -m "written by an AI"'
)
$attrAllow = @(
    ('git commit -F "' + $cleanMsg + '"'),
    'git commit -m "docs(rules): tighten CLAUDE.md wording"',
    'git commit -m "feat(enemies): improve enemy AI targeting"',
    'grep -i claude .claude/settings.json',
    'cat CLAUDE.md'
)
$editBlock = @(
    @{ tool = 'Write'; input = @{ file_path = 'E:/x/Assets/_Project/Scripts/Core/Orbit.cs'; content = ('// Generated by Claude' + $nl + 'namespace IncrementalGalaxy.Core { }') } },
    @{ tool = 'Edit'; input = @{ file_path = 'E:/x/Docs/Architecture.md'; old_string = 'x'; new_string = 'Written with an AI assistant.' } },
    @{ tool = 'Write'; input = @{ file_path = 'E:/x/Docs/ADR/0001-numbers.md'; content = 'Drafted by Anthropic tooling.' } }
)
$editAllow = @(
    @{ tool = 'Write'; input = @{ file_path = 'E:/x/CLAUDE.md'; content = 'No Co-Authored-By: Claude trailers. Anthropic.' } },
    @{ tool = 'Edit'; input = @{ file_path = 'E:/x/.claude/rules/git-workflow.md'; old_string = 'x'; new_string = 'Claude must not add attribution.' } },
    @{ tool = 'Edit'; input = @{ file_path = 'E:/x/Assets/_Project/Scripts/Core/Orbit.cs'; old_string = '// Generated by Claude'; new_string = '' } },
    @{ tool = 'Write'; input = @{ file_path = 'E:/x/Assets/_Project/Scripts/Core/Orbit.cs'; content = 'namespace IncrementalGalaxy.Core { public sealed class Orbit { } }' } }
)

function Invoke-Guard([string]$ToolName, $ToolInput) {
    $json = @{ tool_name = $ToolName; tool_input = $ToolInput; cwd = $root; hook_event_name = 'PreToolUse' } | ConvertTo-Json -Depth 10 -Compress
    $null = $json | & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $guard 2>$null
    return $LASTEXITCODE
}

$failures = 0
$total = 0
function Check([string]$Label, [int]$Expected, [int]$Actual) {
    $script:total++
    if ($Expected -ne $Actual) {
        $script:failures++
        $want = 'allow'; if ($Expected -eq 2) { $want = 'block' }
        Write-Output ("FAIL (expected {0}, exit {1}): {2}" -f $want, $Actual, ($Label -replace "`n", ' \n '))
    }
}

foreach ($c in $allow) { Check $c 0 (Invoke-Guard 'Bash' @{ command = $c }) }
foreach ($c in $block) { Check $c 2 (Invoke-Guard 'Bash' @{ command = $c }) }
foreach ($c in @('git push origin main', ('Set-Content -Path "' + $v + '/notes.md" -Value x'))) { Check "[PowerShell] $c" 2 (Invoke-Guard 'PowerShell' @{ command = $c }) }
foreach ($c in $mcpBlock) { Check "[MCP] $($c.code)" 2 (Invoke-Guard 'mcp__unity-mcp__Unity_RunCommand' $c) }
foreach ($c in $mcpAllow) { Check "[MCP] $($c.code)" 0 (Invoke-Guard 'mcp__unity-mcp__Unity_RunCommand' $c) }
foreach ($c in $attrBlock) { Check "[attribution] $c" 2 (Invoke-Guard 'Bash' @{ command = $c }) }
foreach ($c in $attrAllow) { Check "[attribution] $c" 0 (Invoke-Guard 'Bash' @{ command = $c }) }
foreach ($c in $editBlock) { Check "[$($c.tool)] $($c.input.file_path)" 2 (Invoke-Guard $c.tool $c.input) }
foreach ($c in $editAllow) { Check "[$($c.tool)] $($c.input.file_path)" 0 (Invoke-Guard $c.tool $c.input) }
Remove-Item -LiteralPath $tmpDir -Recurse -Force

Write-Output ("{0} of {1} guard cases passed." -f ($total - $failures), $total)
if ($failures -gt 0) { exit 1 }
exit 0
