using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

// Kulakligin mikrofonunu (dogrudan ya da Sonar uzerinden) kullanan uygulamalari bulur. Ses kaydetmez.
static partial class Mik {
  [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class EnumeratorCls {}
  [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IEnumerator_ { [PreserveSig] int EnumAudioEndpoints(int flow, int mask, out ICollection_ c); }
  [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface ICollection_ { [PreserveSig] int GetCount(out int n); [PreserveSig] int Item(int i, out IDevice_ d); }
  [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IDevice_ { [PreserveSig] int Activate(ref Guid iid, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); [PreserveSig] int OpenPropertyStore(int m, out IStore_ s); }
  [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IStore_ { [PreserveSig] int GetCount(out int n); [PreserveSig] int GetAt(int i, IntPtr k); [PreserveSig] int GetValue(ref Key k, out Var v); }
  [StructLayout(LayoutKind.Sequential, Pack=4)] struct Key { public Guid g; public int id; }
  [StructLayout(LayoutKind.Sequential)] struct Var { public short vt, a, b, c; public IntPtr p, q; }
  [DllImport("ole32.dll")] static extern int PropVariantClear(ref Var v);
  [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IManager_ { [PreserveSig] int a(); [PreserveSig] int b(); [PreserveSig] int GetSessionEnumerator(out ISessions_ e); }
  [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface ISessions_ { [PreserveSig] int GetCount(out int n); [PreserveSig] int GetSession(int i, [MarshalAs(UnmanagedType.IUnknown)] out object s); }
  [ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IControl2_ { [PreserveSig] int GetState(out int s); [PreserveSig] int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string s); [PreserveSig] int c(); [PreserveSig] int d(); [PreserveSig] int e(); [PreserveSig] int f(); [PreserveSig] int g(); [PreserveSig] int h(); [PreserveSig] int i(); [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string s); [PreserveSig] int GetInstanceId([MarshalAs(UnmanagedType.LPWStr)] out string s); [PreserveSig] int GetProcessId(out int pid); [PreserveSig] int IsSystem(); }

  static void Free(object o) { if (o != null) Marshal.ReleaseComObject(o); }
  static string Name(IDevice_ d) {
    IStore_ s; if (d.OpenPropertyStore(0, out s) != 0) return "";
    try { Key k = new Key(); k.g = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"); k.id = 14; Var v;
      if (s.GetValue(ref k, out v) != 0) return "";
      string r = v.vt == 31 ? Marshal.PtrToStringUni(v.p) : ""; PropVariantClear(ref v); return r ?? ""; } finally { Free(s); }
  }
  [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int a, bool b, int pid); [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, int f, System.Text.StringBuilder s, ref int n);
  [ThreadStatic] static Dictionary<int, KeyValuePair<string, DateTime>> adlar;
  static string Proc(int pid) { if (adlar == null) adlar = new Dictionary<int, KeyValuePair<string, DateTime>>(); KeyValuePair<string, DateTime> v; if (adlar.TryGetValue(pid, out v) && DateTime.UtcNow < v.Value) return v.Key;
    string ad = "pid" + pid; IntPtr h = OpenProcess(0x1000, false, pid); if (h != IntPtr.Zero) { System.Text.StringBuilder b = new System.Text.StringBuilder(1024); int n = 1024; if (QueryFullProcessImageName(h, 0, b, ref n)) ad = System.IO.Path.GetFileNameWithoutExtension(b.ToString()); CloseHandle(h); }
    if (adlar.Count > 200) adlar.Clear(); adlar[pid] = new KeyValuePair<string, DateTime>(ad, DateTime.UtcNow.AddSeconds(20)); return ad; }
  static bool Steel(string n) { return n.StartsWith("SteelSeries", StringComparison.OrdinalIgnoreCase); }

  // Ilgili ses aygitlari 15 saniyede bir yeniden bulunur, arada acik tutulur.
  class Uc { public string Ad; public bool Kulak, SonarMik; public object Yon, Olc; }
  [ThreadStatic] static List<Uc> cikis, giris; [ThreadStatic] static DateTime cikisSon, girisSon;
  static void Bul(int flow) { if (cikis == null) { cikis = new List<Uc>(); giris = new List<Uc>(); } List<Uc> l = flow == 0 ? cikis : giris; if (DateTime.UtcNow < (flow == 0 ? cikisSon : girisSon)) return;
    if (flow == 0) cikisSon = DateTime.UtcNow.AddSeconds(15); else girisSon = DateTime.UtcNow.AddSeconds(15);
    foreach (Uc u in l) { Free(u.Yon); Free(u.Olc); } l.Clear(); IEnumerator_ en = (IEnumerator_)new EnumeratorCls(); ICollection_ col = null;
    try { int hr = en.EnumAudioEndpoints(flow, 1, out col); if (hr != 0) throw new Exception("Ses aygitlari okunamadi " + hr.ToString("X")); int n; col.GetCount(out n);
      for (int i = 0; i < n; i++) { IDevice_ d; if (col.Item(i, out d) != 0) continue; try { Uc u = new Uc(); u.Ad = Name(d); u.Kulak = u.Ad.Contains("Arctis Nova 5"); u.SonarMik = u.Ad.Contains("Sonar - Microphone");
          if (!u.Kulak && !(flow == 1 ? u.SonarMik : u.Ad.Contains("Sonar -") && !u.SonarMik)) continue; Guid g = typeof(IManager_).GUID, m = typeof(IMeter_).GUID; if (d.Activate(ref g, 23, IntPtr.Zero, out u.Yon) != 0) continue; d.Activate(ref m, 23, IntPtr.Zero, out u.Olc); l.Add(u); } finally { Free(d); } } } finally { Free(col); Free(en); } }
  static void Yenile(int flow) { if (flow == 0) cikisSon = DateTime.MinValue; else girisSon = DateTime.MinValue; }

  // Etkin oturumlarin uygulama adlari. sesli: yalniz su an ses cikaran, Windows sistem sesi olmayanlar.
  static List<string> Active(Uc u, bool sesli) {
    List<string> r = new List<string>(); ISessions_ se = null;
    try { if (((IManager_)u.Yon).GetSessionEnumerator(out se) != 0) { Yenile(0); Yenile(1); return r; } int n; se.GetCount(out n);
      for (int i = 0; i < n; i++) { object so; if (se.GetSession(i, out so) != 0) continue;
        try { IControl2_ c = (IControl2_)so; int st, pid; float f; if (c.GetState(out st) != 0 || st != 1) continue; if (sesli && (c.IsSystem() == 0 || ((IMeter_)so).GetPeakValue(out f) != 0 || f <= 0.001f)) continue; c.GetProcessId(out pid); if (pid != 0) r.Add(Proc(pid)); } finally { Free(so); } }
    } finally { Free(se); }
    return r;
  }

  [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IMeter_ { [PreserveSig] int GetPeakValue(out float f); }
  static float Bak(bool kulak) { Bul(0); float m = 0, f; foreach (Uc u in cikis) { if (u.Kulak != kulak || u.Olc == null) continue; if (((IMeter_)u.Olc).GetPeakValue(out f) != 0) { Yenile(0); continue; } if (f > m) m = f; } return m; }
  // Kulakliga giden anlik PC sesi (0..1)
  public static float Tepe() { return Bak(true); }
  // Sonar kanallarina giren ses: kulakliga ulasmadan once gorulur
  public static float ErkenTepe() { return Bak(false); }

  // Su an ses cikaran bir uygulama var mi? Windows sistem sesleri ve Sonar'in kendisi sayilmaz.
  public static bool UygulamaSesi(out string kim) { kim = ""; Bul(0); foreach (Uc u in cikis) foreach (string p in Active(u, true)) if (p != "audiodg" && !Steel(p)) { kim = p; return true; } return false; }

  // Mikrofonu kullananlar. Bos liste = kimse. dokum verilirse gorulen her seyi yazar.
  public static List<string> Users(Action<string> dokum) {
    List<string> users = new List<string>(), sonar = new List<string>(); bool sonarOnHeadset = false; Bul(1);
    foreach (Uc u in giris) { List<string> a = Active(u, false); if (dokum != null) dokum(u.Ad + " => " + string.Join(", ", a.ToArray()));
      foreach (string p in a) { if (Steel(p)) { if (u.Kulak) sonarOnHeadset = true; } else (u.Kulak ? users : sonar).Add(p); } }
    // Sonar'in sanal mikrofonu yalniz Sonar kulakligi dinliyorsa sayilir
    if (sonarOnHeadset) users.AddRange(sonar);
    return users;
  }
}
