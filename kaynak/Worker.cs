using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

class Worker {
  readonly object k = new object(), kk = new object(); readonly AutoResetEvent wake = new AutoResetEvent(false); readonly Stopwatch saat = Stopwatch.StartNew();
  volatile bool stop, recheck = true, test; volatile int src = -1, tus = -1, sor = 3, bildirim; double uyandi = -99; volatile string who = "", neden = ""; Thread ana;
  readonly Karar karar = new Karar(0); readonly Guc guc = new Guc(); public readonly Telefon Tel;
  public readonly Ayar A = new Ayar(); public readonly Ses S;
  public Worker() { karar.Sessizlik = A.Sn; Tel = new Telefon(Log); Tel.Istek = A.Bt; S = new Ses(A, delegate { return Arama; }, Log); }
  public void Uygula() { lock (kk) karar.Sessizlik = A.Sn; Tel.Istek = A.Bt; A.Yaz(); }
  // Secilen sure boyunca telefonda kal; 0 iptal
  public void Sureli(int dk) { lock (kk) karar.SureSon = dk == 0 ? 0 : saat.Elapsed.TotalSeconds + dk * 60; Log("telefonda kal: " + dk + " dk"); wake.Set(); }
  public int Kalan { get { lock (kk) { double r = karar.SureSon - saat.Elapsed.TotalSeconds; return karar.SureSon > 0 && r > 0 ? (int)Math.Ceiling(r / 60) : 0; } } }
  public int Zorla { get { lock (kk) return karar.Zorla; } set { lock (kk) { karar.Zorla = value; karar.SureSon = 0; guc.Sifirla(); } Log("secim: " + (value < 0 ? "otomatik" : value == 0 ? "PC" : "telefon")); wake.Set(); } }
  public void Kisayol() { int z; lock (kk) { if (karar.SureSon > 0) { karar.SureSon = 0; karar.Zorla = -1; } else karar.Degistir(); z = karar.Zorla; } Log("kisayol: " + (z < 0 ? "otomatik" : z == 0 ? "PC" : "telefon")); wake.Set(); }
  public bool Arama { get { lock (kk) return karar.Arama; } set { lock (kk) karar.Arama = value; Log(value ? "arama kilidi acildi" : "arama kilidi kapandi"); wake.Set(); } }
  public bool Kapali { get { lock (kk) return guc.Kapali; } }
  public int Src { get { return src; } } public string Neden { get { return neden; } } public string Who { get { return who; } } public bool Test { get { return test; } }
  static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ikises.log");
  string last = "";
  public void Log(string s) { lock (k) { if (s == last) return; last = s; try {
    FileInfo f = new FileInfo(LogPath); if (f.Exists && f.Length > 300000) f.Delete();
    File.AppendAllText(LogPath, DateTime.Now.ToString("dd.MM HH:mm:ss.fff ") + s + Environment.NewLine); } catch { } } }
  public void Start() { ana = new Thread(Loop); ana.IsBackground = true; ana.SetApartmentState(ApartmentState.MTA); ana.Start(); Thread b = new Thread(Listen); b.IsBackground = true; b.Start(); }
  // Kapanirken kulakligi PC sesinde birakir
  public void Stop() { stop = true; S.Stop(); Tel.Stop(); wake.Set(); if (ana != null) ana.Join(3000); }

  static int Ask(Hid.Dev d) { d.AskSource(); return Cevap(d, 0xAB); }
  static int Cevap(Hid.Dev d, int kod) { Stopwatch w = Stopwatch.StartNew();
    while (w.ElapsedMilliseconds < 1500) { byte[] r = d.Read(300); if (r != null && r.Length > 2 && r[1] == kod) return r[2]; } return -1; }

