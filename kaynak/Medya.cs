using System;
using System.Threading;
using Windows.Media.Control;
// Windows'un medya denetiminden yalniz "caliyor mu" bilgisini okur.
static class Medya {
  static GlobalSystemMediaTransportControlsSessionManager m; static DateTime dene;
  public static int Durum() { try {
      if (m == null) { if (DateTime.UtcNow < dene) return -1; dene = DateTime.UtcNow.AddSeconds(30); var o = GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        for (int i = 0; o.Status == Windows.Foundation.AsyncStatus.Started && i < 100; i++) Thread.Sleep(20); if (o.Status != Windows.Foundation.AsyncStatus.Completed) return -1; m = o.GetResults(); }
      int r = -1; foreach (var s in m.GetSessions()) { var b = s.GetPlaybackInfo(); if (b == null) continue; if (b.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing) return 1; r = 0; } return r;
    } catch { m = null; return -1; } }
}
