using System;
using System.Windows.Forms;

public static class Program
{
    public static ApplicationContext Context;

    [STAThread]
    public static void Main()
    {
        Win32.SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Context = new ApplicationContext();
        OpenNewFrame();
        Application.Run(Context);
    }

    public static void OpenNewFrame()
    {
        var f = new MainForm();
        f.FormClosed += (s, e) =>
        {
            Form next = null;
            foreach (Form of in Application.OpenForms)
            {
                if (of != f) { next = of; break; }
            }
            if (Context.MainForm == f) Context.MainForm = next;
            if (Application.OpenForms.Count == 0) Context.ExitThread();
        };
        if (Context.MainForm == null) Context.MainForm = f;
        f.Show();
    }
}