# session-context.ps1
# Claude Code SessionStart hook. Prints the git state Claude needs before starting work: the current
# branch, the designer's uncommitted vault edits, and whether design and stage need syncing.
# Keep this file ASCII-only (Windows PowerShell 5.1).

$ErrorActionPreference = 'Continue'
$env:GIT_TERMINAL_PROMPT = '0'
$env:GCM_INTERACTIVE = 'never'

$root = $env:CLAUDE_PROJECT_DIR
if ([string]::IsNullOrWhiteSpace($root)) { $root = (Get-Location).Path }
$vault = 'Incremental Galaxy Game Design'

function G([string[]]$GitArgs) {
    $out = & git -C $root @GitArgs 2>$null
    return (($out | Out-String).Trim())
}
function Count-Lines([string]$Text) {
    if (-not $Text) { return 0 }
    return @($Text -split "`r?`n" | Where-Object { $_ }).Count
}

# Refresh remote refs with the gh login, without ever hanging the session start.
$fetchNote = ''
try {
    $argLine = "-C `"$root`" -c credential.helper= -c `"credential.helper=!gh auth git-credential`" fetch --quiet --prune origin"
    $p = Start-Process -FilePath 'git' -ArgumentList $argLine -NoNewWindow -PassThru
    if (-not $p.WaitForExit(15000)) {
        try { $p.Kill() } catch { }
        $fetchNote = ' (fetch timed out: remote info may be stale)'
    }
} catch {
    $fetchNote = ' (fetch failed: remote info may be stale)'
}

$lines = New-Object System.Collections.Generic.List[string]
$branch = G @('branch', '--show-current')
$lines.Add("[Project git context$fetchNote]")
$lines.Add("Current branch: $branch")

if ($branch -eq 'design') {
    $lines.Add("WARNING: 'design' is checked out. The designer may be mid-commit: ask the user before switching branches, and never commit here.")
} elseif ($branch -eq 'main') {
    $lines.Add("WARNING: 'main' is checked out. Never commit here; switch to stage or a work branch.")
}

$vaultChanges = Count-Lines (G @('status', '--porcelain', '--', $vault))
if ($vaultChanges -gt 0) {
    $lines.Add("The designer has $vaultChanges uncommitted change(s) in the vault. Leave them exactly as they are: never stage, stash, restore or overwrite them.")
}
$otherChanges = Count-Lines (G @('status', '--porcelain', '--', '.', ":(exclude)$vault"))
if ($otherChanges -gt 0) { $lines.Add("Uncommitted changes outside the vault: $otherChanges path(s). Check git status before switching branches.") }

$designAhead = [int](G @('rev-list', '--count', 'origin/stage..origin/design'))
$stageAhead = [int](G @('rev-list', '--count', 'origin/design..origin/stage'))
$mainBehind = [int](G @('rev-list', '--count', 'origin/main..origin/stage'))

if ($designAhead -gt 0) {
    $lines.Add("origin/design has $designAhead new commit(s) not in stage: pull design into stage (git-workflow.md) and review the vault diff before new work.")
} elseif ($stageAhead -gt 0) {
    $lines.Add("design is $stageAhead commit(s) behind stage: run the design sync script.")
}
if ($mainBehind -gt 0) {
    $lines.Add("stage is $mainBehind commit(s) ahead of main. Check for an open release PR: gh pr list --base main")
}

Write-Output ($lines -join "`n")
exit 0
