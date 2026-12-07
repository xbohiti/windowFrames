using System;

public class PinnedWindow
{
    public IntPtr Hwnd;
    public string Title;
    public double Nx, Ny, Nw, Nh;

    public bool Alive { get { return Win32.IsWindow(Hwnd); } }

    public override string ToString() { return Title; }
}