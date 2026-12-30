using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

// Kulakliga yalniz uc komut gider: 0xAB (kaynagi oku), 0xAA 0/1 (kaynagi sec) ve 0xB0 (acik mi, yalniz okur).
static class Hid {
  [DllImport("hid.dll")] static extern void HidD_GetHidGuid(out Guid g);
  [DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle h, out IntPtr p);
  [DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr p);
  [DllImport("hid.dll")] static extern int HidP_GetCaps(IntPtr p, [Out] ushort[] caps);
  [DllImport("setupapi.dll", CharSet=CharSet.Unicode)] static extern IntPtr SetupDiGetClassDevs(ref Guid g, IntPtr e, IntPtr w, int f);
  [DllImport("setupapi.dll")] static extern bool SetupDiEnumDeviceInterfaces(IntPtr s, IntPtr d, ref Guid g, int i, ref IFD o);
  [DllImport("setupapi.dll", CharSet=CharSet.Unicode)] static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr s, ref IFD i, IntPtr d, int n, out int need, IntPtr x);
  [DllImport("setupapi.dll")] static extern bool SetupDiDestroyDeviceInfoList(IntPtr s);
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern SafeFileHandle CreateFile(string n, uint a, int sh, IntPtr s, int c, uint f, IntPtr t);
  [DllImport("kernel32.dll", SetLastError=true)] static extern bool WriteFile(SafeFileHandle h, IntPtr b, int n, IntPtr w, IntPtr o);
  [DllImport("kernel32.dll", SetLastError=true)] static extern bool ReadFile(SafeFileHandle h, IntPtr b, int n, IntPtr r, IntPtr o);
  [DllImport("kernel32.dll", SetLastError=true)] static extern bool GetOverlappedResult(SafeFileHandle h, IntPtr o, out int n, bool wait);
  [DllImport("kernel32.dll")] static extern bool CancelIoEx(SafeFileHandle h, IntPtr o);
  [StructLayout(LayoutKind.Sequential)] struct IFD { public int cb; public Guid g; public int f; public IntPtr r; }

  public static string Find(string mi) {
    Guid g; HidD_GetHidGuid(out g);
    IntPtr s = SetupDiGetClassDevs(ref g, IntPtr.Zero, IntPtr.Zero, 0x12);
    try {
      IFD d = new IFD(); d.cb = Marshal.SizeOf(typeof(IFD));
      for (int i = 0; SetupDiEnumDeviceInterfaces(s, IntPtr.Zero, ref g, i, ref d); i++) {
        int need; SetupDiGetDeviceInterfaceDetail(s, ref d, IntPtr.Zero, 0, out need, IntPtr.Zero);
        IntPtr b = Marshal.AllocHGlobal(need);
        try {
          Marshal.WriteInt32(b, IntPtr.Size == 8 ? 8 : 6);
          if (!SetupDiGetDeviceInterfaceDetail(s, ref d, b, need, out need, IntPtr.Zero)) continue;
          string p = Marshal.PtrToStringUni(new IntPtr(b.ToInt64() + 4));
          if (p.ToLowerInvariant().Contains("vid_1038&pid_2232&" + mi)) return p;
        } finally { Marshal.FreeHGlobal(b); }
      }
    } finally { SetupDiDestroyDeviceInfoList(s); }
    return null;
  }

  public class Dev : IDisposable {
    public SafeFileHandle H; public int InLen, OutLen; public ushort UsagePage;
    public Dev(string mi, bool write) {
      string p = Find(mi);
      if (p == null) throw new Exception("Dongle bulunamadi (" + mi + ")");
      H = CreateFile(p, write ? 0xC0000000u : 0x80000000u, 3, IntPtr.Zero, 3, 0x40000000, IntPtr.Zero);
      if (H.IsInvalid) throw new Exception(mi + " acilamadi, hata " + Marshal.GetLastWin32Error());
      IntPtr pp; ushort[] c = new ushort[32];
      if (!HidD_GetPreparsedData(H, out pp)) { H.Dispose(); throw new Exception("HID bilgisi okunamadi"); }
      HidP_GetCaps(pp, c); HidD_FreePreparsedData(pp);
      UsagePage = c[1]; InLen = c[2]; OutLen = c[3];
    }
    // null = sure doldu
    byte[] Io(byte[] data, int len, int ms) {
      IntPtr b = Marshal.AllocHGlobal(len), o = Marshal.AllocHGlobal(32);
      using (ManualResetEvent ev = new ManualResetEvent(false)) {
        try {
          for (int i = 0; i < 32; i++) Marshal.WriteByte(o, i, 0);
          Marshal.WriteIntPtr(o, IntPtr.Size == 8 ? 24 : 16, ev.SafeWaitHandle.DangerousGetHandle());
          if (data != null) Marshal.Copy(data, 0, b, len);
          bool ok = data != null ? WriteFile(H, b, len, IntPtr.Zero, o) : ReadFile(H, b, len, IntPtr.Zero, o);
          int e = Marshal.GetLastWin32Error(), n;
          if (!ok && e != 997) throw new Exception("HID hatasi " + e);
          if (!ok && !ev.WaitOne(ms)) {
            CancelIoEx(H, o);
            if (!GetOverlappedResult(H, o, out n, true)) return null;
          } else if (!GetOverlappedResult(H, o, out n, true)) throw new Exception("HID hatasi " + Marshal.GetLastWin32Error());
          byte[] r = new byte[n]; Marshal.Copy(b, r, 0, n); return r;
        } finally { Marshal.FreeHGlobal(b); Marshal.FreeHGlobal(o); }
      }
    }
    public byte[] Read(int ms) { return Io(null, InLen, ms); }
    void Send(params byte[] cmd) {
      byte[] r = new byte[OutLen]; Array.Copy(cmd, 0, r, 1, cmd.Length);
      if (Io(r, r.Length, 1000) == null) throw new Exception("Komut gonderilemedi (sure doldu)");
      Thread.Sleep(60);
    }
    public void AskSource() { Send(0xAB); }  public void AskPower() { Send(0xB0); }
    public void SetSource(int v) { if (v != 0 && v != 1) throw new ArgumentException(); Send(0xAA, (byte)v); }
    public void Dispose() { H.Dispose(); }
  }
}
