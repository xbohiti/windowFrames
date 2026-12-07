using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.VisualBasic;

public class WindowItem
{
    public IntPtr Hwnd;
    public string Title;
    public WindowItem(IntPtr h, string t) { Hwnd = h; Title = t; }
    public override string ToString() { return Title; }
}

public class MainForm : Form
{
    private List<PinnedWindow> pinned = new List<PinnedWindow>();

    private ComboBox cmbWindows;
    private Button btnRefresh;
    private Button btnPin;
    private Button btnUnpin;
    private CheckBox chkTrack;
    private Button btnPick;
    private Button btnNewFrame;
    private NumericUpDown nudRows;
    private NumericUpDown nudCols;
    private Button btnApplyGrid;
    private Button btnCapture;
    private ComboBox cmbLayouts;
    private Button btnLayoutSave;
    private Button btnLayoutLoad;
    private Button btnLayoutDelete;
    private ListBox lstPinned;
    private Label status;
    private Panel content;
    private TableLayoutPanel root;
    private TableLayoutPanel middle;
    private Panel toolbarPanel;
    private Panel headerHost;
    private Panel sidebar;
    private FlowLayoutPanel flow;
    private bool immersive = false;
    private bool revealed = false;
    private IntPtr hookHandle = IntPtr.Zero;
    private Win32.HookProc hookProc;
    private Timer hideTimer;
    private Button btnHideFrame;
    private Button btnShowFrame;

    private Timer timer;
    private bool picking = false;
    private IntPtr pickStartForeground = IntPtr.Zero;

