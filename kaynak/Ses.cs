using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Telefon ve PC icin ayri ses duzeyi, konusurken kisma. Yalniz Windows'un uygulama ses duzeylerini degistirir.
// Ilk duzeyler dosyada tutulur: program yarida kapansa bile sonraki acilista geri konur.
static partial class Mik {
  [ComImport, Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  interface IVolume_ { [PreserveSig] int SetMasterVolume(float v, ref Guid g); [PreserveSig] int GetMasterVolume(out float v); }
  class Oturum { public float Ilk, Konan; public double Carpan; }
  static readonly Dictionary<string, Oturum> acik = new Dictionary<string, Oturum>(); static readonly Dictionary<string, float> ilkler = new Dictionary<string, float>();
  static readonly string GeriYol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ses_geri.txt"); static string geriSon = "";
  public static bool SesIsi { get { return acik.Count > 0 || ilkler.Count > 0; } }
  public static void SesOku() { try { if (File.Exists(GeriYol)) foreach (string x in File.ReadAllLines(GeriYol)) { string[] p = x.Split('\t'); float v; if (p.Length == 2 && float.TryParse(p[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v)) ilkler[p[0]] = v; } } catch { } }
  static void GeriYaz() { List<string> l = new List<string>(); foreach (KeyValuePair<string, float> x in ilkler) l.Add(x.Key + "\t" + x.Value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)); string s = string.Join("\n", l.ToArray()); if (s == geriSon) return; geriSon = s; File.WriteAllLines(GeriYol, l.ToArray()); }

  // pc, tel: 0..1 kullanici duzeyi. kis: konusurken carpan (1 = kisma yok). konusan: mikrofonu kullananlar, onlarin sesi kisilmaz.
  public static void SesUygula(double pc, double tel, double kis, List<string> konusan) {
    Bul(0); Guid bos = Guid.Empty; HashSet<string> gorulen = new HashSet<string>(), kisik = new HashSet<string>(), biten = new HashSet<string>();
    foreach (Uc u in cikis) { ISessions_ se = null; try { if (((IManager_)u.Yon).GetSessionEnumerator(out se) != 0) { Yenile(0); continue; } int n; se.GetCount(out n);
        for (int i = 0; i < n; i++) { object so; if (se.GetSession(i, out so) != 0) continue; try { IControl2_ c = (IControl2_)so; int pid; if (c.IsSystem() == 0 || c.GetProcessId(out pid) == 0 && pid == 0) continue; string ad = Proc(pid); if (ad == "audiodg" || Steel(ad)) continue;
            string gor, id, tek; c.GetDisplayName(out gor); c.GetId(out id); c.GetInstanceId(out tek); if (id == null || tek == null) continue; // Telefon sesini bir sistem hizmeti calar; adi surecten okunamaz, oturum kimliginden taninir
            bool hizmet = id.IndexOf("\\svchost.exe", StringComparison.OrdinalIgnoreCase) >= 0, telefon = hizmet && (gor ?? "").Contains("A2DP"); if (hizmet && !telefon) continue;
            double f = (telefon ? tel : pc) * (konusan.Contains(ad) ? 1 : kis); gorulen.Add(tek); Oturum o; float v; IVolume_ sv = (IVolume_)so; if (sv.GetMasterVolume(out v) != 0) continue;
            if (!acik.TryGetValue(tek, out o)) { float ilk; bool var_ = ilkler.TryGetValue(id, out ilk); if (f > 0.999 && !var_) continue; o = new Oturum(); o.Ilk = var_ ? ilk : v; o.Konan = v; o.Carpan = 1; acik[tek] = o; }
            else if (Math.Abs(v - o.Konan) > 0.006) o.Ilk = o.Carpan > 0.05 ? (float)Math.Min(1, v / o.Carpan) : v;   // kullanici karistiricidan degistirmis
            if (f <= 0.999) { kisik.Add(id); ilkler[id] = o.Ilk; GeriYaz(); }
            float yeni = f > 0.999 ? o.Ilk : (float)(o.Ilk * f); if (Math.Abs(yeni - v) > 0.002) sv.SetMasterVolume(yeni, ref bos); sv.GetMasterVolume(out o.Konan); o.Carpan = f; if (f > 0.999) { acik.Remove(tek); biten.Add(id); }
          } finally { Free(so); } } } finally { Free(se); } }
    // Ayni programin birden cok oturumu olabilir: hepsi geri konduktan sonra unut
    foreach (string b in biten) if (!kisik.Contains(b)) ilkler.Remove(b);
    foreach (string t in new List<string>(acik.Keys)) if (!gorulen.Contains(t)) acik.Remove(t);
    GeriYaz();
  }
  // Mikrofona gelen anlik duzey. Mikrofonu zaten bir uygulama acmissa deger gelir; bu program mikrofonu acmaz.
  public static float MikTepe() { Bul(1); float m = 0, f; foreach (Uc u in giris) if (u.Kulak && u.Olc != null && ((IMeter_)u.Olc).GetPeakValue(out f) == 0 && f > m) m = f; return m; }
}

class Ses {
  public const double KisCarpan = 0.3, KonusEsik = 0.01, Birak = 1.5;
  readonly Ayar a; readonly Func<bool> aramada; readonly Action<string> log; volatile bool stop; public volatile bool Kisik; readonly Thread t;
  public Ses(Ayar ay, Func<bool> ar, Action<string> g) { a = ay; aramada = ar; log = g; t = new Thread(Loop); t.IsBackground = true; t.SetApartmentState(ApartmentState.MTA); t.Start(); }
  public void Stop() { stop = true; t.Join(2500); }
  void Loop() { double kis = 1; DateTime son = DateTime.MinValue, mikSon = DateTime.MinValue; List<string> kim = new List<string>(); Mik.SesOku();
    while (!stop) { int bekle = 400; try {
        bool ar = aramada(); if (!a.Kis || ar) kim.Clear(); else if (DateTime.UtcNow >= mikSon) { mikSon = DateTime.UtcNow.AddSeconds(0.5); kim = Mik.Users(null); }
        if (kim.Count > 0 && Mik.MikTepe() > KonusEsik) son = DateTime.UtcNow; bool konus = kim.Count > 0 && (DateTime.UtcNow - son).TotalSeconds < Birak; if (konus != Kisik) { Kisik = konus; log(konus ? "konusma: diger sesler kisildi" : "konusma bitti"); }
        double h = konus ? KisCarpan : 1; kis = h < kis ? Math.Max(h, kis - 0.25) : Math.Min(1, kis + 0.1);
        if (a.PcSes < 100 || a.TelSes < 100 || kis < 1 || Mik.SesIsi) Mik.SesUygula(a.PcSes / 100.0, a.TelSes / 100.0, kis, kim);
        bekle = kim.Count > 0 || kis < 1 ? 60 : 200;
      } catch (Exception x) { log("ses duzeyi: " + x.Message); bekle = 5000; } for (int i = 0; i < bekle && !stop; i += 50) Thread.Sleep(50); }
    try { Mik.SesUygula(1, 1, 1, new List<string>()); } catch (Exception x) { log("ses geri konamadi: " + x.Message); } }
}
