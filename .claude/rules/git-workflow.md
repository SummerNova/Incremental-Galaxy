# Git workflow

## Work branches
- Name them `<type>/<short-kebab-description>`, where the type is one of `feature`, `fix`, `refactor`, `chore`, `docs`, or `test`. For example: `feature/orbit-capture`. One concern per branch.
- Always branch from a fresh `origin/stage`: `git fetch origin`, then `git switch -c feature/x origin/stage`.
- To pick up newer stage work, run `git merge origin/stage` into your branch. Never rebase a pushed branch (force pushes are blocked). The squash merge into stage tidies the history anyway.

## Commits
- Use Conventional Commits: `type(scope): imperative summary`, at most 72 characters. Types: `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `chore`, `build`. The scope is the system name, such as `orbits`, `economy`, or `save`.
- The body explains *why* and names the design notes it implements, for example `Design: [[Orbit Capture]]`.
- No attribution trailers, footers, or AI mentions in commit messages, PR titles, or PR bodies (hard rule 9). The guard checks the message text and any `-F`/`--body-file` file.
- Stage explicit paths only. Never use `git add -A`, `git add .`, `git add -u`, or `git commit -a`, because the working tree can hold the designer's uncommitted vault edits.
- Every commit must compile. Commit each `.meta` file together with its asset.
- Binaries go through LFS automatically (see `.gitattributes`). After adding a new binary type, check `git lfs ls-files`.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, build output, or IDE files.

## PRs into stage (you merge these)
1. **Update.** Run `git fetch origin` and `git merge origin/stage`. Then re-check the Definition of Done.
2. **Open.** Push the branch, then run `gh pr create --base stage --title "<conventional title>" --body-file <file>`. The body follows `.github/pull_request_template.md`. Always pass `--base` explicitly.
3. **Self-review.** Read the whole `gh pr diff` as a strict reviewer would. Check correctness, SOLID, tests, naming, and that there are no vault, art, or unrelated changes. Fix anything you find before merging. GitHub won't let you approve your own PR, so this self-review is the approval.
4. **Merge.** Run `gh pr merge <number> --squash --delete-branch`.
5. **Sync design** (see below).

## Pulling design updates (design -> stage)
Do this at the start of every task, and whenever the user says the design changed.
1. Run `git fetch origin`. Then `git log --oneline origin/stage..origin/design` lists the new design commits.
2. If there are any, run `gh pr create --base stage --head design --title "chore(design): merge design updates into stage" --body-file <file>`, then `gh pr merge <number> --merge`. Always use a **merge commit**. A squash or rebase would make `design` diverge from `stage` and break the fast-forward sync. Never pass `--delete-branch` here.
3. Read what changed, using `git diff <old design sha> origin/design -- "Incremental Galaxy Game Design/"`. Tell the user which features the change affects.
4. Resolving conflicts:
   - In vault files, the design version always wins.
   - In code files (the designer changed code), stop and ask.

## Keeping design up to date (stage -> design)
After every merge into stage, run:

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/scripts/sync-design.ps1
```

The script fast-forwards `design` to `stage` without creating a commit or force-pushing.
- If it reports that `design` has commits that aren't in `stage`, pull design into stage first (above) and rerun it.
- If it reports unpushed local `design` commits, tell the user and stop.

## Releases (stage -> main)
- Open a release PR when stage reaches a milestone the user wants to test or ship, or when the user asks. Use `gh pr create --base main --head stage --body-file <file>`. The body summarizes everything since the last merge into main: features, fixes, the design notes covered, and known issues.
- Never merge, approve, or auto-merge it. Tell the user it's ready, and remind them to use **"Create a merge commit"**. A squash or rebase there would make `main` and `stage` diverge.
- Fixes for `main` go through `stage` like everything else.

## Never
- Commit, merge, rebase, reset, or cherry-pick on `main` or `design`.
- Push to `main` or `design`, except through the sync script.
- Force-push (`--force`, `--force-with-lease`, `+refspec`) anywhere.
- Run `git reset --hard`, `git clean`, `git stash`, `git checkout -- .`, `git restore .`, or `git switch --discard-changes`. They can destroy the designer's uncommitted vault work.
- Delete or rename `main`, `stage`, or `design`.
- Run a delete in the background or queue it to run later. Look at what is there first, then delete it in the foreground.
- Use `gh` to change repo settings, branch protection, secrets, auth, or releases, or to write to `gh api`.

## Sharing the working folder with the designer
The designer edits the vault in this same folder.
- If `design` is checked out when you start, the designer may be in the middle of a commit. Ask before switching branches.
- If a checkout, switch, or merge fails because of uncommitted vault changes, stop and tell the user. Never stash or discard those changes.
- Your branch switches change which files Obsidian shows. That's expected and harmless, as long as nothing gets discarded.
