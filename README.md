# Window Frames

Window Frames is a small Windows app that pins several unrelated windows into one frame. Pin the windows you want, arrange them in a grid or any layout you like, then move or resize the frame once - every pinned window follows. The pinned windows stay fully interactive; the frame simply holds them and keeps them arranged.

**It's free to download and use. No account, no payment, no subscription.**

Made by [xBohiti Brands](https://xbohiti.com).

## Download

Get the latest version from the [Window Frames releases page](https://github.com/xbohiti/windowFrames/releases/latest), then run `WindowFrames.exe`.

Window Frames runs on Windows 10 and 11. Nothing else needs to be installed - the .NET Framework runtime it uses is already part of Windows.

## What you can do

- Pin any open window, either from the window list or by clicking on it with **Pick**
- Move and resize many windows at once by moving or resizing the frame
- Tile pinned windows automatically with a rows x columns grid, or arrange them by hand
- Drag or resize a pinned window yourself and have the frame keep that arrangement (**Track**)
- Save arrangements as named layouts and load them again whenever you need them
- Open several frames at the same time, each holding its own set of windows
- Hide the frame's toolbar and title bar (**Hide Frame**) for a clean view - they come back when you hover over the frame
- Reorder pinned windows in the sidebar by dragging them up or down

## Getting started

1. Run `WindowFrames.exe`.
2. Choose a window from the **Window** dropdown and press **Pin** - or press **Pick** and then click any window on your screen.
3. Repeat for every window you want in the frame.
4. Move or resize the frame: all pinned windows move and resize with it.
5. Want them tiled? Set **Rows** and **Cols**, then press **Apply Grid**. To fine-tune, drag a pinned window into place while **Track** is on.
6. Happy with the arrangement? Press **Capture Layout**, then **Save** and give it a name. Load it again later from the **Layout** dropdown.

### The controls

| Control | What it does |
| --- | --- |
| **Window** / **Refresh** | Lists the windows currently open on your PC |
| **Pin** / **Unpin** | Adds or removes the selected window from the frame |
| **Pick** | Pin a window by clicking it instead of finding it in the list |
| **Track** | Keeps pinned windows following the frame and adopts your manual changes |
| **New Frame** | Opens another independent frame |
| **Hide Frame** | Hides the toolbar and title bar; hover over the frame to bring them back |
| **Rows / Cols / Apply Grid** | Tiles pinned windows evenly |
| **Capture Layout** | Stores the current arrangement |
| **Layout / Save / Load / Del** | Manages your named saved layouts |

## Good to know

- Some apps run with administrator rights. Windows doesn't let a normal app move their windows, so if a window won't stay in the frame, run `WindowFrames.exe` as administrator too.
- Your saved layouts and settings are kept in `%APPDATA%\WindowFrames` on your own PC. Nothing is sent anywhere.
- If you close a frame, the windows it was holding are released - they stay where they are and remain open.

## License

Window Frames is freeware: free to download and use. Copyright (c) 2026 xBohiti Brands, all rights reserved. See [LICENSE](LICENSE) for the full terms.
