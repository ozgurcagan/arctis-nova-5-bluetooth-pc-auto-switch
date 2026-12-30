// Hangi ses dinlenecek? 0 = PC, 1 = telefon. Zaman saniye. Donanima dokunmaz, tek basina sinanabilir.
// medya: 1 = Windows'a gore bir muzik/video caliyor, 0 = hepsi durmus, -1 = bilinen medya yok
class Karar {
  public const double MedyaOnay = 0, SesOnay = 0.3, Bosluk = 1.0, MikBekle = 3, DurdurBekle = 1.0, KisaBekle = 2, KisaSes = 3, CalarkenBekle = 30;
  public int Zorla = -1; public double Sessizlik = 10; public bool Uzakta, Arama; public double SureSon; public string Neden = "";
  double basla = -99, sonSes = -99, sonCalma, calBas = -99, sonMedya = -99, sonMik = -99; bool caliyor = true, medyali, bagOnce, mikOnce; int simdi;
  public double SesBasi { get { return basla; } }
  public Karar(double t) { sonCalma = t; }              // acilista PC'den baslar
  // ses: kulakliga giden ses var; uygulama: bu ses bir uygulamadan (Windows sistem sesi degil)
  public int Sec(double t, bool ses, bool uygulama, int medya, bool mik, bool bag) {
    if (ses && (simdi == 0 || uygulama)) { if (t - sonSes > Bosluk) basla = t; sonSes = t;
      if (simdi == 0 && !Uzakta || t - basla >= (medya == 1 ? MedyaOnay : SesOnay) - 1e-6) { if (!caliyor) { caliyor = true; calBas = basla; } sonCalma = t; if (medya == 1) { medyali = true; sonMedya = t; } else if (t - sonMedya > 2) medyali = false; } }
    if (mik) { if (!mikOnce) Uzakta = false; sonMik = t; } mikOnce = mik;
    if (bag) Uzakta = false; else if (bagOnce) Uzakta = true; bagOnce = bag;
    double bekle = medya == 1 && medyali ? System.Math.Max(Sessizlik, CalarkenBekle) : medyali ? DurdurBekle : sonCalma - calBas < KisaSes ? KisaBekle : Sessizlik;
    bool cal = caliyor && t - sonCalma < bekle; if (!cal) { caliyor = medyali = false; Uzakta = false; }
    int s; if (SureSon <= t) SureSon = 0;
    // Arama kilidi her seyin onunde: ses, mikrofon, sure ve baglanti gecis yaptiramaz
    if (Arama) { s = 1; Neden = "arama"; }
    else if (SureSon > t) { s = 1; Neden = "sure"; }
    else if (Zorla >= 0) { s = Zorla; Neden = "sen"; }
    else if (bag) { s = 0; Neden = "bag"; }
    else if (Uzakta) { s = 1; Neden = "uzak"; }
    else if (t - sonMik < MikBekle) { s = 0; Neden = "mik"; }
    else if (cal) { s = 0; Neden = "ses"; }
    else { s = 1; Neden = "sessiz"; }
    return simdi = s;
  }
  // Kulaklik kapaliyken: telefonu biz biraktik, uzaklasmis sayma
  public void Kapandi() { Uzakta = bagOnce = false; }
  // Kisayol: otomatikteyken obur sese gecer, bir daha basinca otomatige doner
  public void Degistir() { Zorla = Zorla >= 0 ? -1 : 1 - simdi; }
}

// Kulaklik acik mi? Kulaklik bunu kendi bildirir: B9 02 kapandi, B9 03 acildi. Yalniz program baslarken ve PC uyaninca bir kez sorulur (B0); cevap gelmezse acik sayilir.
// Menzilden cikinca da ayni bildirim gelebilir, bu yuzden telefon hemen degil Bekle saniye sonra birakilir.
class Guc {
  public const double Bekle = 15; const double Acik = double.PositiveInfinity; double kap = Acik;
  public bool Kapali { get { return kap != Acik; } }
  public bool Birak(double t) { return Kapali && t - kap >= Bekle; }
  // tus: kulakliktaki dugmeye basilmis, demek ki acik
  public void Olay(int kod, int deger, bool tus, double t) { if (kod == 0xB9 && deger == 2) { if (!Kapali) kap = t; } else if (kod == 0xB9 && deger == 3 || tus) kap = Acik; }
  // Sorunun cevabi: 2 kapali, 3 acik. Zaten kapaliysa kisa kopma degildir, telefon beklemeden birakilir
  public void Cevap(int deger, double t) { if (deger == 2) kap = t - Bekle; else if (deger == 3) kap = Acik; }
  public void Sifirla() { kap = Acik; }
}
