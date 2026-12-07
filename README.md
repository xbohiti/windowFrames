# Window Frames

A tiny Windows utility for pinning several unrelated windows into a single frame. Pin any window into the frame, arrange them in rows and columns, move or resize the frame once and every pinned window follows. Pinned windows stay fully interactive - the frame just holds them and controls their size and position.

**Free to download and use. No account, no payment, no subscription.**

Made by [xBohiti Brands](https://xbohiti.com).

## Download

Get the latest free build from the [Releases page](https://github.com/xbohiti/windowFrames/releases/latest):

- **[Download WindowFrames.exe](https://github.com/xbohiti/windowFrames/releases/latest/download/WindowFrames.exe)**

Requires Windows 10/11 (the .NET Framework 4.x runtime ships with Windows).

## Features

- Pin any visible window, either from the dropdown list or with **Pick** (click a window to pin it)
- Group-move and group-resize: the frame drives the position and size of all pinned windows
- Grid arrangement (rows x columns) or fully manual layout
- **Track** mode - drag or resize a pinned window and the frame adopts the new layout
- Save, load and delete named layout profiles
- Multiple frames can be open at once (**New Frame**)
- Immersive mode - hide the frame's toolbar and caption; they auto-hide until you hover over the frame
- Everything is local; no data leaves your machine (settings live in `%APPDATA%\WindowFrames`)

## Usage

1. Run `WindowFrames.exe`.
2. Choose a window from the **Window** dropdown and press **Pin** (or press **Pick** and click any window).
3. Resize or move the frame - pinned windows follow it.
4. Use **Rows/Cols + Apply Grid** to tile them, or drag pinned windows around with **Track** enabled.
5. Save the arrangement as a layout and load it again later.

## Build from source

The project is plain C# for the .NET Framework - no NuGet packages or SDK required.

```bat
build.bat
```

or directly:

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:WindowFrames.exe ^
  /reference:System.dll ^
  /reference:System.Windows.Forms.dll ^
  /reference:System.Drawing.dll ^
  /reference:System.Web.Extensions.dll ^
  /reference:Microsoft.VisualBasic.dll ^
  Program.cs Win32.cs PinnedWindow.cs LayoutProfile.cs MainForm.cs AssemblyInfo.cs
```

## Releasing an update

The source of truth is the `main` branch. A release is made from a tag:

```bat
git tag v1.0.1
git push origin v1.0.1
```

The GitHub Actions workflow then builds `WindowFrames.exe` and attaches it to a new GitHub Release automatically.

## License

Freeware - free to download and use. Copyright (c) 2026 xBohiti Brands, all rights reserved. See [LICENSE](LICENSE).
