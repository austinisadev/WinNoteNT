# Contributing to WinNoteNT

Thanks for wanting to mess with WinNoteNT.

## Setup
1. Clone the repo and open `HelloApp.sln` in Visual Studio (VB.NET / WinForms, .NET 10).
2. Close any running `WinNoteNT.exe` process before rebuilding so MSBuild doesn't hit file locks.
3. Run **Build -> Rebuild Solution** (`Ctrl+Shift+B`).

## Making Changes
- Keep edits focused and match the existing WinForms / `RichTextBox` conventions.
- Test borderless window behavior, rounded corners, and icon fallbacks before opening a PR.
- Parody comments are welcome; keep actual secrets, keys, and build artifacts out of commits.

## Pull Requests
1. Branch off `main`.
2. Describe what changed and include a screenshot for UI tweaks.
3. Open a PR against `main`.