  // Kulakligin kendi gonderdigi olaylar (tus, pil): yalniz dinler, soru sormaz.
  void Listen() { bool ilk = true; while (!stop) { try { using (Hid.Dev e = new Hid.Dev("mi_05", false)) { // Dongle uyanistan sonra yeniden baglandiysa sor, baska zaman eski bilgiyi unut
      lock (kk) { if (!ilk) { if (saat.Elapsed.TotalSeconds - uyandi < 60) sor = 3; else guc.Sifirla(); } ilk = false; } recheck = true; wake.Set();
      while (!stop) { byte[] r = e.Read(5000); if (r == null) continue; Log("olay " + BitConverter.ToString(r, 1, Math.Min(4, r.Length - 1))); bool dugme = r.Length > 3 && r[1] == 0xAA && r[3] == 3 && r[2] <= 1; if (r.Length > 2) lock (kk) { if (r[1] == 0xB9 || dugme) bildirim++; guc.Olay(r[1], r[2], dugme, saat.Elapsed.TotalSeconds); } if (dugme) tus = r[2]; else if (r.Length > 2 && r[1] == 0xB7 && r[2] <= 100) { A.PilZaman = DateTime.Now.ToString("dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture); A.Pil = r[2]; A.Yaz(); } else recheck = true; wake.Set(); } } }
    catch (Exception x) { Log("dinleme: " + x.Message); Thread.Sleep(5000); } } }

  void Loop() {
    double next = 0, mikSon = -1, medSon = -1; bool mic = false; int med = -1; string kim = ""; bool erken = true, kapali = false; double erkenT = -1, once = 0, sorT = 0; Medya.Durum();
    while (!stop) {
      try {
        // Ayri bir olcum programi calisirken araya girme
        EventWaitHandle tv; if (EventWaitHandle.TryOpenExisting("IkiSes_test", out tv)) { tv.Dispose(); test = true; src = -1; recheck = true; next = 0; once = saat.Elapsed.TotalSeconds; wake.WaitOne(500); continue; }
        test = false; double t = saat.Elapsed.TotalSeconds;
        // PC uyuyup uyandiysa arada gelen bildirim kacmis olabilir: yeniden sor
        lock (kk) if (t - once > 30) { uyandi = t; guc.Sifirla(); sor = 3; sorT = 0; }
        if (sor > 0 && t >= sorT) { int b0 = bildirim, v = -1; string hata = "cevap yok"; try { using (Hid.Dev d = new Hid.Dev("mi_03", true)) { d.AskPower(); v = Cevap(d, 0xB0); } } catch (Exception x) { hata = x.Message; }
          t = saat.Elapsed.TotalSeconds; lock (kk) { if (v >= 0 && bildirim == b0) guc.Cevap(v, t); if (v >= 0) sor = 0; else { sor--; sorT = t + 3; } } Log("kulakliga soruldu: " + (v == 2 ? "kapali" : v == 3 ? "acik" : v >= 0 ? "bilinmeyen cevap " + v : hata)); }
        bool birak; lock (kk) { birak = guc.Birak(t); if (guc.Kapali) karar.Kapandi(); if (guc.Kapali != kapali) { kapali = !kapali; recheck = true; next = 0; Log(kapali ? "kulaklik kapandi ya da menzilden cikti" : "kulaklik acik"); } } once = t;
        if (birak && !Tel.Kulaksiz && Tel.Istek) Log("telefon birakildi, kulaklik kapali"); Tel.Kulaksiz = birak;
        if (kapali) { src = -1; neden = "kapali"; wake.WaitOne(500); continue; }
        if (t - mikSon >= 0.25) { mikSon = t; List<string> u = Mik.Users(null); mic = u.Count > 0; if (mic) who = u[0]; }
        bool kul = Mik.Tepe() > 0.001f, uyg = false, ses = kul;
        // Telefondayken sese Sonar'in girisinde bakilir, kulakliga ulasmasi beklenmez. O ses kulakliga hic gelmiyorsa bu yol birakilir.
        if (kul) { erken = true; erkenT = -1; } else if (src == 0 && erkenT >= 0 && t - erkenT > 1) { erken = false; erkenT = -1; }
        if (src != 0 && !kul && erken) ses = Mik.ErkenTepe() > 0.001f; int want; string nd; double bas;
        // Oturumlara yalniz gerektiginde bakilir: telefondayken ses gelince hemen, PC'deyken seyrek
        if (src != 0) { if (ses) { uyg = Mik.UygulamaSesi(out kim); if (uyg) med = Medya.Durum(); } } else if (t - medSon >= 0.3) { medSon = t; med = Medya.Durum(); }
        lock (kk) { int b = tus; if (b >= 0) { tus = -1; src = b; karar.Arama = false; karar.SureSon = 0; karar.Zorla = -1; if (karar.Sec(t, ses, uyg, med, mic, Tel.Bagli) != b) karar.Zorla = b; }
          want = karar.Sec(t, ses, uyg, med, mic, Tel.Bagli); nd = karar.Neden; bas = karar.SesBasi; }
        if ((src != want || recheck) && t >= next) { recheck = false;
          using (Hid.Dev d = new Hid.Dev("mi_03", true)) { int s = src >= 0 && src != want ? src : Ask(d);
            if (s >= 0 && s != want) { double t0 = saat.Elapsed.TotalSeconds; d.SetSource(want); s = Ask(d); if (nd == "ses") { if (!kul) erkenT = t; Log(string.Format("sure: {0} {1}, sesin basindan komuta {2:0} ms", kim, med == 1 ? "medya" : "ses", (t0 - bas) * 1000)); } Log((want == 0 ? "PC'ye" : "telefona") + " gecildi (" + nd + (nd == "mik" ? " " + who : "") + "), okunan " + s); }
            src = s; next = t + (s == want ? 0.5 : 10); } }
        neden = nd;
      } catch (Exception x) { src = -1; recheck = true; next = saat.Elapsed.TotalSeconds + 10; Log("hata: " + x.Message); }
      wake.WaitOne(src == 1 ? 15 : 100);
    }
    try { using (Hid.Dev d = new Hid.Dev("mi_03", true)) d.SetSource(0); Log("kapandi, PC sesinde birakildi"); } catch { }
  }
}
