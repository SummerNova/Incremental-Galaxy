# sync-design.ps1
# Fast-forwards the designer's `design` branch to `stage`, so the design branch always has the latest
# code. It never creates a commit and never force-pushes: if design has commits stage lacks, it stops
# and says to merge design into stage first (PR design -> stage with a merge commit).
#
# Usage (from the project root):
#   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/scripts/sync-design.ps1 [-DryRun]
# Keep this file ASCII-only (Windows PowerShell 5.1).

param([switch]$DryRun)

$ErrorActionPreference = 'Continue'
$env:GIT_TERMINAL_PROMPT = '0'
$env:GCM_INTERACTIVE = 'never'

$root = (& git rev-parse --show-toplevel 2>$null | Out-String).Trim()
if (-not $root) { Write-Output 'SYNC ABORTED: not inside the git repository.'; exit 1 }

# Use the gh CLI login for GitHub auth so no credential window opens.
$auth = @('-c', 'credential.helper=', '-c', 'credential.helper=!gh auth git-credential')

function Invoke-GitCommand([string[]]$GitArgs) {
    $out = & git.exe -C $root @GitArgs 2>&1
    return [pscustomobject]@{ Code = $LASTEXITCODE; Out = (($out | Out-String).Trim()) }
}
function Fail([string]$Message) { Write-Output "SYNC ABORTED: $Message"; exit 1 }

$fetch = Invoke-GitCommand ($auth + @('fetch', '--quiet', 'origin'))
if ($fetch.Code -ne 0) { Fail "git fetch failed: $($fetch.Out)" }

foreach ($ref in @('origin/stage', 'origin/design')) {
    if ((Invoke-GitCommand @('rev-parse', '-q', '--verify', $ref)).Code -ne 0) { Fail "$ref does not exist." }
}
$stage = (Invoke-GitCommand @('rev-parse', 'origin/stage')).Out
$design = (Invoke-GitCommand @('rev-parse', 'origin/design')).Out

# The designer's unpushed local commits must never be left behind or overwritten.
$hasLocalDesign = (Invoke-GitCommand @('rev-parse', '-q', '--verify', 'refs/heads/design')).Code -eq 0
if ($hasLocalDesign) {
    $ahead = [int](Invoke-GitCommand @('rev-list', '--count', 'origin/design..refs/heads/design')).Out
    if ($ahead -gt 0) { Fail "local 'design' has $ahead commit(s) that are not on origin. Ask the designer to push them, then rerun." }
}

if ($stage -eq $design) { Write-Output 'design is already up to date with stage.'; exit 0 }

if ((Invoke-GitCommand @('merge-base', '--is-ancestor', 'origin/design', 'origin/stage')).Code -ne 0) {
    $n = (Invoke-GitCommand @('rev-list', '--count', 'origin/stage..origin/design')).Out
    Fail "origin/design has $n commit(s) that are not in stage. Merge design into stage first (gh pr create --base stage --head design, then gh pr merge <n> --merge), and rerun."
}

$behind = (Invoke-GitCommand @('rev-list', '--count', 'origin/design..origin/stage')).Out
if ($DryRun) { Write-Output "Would fast-forward design by $behind commit(s): $design -> $stage"; exit 0 }

$push = Invoke-GitCommand ($auth + @('push', 'origin', "$($stage):refs/heads/design"))
if ($push.Code -ne 0) { Fail "push was rejected (no force is ever used): $($push.Out)" }
Write-Output "origin/design fast-forwarded by $behind commit(s) to $stage."

# Bring the local design branch along, but never touch it while it is checked out (the designer's).
if ($hasLocalDesign) {
    $current = (Invoke-GitCommand @('branch', '--show-current')).Out
    if ($current -eq 'design') {
        Write-Output "design is checked out here, so the local branch was left alone. The designer can run: git pull --ff-only"
    } else {
        $local = Invoke-GitCommand @('fetch', '.', 'refs/remotes/origin/design:refs/heads/design')
        if ($local.Code -eq 0) { Write-Output 'local design fast-forwarded too.' }
        else { Write-Output "local design was not updated: $($local.Out)" }
    }
}
exit 0
