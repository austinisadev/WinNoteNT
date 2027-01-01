# Contributing to WinNoteNT

Thanks for wanting to contribute to the WinNoteNT project.

## Credits
WinNoteNT was created by [AustinTechNT](https://github.com/austinisadev) and is maintained with the WinNoteNT Team.

## Setup
1. Clone the repo and open `HelloApp.sln` in Visual Studio (VB.NET / WinForms, .NET 10).
2. Close any running `WinNoteNT.exe` process before rebuilding so MSBuild doesn't hit file locks.
3. Run **Build → Rebuild Solution**.

## Making Changes
- Keep edits focused and match the existing WinForms / `RichTextBox` conventions.
- Test borderless window behavior, rounded corners, and icon fallbacks before opening a PR.
- Test both light and dark mode, including the restart prompt.
- Parody comments are welcome; keep actual secrets, keys, and build artifacts out of commits.

## Pull Requests
1. Branch off `main`.
2. Describe what changed and include a screenshot for UI tweaks.
3. Open a PR against `main`.

## License
WinNoteNT is licensed under the GNU GPL v3 or later. By contributing, you agree that your contributions are released under the same license.