    public MainForm()
    {
        Text = "Window Frame";
        Width = 900;
        Height = 620;
        StartPosition = FormStartPosition.CenterScreen;

        root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));

        headerHost = new Panel { Dock = DockStyle.Fill };

        toolbarPanel = new Panel { Dock = DockStyle.Fill };
        flow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, Padding = new Padding(4) };
        toolbarPanel.Controls.Add(flow);

        btnShowFrame = new Button { Text = "Show Frame", Width = 100, Visible = false };

        headerHost.Controls.Add(toolbarPanel);

        middle = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        middle.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));

        content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(45, 45, 48),
            BorderStyle = BorderStyle.FixedSingle
        };

        sidebar = new Panel { Dock = DockStyle.Fill };
        var sideLabel = new Label { Text = "Pinned windows", Dock = DockStyle.Top, Height = 20 };
        lstPinned = new ListBox { Dock = DockStyle.Fill };
        sidebar.Controls.Add(lstPinned);
        sidebar.Controls.Add(sideLabel);

        middle.Controls.Add(content, 0, 0);
        middle.Controls.Add(sidebar, 1, 0);

        status = new Label { Dock = DockStyle.Fill, Text = "Ready.", TextAlign = ContentAlignment.MiddleLeft };

        root.Controls.Add(headerHost, 0, 0);
        root.Controls.Add(middle, 0, 1);
        root.Controls.Add(status, 0, 2);
        Controls.Add(root);

        cmbWindows = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        btnRefresh = new Button { Text = "Refresh", Width = 70 };
        btnPin = new Button { Text = "Pin", Width = 50 };
        btnPick = new Button { Text = "Pick", Width = 50 };
        btnUnpin = new Button { Text = "Unpin", Width = 60 };
        chkTrack = new CheckBox { Text = "Track", Checked = true, Width = 60 };
        btnNewFrame = new Button { Text = "New Frame", Width = 80 };
        btnHideFrame = new Button { Text = "Hide Frame", Width = 90 };
        nudRows = new NumericUpDown { Minimum = 1, Maximum = 10, Value = 1, Width = 45 };
        nudCols = new NumericUpDown { Minimum = 1, Maximum = 10, Value = 2, Width = 45 };
        btnApplyGrid = new Button { Text = "Apply Grid", Width = 80 };
        btnCapture = new Button { Text = "Capture Layout", Width = 110 };
        cmbLayouts = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        btnLayoutSave = new Button { Text = "Save", Width = 55 };
        btnLayoutLoad = new Button { Text = "Load", Width = 55 };
        btnLayoutDelete = new Button { Text = "Del", Width = 45 };

        flow.Controls.Add(new Label { Text = "Window:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        flow.Controls.Add(cmbWindows);
        flow.Controls.Add(btnRefresh);
        flow.Controls.Add(btnPin);
        flow.Controls.Add(btnPick);
        flow.Controls.Add(btnUnpin);
        flow.Controls.Add(chkTrack);
        flow.Controls.Add(btnNewFrame);
        flow.Controls.Add(btnHideFrame);
        flow.Controls.Add(new Label { Text = "Rows:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        flow.Controls.Add(nudRows);
        flow.Controls.Add(new Label { Text = "Cols:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        flow.Controls.Add(nudCols);
        flow.Controls.Add(btnApplyGrid);
        flow.Controls.Add(btnCapture);
        flow.Controls.Add(new Label { Text = "Layout:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        flow.Controls.Add(cmbLayouts);
        flow.Controls.Add(btnLayoutSave);
        flow.Controls.Add(btnLayoutLoad);
        flow.Controls.Add(btnLayoutDelete);
        flow.Controls.Add(btnShowFrame);

        // events
        btnRefresh.Click += (s, e) => RefreshWindows();
        btnPin.Click += (s, e) => PinSelected();
        btnPick.Click += (s, e) =>
        {
            picking = !picking;
            if (picking) pickStartForeground = Win32.GetForegroundWindow();
            status.Text = picking ? "Pick mode: click a window to pin it." : "Ready.";
        };
        btnUnpin.Click += (s, e) => UnpinSelected();

        lstPinned.AllowDrop = true;
        bool lbDragging = false;
        lstPinned.MouseDown += (s, e) => { if (lstPinned.SelectedItem != null) lbDragging = true; };
        lstPinned.MouseMove += (s, e) =>
        {
            if (lbDragging && e.Button == MouseButtons.Left)
            {
                lbDragging = false;
                if (lstPinned.SelectedItem != null) lstPinned.DoDragDrop(lstPinned.SelectedItem, DragDropEffects.Move);
            }
        };
        lstPinned.DragOver += (s, e) => { e.Effect = DragDropEffects.Move; };
        lstPinned.DragDrop += (s, e) =>
        {
            var dropped = e.Data.GetData(typeof(PinnedWindow)) as PinnedWindow;
            if (dropped == null) return;
            Point pt = lstPinned.PointToClient(new Point(e.X, e.Y));
            int index = lstPinned.IndexFromPoint(pt);
            if (index < 0) index = lstPinned.Items.Count - 1;
            pinned.Remove(dropped);
            lstPinned.Items.Remove(dropped);
            if (index > pinned.Count) index = pinned.Count;
            pinned.Insert(index, dropped);
            lstPinned.Items.Insert(index, dropped);
            lstPinned.SelectedItem = dropped;
            if (chkTrack.Checked) ApplyLayout();
        };
        btnNewFrame.Click += (s, e) => Program.OpenNewFrame();
        btnHideFrame.Click += (s, e) => { if (immersive) ExitImmersive(); else EnterImmersive(); };
        btnShowFrame.Click += (s, e) => SetChromeVisible(true);
        btnApplyGrid.Click += (s, e) => ApplyGrid();
        btnCapture.Click += (s, e) => CaptureLayout();
        btnLayoutSave.Click += (s, e) => SaveLayout();
        btnLayoutLoad.Click += (s, e) => LoadLayout();
        btnLayoutDelete.Click += (s, e) => DeleteLayout();

        this.LocationChanged += (s, e) => { if (chkTrack.Checked && WindowState != FormWindowState.Minimized) ApplyLayout(); };
        this.SizeChanged += (s, e) => { if (chkTrack.Checked && WindowState != FormWindowState.Minimized) ApplyLayout(); };
        content.SizeChanged += (s, e) => { if (chkTrack.Checked && WindowState != FormWindowState.Minimized) ApplyLayout(); };
        this.Activated += (s, e) => { BringPinnedToFront(); if (chkTrack.Checked) ApplyLayout(); };
        this.Resize += (s, e) => HandleResizeState();

        timer = new Timer { Interval = 50 };
        timer.Tick += (s, e) => Tick();
        timer.Start();

        RefreshWindows();
        RefreshLayoutList();
    }

    // Collapses the frame to just the window canvas plus a slim bar with
    // "Show Frame", hiding the toolbar, the pinned list and the status bar.
    private void SetChromeVisible(bool visible)
    {
        try
        {
            // With Track off the user may have arranged windows by hand. Capture
            // that arrangement first so hiding/showing chrome scales it instead of
            // snapping back to an older saved layout.
            if (!visible && !chkTrack.Checked) CaptureLayout();
            if (visible && !chkTrack.Checked) CaptureLayout();

            foreach (Control c in flow.Controls) c.Visible = visible;
            btnShowFrame.Visible = !visible;
            sidebar.Visible = visible;
            status.Visible = visible;

            root.RowStyles[0].Height = visible ? 84 : 0;
            root.RowStyles[2].Height = visible ? 22 : 0;
            middle.ColumnStyles[1].Width = visible ? 200 : 0;

            root.PerformLayout();
            ApplyLayout();
            BringPinnedToFront();
            status.Text = visible ? "Frame shown." : "Frame hidden.";
            Log("Chrome visible=" + visible);
        }
        catch (Exception ex)
        {
            Log("SetChromeVisible ERROR: " + ex);
        }
    }

    private void SetCaptionVisible(bool visible)
    {
        int style = Win32.GetWindowLong(Handle, Win32.GWL_STYLE);
        if (visible) style |= Win32.WS_CAPTION;
        else style &= ~Win32.WS_CAPTION;
        Win32.SetWindowLong(Handle, Win32.GWL_STYLE, style);
        Win32.SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0,
            Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOZORDER | Win32.SWP_NOACTIVATE | Win32.SWP_FRAMECHANGED);
    }

    private void EnterImmersive()
    {
        if (immersive) return;
        immersive = true;
        btnHideFrame.Text = "Show Frame";
        SetCaptionVisible(false);
        SetChromeVisible(false);
        revealed = false;
        hookProc = new Win32.HookProc(MouseHookCallback);
        hookHandle = Win32.SetWindowsHookEx(Win32.WH_MOUSE_LL, hookProc, IntPtr.Zero, 0);
        hideTimer = new Timer { Interval = 400 };
        hideTimer.Tick += (s, e) =>
        {
            hideTimer.Stop();
            if (immersive && revealed && !MouseOverFrame())
                HideChrome();
        };
    }

    private void ExitImmersive()
    {
        if (!immersive) return;
        immersive = false;
        btnHideFrame.Text = "Hide Frame";
        if (hookHandle != IntPtr.Zero)
        {
            Win32.UnhookWindowsHookEx(hookHandle);
            hookHandle = IntPtr.Zero;
        }
        if (hideTimer != null)
        {
            hideTimer.Stop();
            hideTimer.Dispose();
            hideTimer = null;
        }
        revealed = false;
        SetCaptionVisible(true);
        SetChromeVisible(true);
    }

    private void RevealChrome()
    {
        if (revealed) return;
        revealed = true;
        SetCaptionVisible(true);
        SetChromeVisible(true);
    }

    private void HideChrome()
    {
        if (!revealed) return;
        revealed = false;
        SetCaptionVisible(false);
        SetChromeVisible(false);
    }

    private bool MouseOverFrame()
    {
        if (WindowState == FormWindowState.Minimized) return false;
        Win32.POINT pt;
        if (!Win32.GetCursorPos(out pt)) return false;
        return MouseOverPoint(pt);
    }

    private bool MouseOverPoint(Win32.POINT pt)
    {
        Win32.RECT r;
        if (!Win32.GetWindowRect(Handle, out r)) return false;
        return pt.X >= r.Left && pt.X <= r.Right && pt.Y >= r.Top && pt.Y <= r.Bottom;
    }

    private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        try
        {
            if (nCode >= 0 && immersive && wParam.ToInt32() == Win32.WM_MOUSEMOVE)
            {
                if (MouseOverFrame())
                {
                    if (hideTimer != null) hideTimer.Stop();
                    if (!revealed) RevealChrome();
                }
                else
                {
                    if (revealed && (hideTimer == null || !hideTimer.Enabled))
                    {
                        if (hideTimer == null)
                        {
                            hideTimer = new Timer { Interval = 400 };
                            hideTimer.Tick += (s, e) =>
                            {
                                hideTimer.Stop();
                                if (immersive && revealed && !MouseOverFrame())
                                    HideChrome();
                            };
                        }
                        hideTimer.Stop();
                        hideTimer.Start();
                    }
                }
            }
        }
        catch { }
        return Win32.CallNextHookEx(hookHandle, nCode, wParam, lParam);
    }

    private List<IntPtr> EnumerateWindows()
    {
        var list = new List<IntPtr>();
        uint myPid = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
        Win32.EnumWindows((hwnd, _) =>
        {
            if (!Win32.IsWindowVisible(hwnd)) return true;
            uint pid;
            Win32.GetWindowThreadProcessId(hwnd, out pid);
            if (pid == myPid) return true;
            string t = Win32.GetTitle(hwnd);
            if (string.IsNullOrWhiteSpace(t)) return true;
            list.Add(hwnd);
            return true;
        }, IntPtr.Zero);
        return list;
    }

    private void RefreshWindows()
    {
        IntPtr selHwnd = IntPtr.Zero;
        WindowItem wi = cmbWindows.SelectedItem as WindowItem;
        if (wi != null) selHwnd = wi.Hwnd;
        cmbWindows.Items.Clear();
        foreach (var h in EnumerateWindows())
        {
            var it = new WindowItem(h, Win32.GetTitle(h));
            cmbWindows.Items.Add(it);
            if (h == selHwnd) cmbWindows.SelectedItem = it;
        }
    }

    private void PinSelected()
    {
        var it = cmbWindows.SelectedItem as WindowItem;
        if (it == null) return;
        foreach (var p in pinned) if (p.Hwnd == it.Hwnd) return;
        var pw = new PinnedWindow { Hwnd = it.Hwnd, Title = it.Title, Nx = 0, Ny = 0, Nw = 1, Nh = 1 };
        if (Win32.IsIconic(it.Hwnd)) Win32.ShowWindow(it.Hwnd, Win32.SW_RESTORE);
        Log("Pin hwnd=" + it.Hwnd + " title=" + it.Title);
        pinned.Add(pw);
        lstPinned.Items.Add(pw);
        ApplyEqualHorizontal();
        ApplyLayout();
        BringPinnedToFront();
        status.Text = "Pinned: " + it.Title;
    }

    private void UnpinSelected()
    {
        PinnedWindow pw = lstPinned.SelectedItem as PinnedWindow;
        if (pw != null)
        {
            pinned.Remove(pw);
            lstPinned.Items.Remove(pw);
            if (pinned.Count > 0) ApplyEqualHorizontal();
            ApplyLayout();
        }
    }

    private void ApplyEqualHorizontal()
    {
        int n = pinned.Count;
        if (n == 0) return;
        for (int i = 0; i < n; i++)
        {
            pinned[i].Nx = (double)i / n;
            pinned[i].Nw = 1.0 / n;
            pinned[i].Ny = 0;
            pinned[i].Nh = 1;
        }
    }

    private void ApplyGrid()
    {
        int rows = (int)nudRows.Value;
        int cols = (int)nudCols.Value;
        if (rows < 1) rows = 1;
        if (cols < 1) cols = 1;
        int n = pinned.Count;
        if (n == 0) return;
        if (rows * cols < n) cols = (int)Math.Ceiling((double)n / rows);

        double[] rowH = new double[rows];
        double[] colW = new double[cols];
        for (int r = 0; r < rows; r++) rowH[r] = 1.0 / rows;
        for (int c = 0; c < cols; c++) colW[c] = 1.0 / cols;

        double[] rowCum = new double[rows + 1];
        double[] colCum = new double[cols + 1];
        for (int r = 0; r < rows; r++) rowCum[r + 1] = rowCum[r] + rowH[r];
        for (int c = 0; c < cols; c++) colCum[c + 1] = colCum[c] + colW[c];

        for (int i = 0; i < n; i++)
        {
            int r = i / cols;
            int c = i % cols;
            if (r >= rows) r = rows - 1;
            pinned[i].Nx = colCum[c];
            pinned[i].Nw = colW[c];
            pinned[i].Ny = rowCum[r];
            pinned[i].Nh = rowH[r];
        }
        ApplyLayout();
        status.Text = "Grid applied.";
    }

    private void CaptureLayout()
    {
        if (WindowState == FormWindowState.Minimized) return;
        var cr = content.ClientRectangle;
        var origin = content.PointToScreen(cr.Location);
        foreach (var p in pinned)
        {
            if (!p.Alive) continue;
            Win32.RECT r;
            Win32.GetWindowRect(p.Hwnd, out r);
            p.Nx = (r.Left - origin.X) / (double)cr.Width;
            p.Ny = (r.Top - origin.Y) / (double)cr.Height;
            p.Nw = (r.Right - r.Left) / (double)cr.Width;
            p.Nh = (r.Bottom - r.Top) / (double)cr.Height;
        }
        status.Text = "Layout captured.";
    }

    private bool applying = false;

    private void ApplyLayout()
    {
        if (applying) return;
        if (WindowState == FormWindowState.Minimized) return;
        applying = true;
        try
        {
            var cr = content.ClientRectangle;
            var origin = content.PointToScreen(cr.Location);
            int fw = cr.Width;
            int fh = cr.Height;
            if (fw <= 0 || fh <= 0) return;
            foreach (var p in pinned)
            {
                if (!p.Alive) continue;
                // A maximized window keeps its zoomed state even after SetWindowPos,
                // so restore it first or it will appear not to move.
                if (Win32.IsZoomed(p.Hwnd)) Win32.ShowWindow(p.Hwnd, Win32.SW_RESTORE);
                int x = origin.X + (int)(p.Nx * fw);
                int y = origin.Y + (int)(p.Ny * fh);
                int w = Math.Max(1, (int)(p.Nw * fw));
                int h = Math.Max(1, (int)(p.Nh * fh));
                bool ok = Win32.SetWindowPos(p.Hwnd, Win32.HWND_TOP, x, y, w, h, Win32.SWP_NOACTIVATE | Win32.SWP_SHOWWINDOW);
                if (!ok) Log("SetWindowPos FAILED hwnd=" + p.Hwnd + " err=" + Win32.GetLastError() + " rect=" + x + "," + y + " " + w + "x" + h);
            }
        }
        finally { applying = false; }
    }

    private void SendFrameBehindPinned()
    {
        // Cross-process SetWindowPos(pinned, HWND_TOP) is silently ignored, but
        // SetWindowPos(frame, lowestPinned, ...) works. Walk the top-level z-order
        // top-to-bottom and remember the last (lowest) window that is pinned,
        // then put the frame directly below it. The frame stays fully usable
        // (toolbar/sidebar are outside the canvas) while pinned windows remain
        // visible inside the canvas.
        IntPtr lowest = IntPtr.Zero;
        IntPtr h = Win32.GetTopWindow(IntPtr.Zero);
        while (h != IntPtr.Zero)
        {
            for (int i = 0; i < pinned.Count; i++)
            {
                if (pinned[i].Alive && pinned[i].Hwnd == h && Win32.IsWindowVisible(h))
                {
                    lowest = h;
                    break;
                }
            }
            h = Win32.GetWindow(h, Win32.GW_HWNDNEXT);
        }
        if (lowest == IntPtr.Zero) return;
        Win32.SetWindowPos(Handle, lowest, 0, 0, 0, 0,
            Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
    }

    private void BringPinnedToFront()
    {
        // Raising another process's window with HWND_TOP does nothing while the
        // frame is foreground. Toggling HWND_TOPMOST -> HWND_NOTOPMOST with
        // SWP_NOACTIVATE does raise it, without stealing focus.
        foreach (var p in pinned)
        {
            if (!p.Alive || !Win32.IsWindowVisible(p.Hwnd)) continue;
            if ((Win32.GetWindowLong(p.Hwnd, Win32.GWL_EXSTYLE) & Win32.WS_EX_TOPMOST) != 0) continue;
            Win32.SetWindowPos(p.Hwnd, Win32.HWND_TOPMOST, 0, 0, 0, 0,
                Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
            Win32.SetWindowPos(p.Hwnd, Win32.HWND_NOTOPMOST, 0, 0, 0, 0,
                Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
        }
        SendFrameBehindPinned();
    }

    private void HandleResizeState()
    {
        if (WindowState == FormWindowState.Minimized)
        {
            foreach (var p in pinned) if (p.Alive) Win32.ShowWindow(p.Hwnd, Win32.SW_HIDE);
        }
        else
        {
            foreach (var p in pinned) if (p.Alive) Win32.ShowWindow(p.Hwnd, Win32.SW_SHOW);
            if (chkTrack.Checked) ApplyLayout();
        }
    }

    private void Tick()
    {
        if (picking)
        {
            IntPtr fg = Win32.GetForegroundWindow();
            uint myPid = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
            uint pid; Win32.GetWindowThreadProcessId(fg, out pid);
            if (fg != IntPtr.Zero && fg != pickStartForeground && pid != myPid && Win32.IsWindowVisible(fg))
            {
                string t = Win32.GetTitle(fg);
                if (!string.IsNullOrWhiteSpace(t))
                {
                    bool already = false;
                    foreach (var p in pinned) if (p.Hwnd == fg) already = true;
                    if (!already)
                    {
                        Log("Pick hwnd=" + fg + " title=" + t);
                        if (Win32.IsIconic(fg)) Win32.ShowWindow(fg, Win32.SW_RESTORE);
                        var pw = new PinnedWindow { Hwnd = fg, Title = t, Nx = 0, Ny = 0, Nw = 1, Nh = 1 };
                        pinned.Add(pw);
                        lstPinned.Items.Add(pw);
                        ApplyEqualHorizontal();
                        ApplyLayout();
                        BringPinnedToFront();
                        status.Text = "Pinned: " + t;
                    }
                    picking = false;
                }
            }
        }

        for (int i = pinned.Count - 1; i >= 0; i--)
        {
            if (!pinned[i].Alive)
            {
                var pw = pinned[i];
                pinned.RemoveAt(i);
                lstPinned.Items.Remove(pw);
            }
        }
        if (chkTrack.Checked && WindowState != FormWindowState.Minimized)
        {
            AdoptPinnedChanges();
            if (Form.ActiveForm == this) SendFrameBehindPinned();
        }
        else if (Form.ActiveForm == this)
        {
            SendFrameBehindPinned();
        }
    }

    // When tracking is on, the user can still drag/resize a pinned window.
    // Adopt those changes into its normalized rect instead of snapping it back.
    private void AdoptPinnedChanges()
    {
        if (applying || WindowState == FormWindowState.Minimized) return;
        var cr = content.ClientRectangle;
        var origin = content.PointToScreen(cr.Location);
        int fw = cr.Width;
        int fh = cr.Height;
        if (fw <= 0 || fh <= 0) return;
        foreach (var p in pinned)
        {
            if (!p.Alive) continue;
            if (Win32.IsZoomed(p.Hwnd) || Win32.IsIconic(p.Hwnd)) continue;
            Win32.RECT r;
            if (!Win32.GetWindowRect(p.Hwnd, out r)) continue;
            int ex = origin.X + (int)(p.Nx * fw);
            int ey = origin.Y + (int)(p.Ny * fh);
            int ew = Math.Max(1, (int)(p.Nw * fw));
            int eh = Math.Max(1, (int)(p.Nh * fh));
            int dx = Math.Abs(r.Left - ex) + Math.Abs(r.Top - ey)
                   + Math.Abs((r.Right - r.Left) - ew) + Math.Abs((r.Bottom - r.Top) - eh);
            if (dx <= 4) continue;
            p.Nx = (r.Left - origin.X) / (double)fw;
            p.Ny = (r.Top - origin.Y) / (double)fh;
            p.Nw = (r.Right - r.Left) / (double)fw;
            p.Nh = (r.Bottom - r.Top) / (double)fh;
        }
    }

    private static void Log(string msg)
    {
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WindowFrames");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "debug.log"),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + msg + Environment.NewLine);
        }
        catch { }
    }

    private string LayoutsFile
    {
        get
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WindowFrames");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "layouts.json");
        }
    }

    private List<LayoutProfile> LoadProfiles()
    {
        try
        {
            if (!File.Exists(LayoutsFile)) return new List<LayoutProfile>();
            var ser = new JavaScriptSerializer();
            var res = ser.Deserialize<List<LayoutProfile>>(File.ReadAllText(LayoutsFile));
            if (res == null) return new List<LayoutProfile>();
            return res;
        }
        catch { return new List<LayoutProfile>(); }
    }

    private void SaveProfiles(List<LayoutProfile> profiles)
    {
        var ser = new JavaScriptSerializer();
        File.WriteAllText(LayoutsFile, ser.Serialize(profiles));
    }

    private void RefreshLayoutList()
    {
        cmbLayouts.Items.Clear();
        foreach (var p in LoadProfiles()) cmbLayouts.Items.Add(p.Name);
    }

    private void SaveLayout()
    {
        string name = Interaction.InputBox("Layout name:", "Save Layout", "My Layout");
        if (string.IsNullOrWhiteSpace(name)) return;
        var profiles = LoadProfiles();
        profiles.RemoveAll(p => p.Name == name);
        var prof = new LayoutProfile { Name = name };
        foreach (var p in pinned)
            prof.Entries.Add(new LayoutEntry { Title = p.Title, Nx = p.Nx, Ny = p.Ny, Nw = p.Nw, Nh = p.Nh });
        profiles.Add(prof);
        SaveProfiles(profiles);
        RefreshLayoutList();
        cmbLayouts.SelectedItem = name;
        status.Text = "Layout saved.";
    }

    private void LoadLayout()
    {
        var name = cmbLayouts.SelectedItem as string;
        if (name == null) return;
        var prof = LoadProfiles().FirstOrDefault(p => p.Name == name);
        if (prof == null) return;

        pinned.Clear();
        lstPinned.Items.Clear();

        foreach (var entry in prof.Entries)
        {
            IntPtr found = IntPtr.Zero;
            foreach (var h in EnumerateWindows())
            {
                if (Win32.GetTitle(h) == entry.Title) { found = h; break; }
            }
            if (found == IntPtr.Zero) continue;
            if (pinned.Any(p => p.Hwnd == found)) continue;
            var pw = new PinnedWindow { Hwnd = found, Title = entry.Title, Nx = entry.Nx, Ny = entry.Ny, Nw = entry.Nw, Nh = entry.Nh };
            pinned.Add(pw);
            lstPinned.Items.Add(pw);
        }
        if (chkTrack.Checked) ApplyLayout();
        status.Text = "Layout loaded.";
    }

    private void DeleteLayout()
    {
        var name = cmbLayouts.SelectedItem as string;
        if (name == null) return;
        var profiles = LoadProfiles();
        profiles.RemoveAll(p => p.Name == name);
        SaveProfiles(profiles);
        RefreshLayoutList();
        status.Text = "Layout deleted.";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        timer.Stop();
        if (immersive) ExitImmersive();
        if (hookHandle != IntPtr.Zero) { Win32.UnhookWindowsHookEx(hookHandle); hookHandle = IntPtr.Zero; }
        if (hideTimer != null) { hideTimer.Stop(); hideTimer.Dispose(); hideTimer = null; }
        foreach (var p in pinned) if (p.Alive) Win32.ShowWindow(p.Hwnd, Win32.SW_SHOW);
        pinned.Clear();
        lstPinned.Items.Clear();
        base.OnFormClosing(e);
    }
}