using System;
using System.Collections.Generic;

[Serializable]
public class LayoutEntry
{
    public string Title { get; set; }
    public double Nx { get; set; }
    public double Ny { get; set; }
    public double Nw { get; set; }
    public double Nh { get; set; }
}

[Serializable]
public class LayoutProfile
{
    public string Name { get; set; }
    public List<LayoutEntry> Entries { get; set; }

    public LayoutProfile()
    {
        Entries = new List<LayoutEntry>();
    }
}