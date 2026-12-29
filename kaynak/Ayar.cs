using System;
using System.Collections.Generic;
using System.IO;

// Aracin kendi ayarlari. Programin yaninda ayar.txt icinde durur.
class Ayar {
  public volatile int Sn = 10, PcSes = 100, TelSes = 100, Pil = -1; public volatile bool Bt = true, Kis = true, Baslat = true; public string PilZaman = "";
  static readonly string Yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ayar.txt"); readonly object k = new object();
  static int Ara(int v, int a, int b) { return Math.Max(a, Math.Min(b, v)); }
  public Ayar() { try { if (!File.Exists(Yol)) return; foreach (string x in File.ReadAllLines(Yol)) { int i = x.IndexOf('='), v; if (i < 0) continue; string ad = x.Substring(0, i), d = x.Substring(i + 1); if (ad == "pil_zaman") { PilZaman = d; continue; } if (!int.TryParse(d, out v)) continue;
        switch (ad) { case "sessizlik": Sn = Ara(v, 3, 120); break; case "telefon_pc": Bt = v != 0; break; case "pc_ses": PcSes = Ara(v, 0, 100); break; case "telefon_ses": TelSes = Ara(v, 0, 100); break; case "konusurken_kis": Kis = v != 0; break; case "windows_ile_ac": Baslat = v != 0; break; case "pil": Pil = Ara(v, -1, 100); break; } }
      // Eski pil bilgisi yaniltir: 3 saatten eskiyse yenisini bekle
      DateTime z; if (!DateTime.TryParseExact(PilZaman, "dd.MM.yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out z) || Math.Abs((DateTime.Now - z).TotalHours) > 3) { Pil = -1; PilZaman = ""; } } catch { } }
  public void Yaz() { lock (k) try { File.WriteAllLines(Yol, new string[] { "sessizlik=" + Sn, "telefon_pc=" + (Bt ? 1 : 0), "pc_ses=" + PcSes, "telefon_ses=" + TelSes, "konusurken_kis=" + (Kis ? 1 : 0), "windows_ile_ac=" + (Baslat ? 1 : 0), "pil=" + Pil, "pil_zaman=" + PilZaman }); } catch { } }

  // Windows ile acilma: yalniz bu kullanici icin, yonetici izni istemez
  public static void Baslangic(bool ac) { using (Microsoft.Win32.RegistryKey r = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")) {
      string yol = "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\" /sessiz"; if (ac) { if (r.GetValue("IkiSes") as string != yol) r.SetValue("IkiSes", yol); } else r.DeleteValue("IkiSes", false); } }
}
