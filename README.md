# Arctis Nova 5: switch automatically between PC and phone (İkiSes)

If your SteelSeries Arctis Nova 5 gives you no PC sound while the phone is connected over Bluetooth, this small Windows tool switches the headset between PC and phone for you. It also lets you use Bluetooth and the 2.4 GHz dongle at the same time in practice, by playing your phone through the PC so you hear both together.

[Türkçe](#türkçe)

> **Unofficial.** İkiSes is a hobby project. It is not made, endorsed or supported by SteelSeries.

![İkiSes window with both sources playing](gorsel/pencere1.png)

The interface is in Turkish. The picture shows sample values.

## Why this exists

The Arctis Nova 5 can stay connected to the PC dongle and to a phone over Bluetooth, but on the headset we tested you hear only one of them. While it plays the phone, PC sound is silent and so is the PC microphone, until you press the button on the headset.

İkiSes solves this in two ways:

- **Automatic switching.** PC sound or a PC app using the microphone switches the headset to the PC. When the PC goes quiet, it goes back to the phone.
- **Both at once.** Connect the phone to the PC over Bluetooth and İkiSes plays it through the PC. **The two sounds are mixed on the PC, not inside the headset.**

## Features

- Separate volume for phone and PC, while the phone plays through the PC
- Lowers other sounds while you speak into the PC microphone
- Call lock (`Ctrl + Alt + F10`): stays on the phone until you turn it off
- Stay on the phone for 15, 30 or 60 minutes
- Notices when the headset is turned off, shows it, and after 15 seconds lets go of the phone so its sound does not play into a headset that is off. Reconnects when the headset is back
- Headset battery, from what the headset reports by itself
- Manual switch (`Ctrl + Alt + F9`)
- Starts with Windows. This is on by default, with a switch in the settings

## Supported headset

Tested only on one **Arctis Nova 5**, USB ID `1038:2232`, on Windows 11 with SteelSeries GG and Sonar installed. The tool sends nothing to devices with another USB ID. Other models, Windows 10 and PCs without Sonar are untested.

## What has been tested

Tried on the real headset: automatic switching, both sounds together, separate volumes, the call lock against PC sound and an open PC microphone, starting the 15-minute stay, and turning the Windows startup entry on and off.

Releasing the phone from the PC and connecting it again was tried with a real phone, by triggering it from a test program. Starting İkiSes while the headset is off was tried on the real headset: it shows the headset as off and leaves the phone alone.

Not fully tested yet:

- the whole chain of turning the headset off and on again (the "off" message was seen on the real headset, the "on" message is known only from another project)
- asking the headset again after the PC really sleeps and wakes up (tested only by freezing the program for 35 seconds)
- a real phone call
- lowering sounds with a real voice (tested only with the speech threshold removed)
- the battery level on screen
- the end of the timed stay on the headset (tested only in simulation)
- starting after a real Windows restart

## Build and run

There is no ready-made download yet. You need Windows 10 version 2004 or later. The build uses the compiler that ships with Windows, so there is nothing else to install.

1. Download this repository.
2. Run `derle.cmd`.
3. Open `IkiSes.exe`. It does not need admin rights.

Tests for the switching logic: `test\test.cmd`

## Hear phone and PC together

1. Turn on Bluetooth on the PC and pair the phone in Windows settings.
2. Choose the PC as the audio output on the phone.
3. Wait until the window says "İkisi birlikte" (both together).

## Known limits

- The tool cannot detect phone calls. Turn on the call lock yourself.
- The headset needs about 0.9 seconds to switch (measured once, on the microphone), so your first word can be cut off.
- Out of dongle range the tool cannot reach the headset. Select the phone before you leave the room.
- Long notification sounds may trigger a switch.
- İkiSes asks the headset whether it is on only when İkiSes starts and when the PC wakes up. If no answer comes, it treats the headset as on until the headset reports a change.
- Going out of dongle range may look the same as turning the headset off.
- The battery level appears only after the headset reports a change.

## What it changes

It sends the headset only three commands: read the audio source (`0xAB`), set it (`0xAA 0` or `0xAA 1`), and ask whether the headset is on (`0xB0`, read only, sent only when İkiSes starts and when the PC wakes up). It does not change SteelSeries GG settings or firmware, does not use the internet and does not record audio. It keeps its settings and a small log (`ikises.log`) next to the program, on your PC only. Volume and ducking use the per-app volume in Windows and are restored afterwards.

The command details come from [Arctis Sound Manager](https://github.com/loteran/Arctis-Sound-Manager), whose README states GPL-3.0. None of its code is used here.

## License

[MIT](LICENSE). SteelSeries and Arctis are trademarks of their owner and are used only to describe compatibility. Use at your own risk.

---

## Türkçe

### Arctis Nova 5: bilgisayar ve telefon arasında otomatik geçiş

SteelSeries Arctis Nova 5'te telefon Bluetooth ile bağlıyken bilgisayardan ses gelmiyorsa, bu küçük Windows aracı kulaklığı bilgisayar ile telefon arasında senin yerine geçirir. Telefonun sesini bilgisayardan çalarak Bluetooth'u ve 2.4 GHz dongle'ı aynı anda kullanıyormuş gibi iki sesi birlikte duymanı da sağlar.

> **Resmî değildir.** İkiSes bir hobi projesidir. SteelSeries tarafından yapılmadı, onaylanmadı ve desteklenmiyor.

### Neden var

Arctis Nova 5 hem dongle'a hem telefona bağlı kalabiliyor, ama denediğimiz kulaklıkta ikisinden yalnız biri duyuluyor. Telefon çalarken, kulaklıktaki tuşa basana kadar bilgisayarın sesi ve mikrofonu susuyor.

İkiSes bunu iki yolla çözer:

- **Otomatik geçiş.** Bilgisayarda ses başlayınca ya da bir uygulama mikrofonu açınca bilgisayara, ses durunca telefona geçer.
- **İkisi birlikte.** Telefonu bilgisayara Bluetooth ile bağlarsan sesi bilgisayardan çalar. **İki ses kulaklığın içinde değil, bilgisayarda birleşir.**

### Özellikler

- Telefon bilgisayardan çalarken, telefon ve bilgisayar için ayrı ses düzeyi
- Bilgisayar mikrofonuna konuşurken diğer sesleri kısma
- Arama kilidi (`Ctrl + Alt + F10`): kapatana kadar telefonda kalır
- 15, 30 ya da 60 dakika telefonda kalma
- Kulaklığın kapandığını fark eder, gösterir ve 15 saniye sonra telefonu bırakır, böylece telefonun sesi kapalı kulaklığa gitmez. Kulaklık açılınca yeniden bağlar
- Kulaklığın kendi bildirdiği pil düzeyi
- Elle geçiş (`Ctrl + Alt + F9`)
- Windows ile açılma. Baştan açık gelir, ayarlarda anahtarı vardır

### Desteklenen kulaklık

Yalnız bir adet **Arctis Nova 5** ile denendi: USB kimliği `1038:2232`, Windows 11, SteelSeries GG ve Sonar kurulu. Araç başka kimlikteki cihaza komut göndermez. Diğer modeller, Windows 10 ve Sonar olmayan bilgisayarlar denenmedi.

### Neler denendi

Gerçek kulaklıkta denendi: otomatik geçiş, iki sesin birlikte gelmesi, ayrı ses düzeyleri, PC sesi ve açık PC mikrofonuna karşı arama kilidi, 15 dakikalık kalmanın başlaması, Windows ile açılma kaydının açılıp kapanması.

Telefonun bilgisayardan bırakılıp yeniden bağlanması gerçek telefonla, bir deneme programından tetiklenerek denendi. İkiSes'i kulaklık kapalıyken başlatmak gerçek kulaklıkta denendi: kulaklığı kapalı gösteriyor ve telefona dokunmuyor.

Henüz tam denenmedi:

- kulaklığı kapatıp açınca her şeyin sırayla çalışması ("kapandı" bildirimi gerçek kulaklıkta görüldü, "açıldı" bildirimi yalnız başka bir projeden biliniyor)
- bilgisayar gerçekten uyuyup uyanınca kulaklığa yeniden sorma (yalnız program 35 saniye dondurularak denendi)
- gerçek bir telefon araması
- gerçek sesle konuşurken kısma (yalnız konuşma eşiği kaldırılarak denendi)
- pil düzeyinin ekranda görünmesi
- süreli kalmanın kulaklıkta kendiliğinden bitmesi (yalnız benzetimle denendi)
- Windows yeniden başlayınca açılma

### Derleme ve çalıştırma

Henüz hazır indirme yok. Windows 10 sürüm 2004 ya da üstü gerekir. Windows ile gelen derleyici kullanılır, başka program gerekmez.

1. Bu depoyu indir.
2. `derle.cmd` dosyasını çalıştır.
3. `IkiSes.exe` dosyasını aç. Yönetici izni istemez.

Geçiş mantığının testleri: `test\test.cmd`

### Telefonu ve bilgisayarı birlikte duymak

1. Bilgisayarın Bluetooth'unu aç, telefonu Windows ayarlarından eşleştir.
2. Telefonda ses çıkışı olarak bilgisayarı seç.
3. Pencerede "İkisi birlikte" yazmasını bekle.

### Bilinen sınırlar

- Araç telefon aramasını algılayamaz. Arama kilidini kendin açmalısın.
- Kulaklığın geçişi yaklaşık 0,9 saniye sürüyor (mikrofonda bir kez ölçüldü), ilk kelime yutulabilir.
- Dongle'ın menzili dışında araç kulaklığa ulaşamaz. Odadan çıkmadan önce telefonu seç.
- Uzun bildirim sesleri geçiş yaptırabilir.
- İkiSes kulaklığın açık olup olmadığını yalnız kendisi başlarken ve bilgisayar uyanınca sorar. Cevap gelmezse, kulaklık bir değişiklik bildirene kadar açık sayar.
- Dongle menzilinden çıkmak, kulaklığı kapatmakla aynı görünebilir.
- Pil düzeyi, kulaklık bir değişiklik bildirince görünür.

### Neyi değiştirir

Kulaklığa yalnız üç komut gönderir: ses kaynağını oku (`0xAB`), seç (`0xAA 0` ya da `0xAA 1`) ve açık mı diye sor (`0xB0`, yalnız okur, yalnız İkiSes başlarken ve bilgisayar uyanınca gönderilir). SteelSeries GG ayarlarını ve kulaklık yazılımını değiştirmez, internete bağlanmaz, ses kaydetmez. Ayarlarını ve küçük bir günlüğü (`ikises.log`) yalnız senin bilgisayarında, programın yanında tutar. Ses düzeyi ve kısma Windows'un uygulama ses düzeyini kullanır, sonra eski hâline getirir.

Komut bilgisi [Arctis Sound Manager](https://github.com/loteran/Arctis-Sound-Manager) projesinden alındı (README'sinde GPL-3.0 yazıyor). O projenin kodu kullanılmadı.

Lisans: [MIT](LICENSE). SteelSeries ve Arctis sahiplerinin markalarıdır, yalnız uyumluluğu anlatmak için geçer. Kullanım sorumluluğu sana aittir.
