using System; using System.Collections.Generic;
static class KT { static int bad; delegate bool F(double t); delegate int M(double t);
 static void Run(string ad, double sure, F ses, F uyg, M med, F mik, F bag, string bekle, Action<Karar, double> ek) { Karar k = new Karar(0); int son = -1; List<string> o = new List<string>();
  for (int i = 0; i <= sure * 20; i++) { double t = i / 20.0; if (ek != null) ek(k, t); int s = k.Sec(t, ses(t), uyg(t), med(t), mik(t), bag(t)); if (s != son) { o.Add((s == 0 ? "PC@" : "TEL@") + t.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); son = s; } }
  string r = string.Join(" ", o.ToArray()); bool ok = r == bekle; if (!ok) bad++; Console.WriteLine((ok ? "TAMAM " : "HATA  ") + ad + ": " + r + (ok ? "" : "  beklenen " + bekle)); }
 static void Esit(string ad, bool r, bool bekle) { if (r != bekle) bad++; Console.WriteLine((r == bekle ? "TAMAM " : "HATA  ") + ad); }
 // Telefon bagliyken 20. saniyede kapanir, kopuk saniye sonra acilir. PC calarken telefon 5 sn sonra yeniden baglanir: arada telefona gecilmemeli
 static void KapatAc(string ad, double kopuk, string bekle) { Guc g = new Guc(); Karar k = new Karar(0); List<string> o = new List<string>(); bool kap = false, bir = false, telefonda = false; double ac = 20 + kopuk, bag = -1;
  for (int i = 0; i <= 2000; i++) { double t = i / 20.0; if (t == 20) g.Olay(0xB9, 2, false, t); if (t == ac) g.Olay(0xB9, 3, false, t); string z = t.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
   if (g.Kapali != kap) { kap = g.Kapali; o.Add((kap ? "KAPALI@" : "ACIK@") + z); if (!kap && bir) bag = t + 5; } if (g.Birak(t) && !bir) { bir = true; o.Add("BIRAK@" + z); }
   if (kap) { k.Kapandi(); continue; } if (k.Sec(t, true, true, 1, false, !bir || t >= bag) != 0) telefonda = true; }
  string r = string.Join(" ", o.ToArray()) + (telefonda ? " TELEFONA GECTI" : ""); bool ok = r == bekle; if (!ok) bad++; Console.WriteLine((ok ? "TAMAM " : "HATA  ") + ad + ": " + r + (ok ? "" : "  beklenen " + bekle)); }
 static int Main() { F h = t => false, e = t => true; M y = t => -1; string A = "PC@0.00 TEL@10.00";
  Run("sessiz PC", 30, h, h, y, h, h, A, null);
  Run("Windows bildirimi 2 sn", 30, t => t >= 20 && t < 22, h, y, h, h, A, null);
  Run("uygulama bildirimi 0.25 sn", 30, t => t >= 20 && t < 20.25, e, y, h, h, A, null);
  Run("uygulama sesi 1 sn", 30, t => t >= 20 && t < 21, e, y, h, h, A + " PC@20.30 TEL@22.95", null);
  Run("muzik ac-duraklat", 50, t => t >= 20 && t < 30, e, t => t >= 20 && t < 30 ? 1 : 0, h, h, A + " PC@20.00 TEL@30.95", null);
  Run("sarki arasi 8 sn", 60, t => t >= 20 && (t < 30 || t >= 38), e, t => t >= 20 ? 1 : 0, h, h, A + " PC@20.00", null);
  Run("oyun, 8 sn sessiz sahne", 60, t => t >= 20 && (t < 30 || t >= 38), e, y, h, h, A + " PC@20.30", null);
  Run("oyun bitti", 60, t => t >= 20 && t < 30, e, y, h, h, A + " PC@20.30 TEL@39.95", null);
  Run("muzik durdu oyun suruyor", 60, t => t >= 20 && (t < 40 || t >= 45), e, t => t >= 20 && t < 30 ? 1 : 0, h, h, A + " PC@20.00", null);
  Run("mikrofon", 40, h, h, y, t => t >= 20 && t < 25, h, A + " PC@20.00 TEL@27.95", null);
  Run("telefon PC'ye bagli", 40, h, h, y, h, t => t >= 20, A + " PC@20.00", null);
  Run("odadan cikip donme, PC caliyor", 60, e, e, t => 1, h, t => t < 20 || t >= 40, "PC@0.00 TEL@20.00 PC@40.00", null);
  Run("cikinca Discord acik", 60, e, e, y, e, t => t < 20 || t >= 40, "PC@0.00 TEL@20.00 PC@40.00", null);
  Run("kisayol oyunda", 40, e, e, y, h, h, "PC@0.00 TEL@15.00 PC@25.00", (k, t) => { if (t == 15 || t == 25) k.Degistir(); });
  // Arama 15-35: ses, medya, mikrofon ve baglanti degisse de telefondan ayrilmaz, bitince eski hale doner
  Run("arama kilidi, PC'de ses ve mikrofon", 50, e, e, t => 1, t => t >= 20 && t < 45, h, "PC@0.00 TEL@15.00 PC@35.00", (k, t) => { if (t == 15) k.Arama = true; if (t == 35) k.Arama = false; });
  Run("arama kilidi, baglanti gidip geliyor", 50, e, e, t => 1, h, t => ((int)t / 5) % 2 == 0, "PC@0.00 TEL@5.00 PC@10.00 TEL@15.00 PC@40.00 TEL@45.00 PC@50.00", (k, t) => { if (t == 15) k.Arama = true; if (t == 35) k.Arama = false; });
  Run("arama kilidi, elle secim korunur", 50, h, h, y, h, h, "PC@0.00 TEL@15.00 PC@35.00", (k, t) => { if (t == 5) k.Zorla = 0; if (t == 15) k.Arama = true; if (t == 35) k.Arama = false; });
  Run("telefonda kal 20 sn, PC'de ses ve mikrofon", 50, e, e, t => 1, e, h, "PC@0.00 TEL@15.00 PC@35.00", (k, t) => { if (t == 15) k.SureSon = 35; });
  Run("sure bitse de arama bolunmez", 50, e, e, t => 1, e, h, "PC@0.00 TEL@15.00 PC@40.00", (k, t) => { if (t == 15) k.SureSon = 30; if (t == 20) k.Arama = true; if (t == 40) k.Arama = false; });
  // Kulaklik kapaninca: durum hemen, telefonu birakma 15 sn sonra; kisa kopmada telefon hic birakilmaz
  KapatAc("kapandi, 60 sn sonra acildi", 60, "KAPALI@20.00 BIRAK@35.00 ACIK@80.00");
  KapatAc("8 sn menzil disi", 8, "KAPALI@20.00 ACIK@28.00");
  Guc g = new Guc(); g.Olay(0xB7, 60, false, 1); g.Olay(0xBB, 3, false, 2); Esit("pil ve sarj bildirimi kapatmaz", g.Kapali, false);
  g.Olay(0xB9, 2, false, 5); g.Olay(0xB7, 60, false, 6); Esit("pil bildirimi acmaz", g.Kapali, true); g.Olay(0xB9, 2, false, 12); Esit("yinelenen bildirim sureyi uzatmaz", g.Birak(20), true);
  g.Olay(0xAA, 1, true, 21); Esit("dugmeye basildi, acik", g.Kapali || g.Birak(40), false);
  // Baslarken ve uyaninca sorulan sorunun cevabi
  g = new Guc(); g.Cevap(2, 1); Esit("soruldu, zaten kapali: telefon beklemeden birakilir", g.Kapali && g.Birak(1), true); g.Olay(0xB9, 3, false, 5); Esit("sonra acildi", g.Kapali || g.Birak(40), false);
  g = new Guc(); g.Cevap(3, 1); Esit("soruldu, acik", g.Kapali || g.Birak(40), false); g.Olay(0xB9, 2, false, 50); Esit("sonra kapandi, 15 sn beklenir", g.Kapali && !g.Birak(64) && g.Birak(65), true);
  g = new Guc(); g.Cevap(-1, 1); g.Cevap(7, 1); Esit("cevap yok ya da bilinmiyor: acik sayilir", g.Kapali, false);
  Console.WriteLine(bad == 0 ? "hepsi tamam" : bad + " hata"); return bad; } }
