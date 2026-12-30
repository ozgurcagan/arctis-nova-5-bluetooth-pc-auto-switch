using System;
using System.Collections.Generic;
using System.Threading;
using Windows.Devices.Enumeration;
using Windows.Devices.Radios;
using Windows.Media.Audio;

// Telefonun sesini Windows'un kendi ozelligiyle PC'ye alir. Eslestirme yapmaz, Bluetooth'u acmaz.
class Telefon {
  class B { public AudioPlaybackConnection c; public string ad; public bool acik; public DateTime dene; }
  readonly Dictionary<string, B> l = new Dictionary<string, B>(); readonly Action<string> log; volatile bool stop;
  // Kulaksiz: ilk durum ogrenilene kadar da dogrudur. Kulaklik kapaliyken telefon PC'ye bagli tutulmaz, yoksa sesi bosa gider
  public volatile bool Istek = true, Bagli, Kulaksiz = true; bool Ac { get { return Istek && !Kulaksiz; } } public volatile string Ad = "", Durum = "Bakılıyor...";
  public Telefon(Action<string> g) { log = g; Thread t = new Thread(Loop); t.IsBackground = true; t.SetApartmentState(ApartmentState.MTA); t.Start(); }
  public void Stop() { stop = true; }
  void Guncelle() { bool a = false; string ad = ""; lock (l) foreach (B b in l.Values) if (b.acik) { a = true; ad = b.ad; } if (a != Bagli) log(a ? "telefon PC'ye baglandi" : "telefonun PC baglantisi kesildi"); Ad = ad; Bagli = a; }
  static void Dur(Windows.Foundation.IAsyncInfo o, int ms) { for (int i = 0; o.Status == Windows.Foundation.AsyncStatus.Started; i += 20) { if (i > ms) { o.Cancel(); throw new TimeoutException("Bluetooth yanıt vermedi"); } Thread.Sleep(20); } }
  static T Bekle<T>(Windows.Foundation.IAsyncOperation<T> o, int ms) { Dur(o, ms); return o.GetResults(); }
  void Kapat() { lock (l) { foreach (B b in l.Values) try { b.c.Dispose(); } catch { } l.Clear(); } Guncelle(); }
  void Loop() { string sel = null; while (!stop) { try {
      if (!Ac) { Kapat(); Durum = Istek ? "Kulaklık kapalı. Açılınca telefon yeniden bağlanır." : "Kapalı"; Thread.Sleep(500); continue; }
      // Bagliyken cihaz aranmaz, yalniz baglanti durumuna bakilir
      if (Bagli) { lock (l) foreach (B b in l.Values) b.acik = b.c.State == AudioPlaybackConnectionState.Opened; Guncelle(); if (Bagli) { Durum = "Bağlı: " + Ad; Uyu(1); continue; } }
      bool var_ = false, on = false; foreach (Radio r in Bekle(Radio.GetRadiosAsync(), 8000)) if (r.Kind == RadioKind.Bluetooth) { var_ = true; on |= r.State == RadioState.On; }
      if (!on) { Kapat(); Durum = var_ ? "PC'nin Bluetooth'u kapalı" : "PC'de Bluetooth yok"; Uyu(5); continue; }
      if (sel == null) sel = AudioPlaybackConnection.GetDeviceSelector();
      HashSet<string> gor = new HashSet<string>();
      foreach (DeviceInformation d in Bekle(DeviceInformation.FindAllAsync(sel), 10000)) { gor.Add(d.Id); bool v; lock (l) v = l.ContainsKey(d.Id); if (v) continue;
        AudioPlaybackConnection c = AudioPlaybackConnection.TryCreateFromId(d.Id); if (c == null) continue; B b = new B(); b.c = c; b.ad = d.Name;
        lock (l) l[d.Id] = b; Windows.Foundation.IAsyncAction st = c.StartAsync(); Dur(st, 8000); st.GetResults(); log("telefon bulundu, ses almaya hazir"); }
      List<B> bs = new List<B>(); lock (l) { foreach (string id in new List<string>(l.Keys)) if (!gor.Contains(id)) { try { l[id].c.Dispose(); } catch { } l.Remove(id); } bs.AddRange(l.Values); }
      foreach (B b in bs) { b.acik = b.c.State == AudioPlaybackConnectionState.Opened;
        if (!b.acik && DateTime.UtcNow >= b.dene) { b.dene = DateTime.UtcNow.AddSeconds(20); AudioPlaybackConnectionOpenResult r = Bekle(b.c.OpenAsync(), 15000); b.acik = r.Status == AudioPlaybackConnectionOpenResultStatus.Success; if (!b.acik) log("telefon acilamadi: " + r.Status); } }
      Guncelle(); Durum = Bagli ? "Bağlı: " + Ad : bs.Count == 0 ? "PC'ye eşleşmiş telefon yok" : "Telefon bekleniyor: " + bs[0].ad; for (int q = 0; q < 6 && !stop && Ac; q++) { Uyu(1); foreach (B b in bs) b.acik = b.c.State == AudioPlaybackConnectionState.Opened; Guncelle(); Durum = Bagli ? "Bağlı: " + Ad : bs.Count == 0 ? "PC'ye eşleşmiş telefon yok" : "Telefon bekleniyor: " + bs[0].ad; }
    } catch (Exception x) { Exception y = x.InnerException ?? x; Durum = "Bağlanamadı: " + y.Message; log("bluetooth: " + y.Message); Uyu(10); } } Kapat(); }
  void Uyu(int sn) { bool i = Ac; for (int k = 0; k < sn * 5 && !stop && Ac == i; k++) Thread.Sleep(200); }
}
