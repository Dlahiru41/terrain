# 🚀 Quick Git Commands Reference

## First-Time Setup

```bash
# Navigate to project
cd "C:\Users\dlahi\Section_2"

# Initialize Git
git init

# Add all files
git add .

# First commit
git commit -m "Initial commit: Procedural Terrain Generation System"

# Add remote (replace with your URL)
git remote add origin https://github.com/yourusername/terrain-generation.git

# Push to GitHub
git push -u origin main
```

---

## Daily Commands

| Command | What It Does |
|---------|--------------|
| `git status` | See what's changed |
| `git add .` | Stage all changes |
| `git add filename.cs` | Stage specific file |
| `git commit -m "message"` | Commit with message |
| `git push` | Upload to remote |
| `git pull` | Download latest |
| `git log --oneline` | View history |

---

## Branch Commands

```bash
# Create new branch
git checkout -b feature/new-feature

# Switch branch
git checkout main

# List branches
git branch

# Delete branch
git branch -d feature/old-feature

# Merge branch
git merge feature/new-feature
```

---

## Undo Commands

```bash
# Undo unstaged changes to file
git checkout -- filename.cs

# Unstage file (keep changes)
git reset HEAD filename.cs

# Undo last commit (keep changes)
git reset --soft HEAD~1

# Undo last commit (discard changes) ⚠️
git reset --hard HEAD~1
```

---

## Useful Commands

```bash
# View differences
git diff

# View differences of staged files
git diff --cached

# Show commit details
git show commit-hash

# Search commits
git log --grep="search term"

# See file history
git log --follow -- path/to/file.cs

# Stash changes temporarily
git stash
git stash pop
```

---

## Sample Commit Messages

```bash
git commit -m "feat: Add Worley noise implementation"
git commit -m "fix: Camera positioning after terrain generation"
git commit -m "docs: Update README with setup instructions"
git commit -m "refactor: Optimize noise generation loop"
git commit -m "perf: Cache Voronoi cell calculations"
git commit -m "chore: Update .gitignore for Unity project"
```

---

## .gitignore is Working! ✅

These folders are automatically ignored:
- ✅ Library/ (Unity cache)
- ✅ Temp/ (temporary files)
- ✅ Builds/ (compiled builds)
- ✅ Logs/ (log files)
- ✅ UserSettings/ (user preferences)
- ✅ .vs/ (Visual Studio cache)

These files ARE tracked:
- ✅ All .cs scripts
- ✅ All .unity scenes
- ✅ All .md documentation
- ✅ ProjectSettings/
- ✅ Packages/manifest.json

---

## Quick Checklist Before Commit

- [ ] Code compiles without errors
- [ ] Tested in Unity
- [ ] No debug logs left in code
- [ ] Comments added where needed
- [ ] Files staged: `git add .`
- [ ] Meaningful commit message
- [ ] Ready to push!

---

## Help!

### "Too many files?"
- Make sure .gitignore is in root folder
- Check: `git status --ignored`

### "Merge conflict?"
- Don't panic!
- Open conflicted file
- Look for `<<<<<<<` markers
- Choose which version to keep
- Remove conflict markers
- `git add filename`
- `git commit`

### "Need to undo?"
- Unstaged changes: `git checkout -- filename`
- Staged changes: `git reset HEAD filename`
- Last commit: `git reset --soft HEAD~1`

---

**Your project is ready for Git!** 🎉

Just run: `git init && git add . && git commit -m "Initial commit"`

