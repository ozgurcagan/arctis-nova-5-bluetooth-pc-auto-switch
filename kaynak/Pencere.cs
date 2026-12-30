using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using D = System.Drawing;
using WF = System.Windows.Forms;

// Pencerenin gosterdigi her sey
class Durum { public int Src = -1, Zorla = -1, Sn = 10; public string Neden = "", Kim = "", Bt = ""; public bool Kapali, Bagli, BtIstek = true, Test, Kisayol = true, Arama, Kis = true, Kisik, Baslat = true; public int PcSes = 100, TelSes = 100, Pil = -1, Kalan; public string PilZaman = ""; }

class Pencere {
  static readonly Color Pc = C("#5AB0FF"), Tel = C("#FFB454"), Sonuk = C("#2A313C"), Soluk = C("#9AA5B5"), Yazi = C("#EEF1F6");
  static Color C(string s) { return (Color)ColorConverter.ConvertFromString(s); }
  public readonly Window W; public Action<int> Sec; public Action Ara; public Action<int> Sureli; public Action Kaydet; public Ayar A; int eskiHal = -2;
  T F<T>(string n) where T : class { return W.FindName(n) as T; }
  const string Xaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' Title='İkiSes' Width='440' SizeToContent='Height' ResizeMode='CanMinimize' WindowStartupLocation='CenterScreen' Background='#12151B' Foreground='#EEF1F6' FontFamily='Segoe UI Variable Text, Segoe UI' FontSize='13.5' UseLayoutRounding='True' TextOptions.TextFormattingMode='Ideal'>
<Window.Resources>
 <Style x:Key='Odak'><Setter Property='Control.Template'><Setter.Value><ControlTemplate><Border BorderBrush='#EEF1F6' BorderThickness='2' CornerRadius='14' Margin='-3'/></ControlTemplate></Setter.Value></Setter></Style>
 <Style x:Key='Kart' TargetType='Button'><Setter Property='Cursor' Value='Hand'/><Setter Property='FocusVisualStyle' Value='{StaticResource Odak}'/><Setter Property='HorizontalContentAlignment' Value='Stretch'/>
  <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border x:Name='b' Background='#1B2029' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='2' CornerRadius='14' Padding='16,14'><ContentPresenter/></Border>
   <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Background' Value='#222935'/></Trigger><Trigger Property='IsPressed' Value='True'><Setter TargetName='b' Property='Background' Value='#28303D'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
 <Style x:Key='Kucuk' TargetType='Button'><Setter Property='Foreground' Value='#EEF1F6'/><Setter Property='FontSize' Value='16'/><Setter Property='Width' Value='32'/><Setter Property='Height' Value='32'/><Setter Property='Cursor' Value='Hand'/>
  <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border x:Name='b' Background='#2A313C' CornerRadius='8'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center' Margin='0,-2,0,0'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Background' Value='#38414F'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
 <Style x:Key='Anahtar' TargetType='CheckBox'><Setter Property='Cursor' Value='Hand'/><Setter Property='VerticalAlignment' Value='Center'/><Setter Property='FocusVisualStyle' Value='{StaticResource Odak}'/>
  <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='CheckBox'><Border x:Name='r' Width='44' Height='24' CornerRadius='12' Background='#3A4452'><Ellipse x:Name='k' Width='16' Height='16' Fill='#C9D1DC' HorizontalAlignment='Left' Margin='4,0,0,0'><Ellipse.RenderTransform><TranslateTransform x:Name='kx'/></Ellipse.RenderTransform></Ellipse></Border>
   <ControlTemplate.Triggers><Trigger Property='IsChecked' Value='True'><Setter TargetName='r' Property='Background' Value='#EEF1F6'/><Setter TargetName='k' Property='Fill' Value='#12151B'/>
    <Trigger.EnterActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName='kx' Storyboard.TargetProperty='X' To='20' Duration='0:0:0.14'/></Storyboard></BeginStoryboard></Trigger.EnterActions><Trigger.ExitActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName='kx' Storyboard.TargetProperty='X' To='0' Duration='0:0:0.14'/></Storyboard></BeginStoryboard></Trigger.ExitActions></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
 <Style x:Key='Hap' TargetType='Button'><Setter Property='Foreground' Value='#EEF1F6'/><Setter Property='Cursor' Value='Hand'/><Setter Property='FocusVisualStyle' Value='{StaticResource Odak}'/><Setter Property='Background' Value='#2A313C'/>
  <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border x:Name='b' Background='{TemplateBinding Background}' CornerRadius='8' Padding='12,6'><ContentPresenter HorizontalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Opacity' Value='0.85'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
 <Style x:Key='Bos' TargetType='RepeatButton'><Setter Property='Focusable' Value='False'/><Setter Property='IsTabStop' Value='False'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'><Border Height='4' CornerRadius='2' Background='{TemplateBinding Background}'/></Border></ControlTemplate></Setter.Value></Setter></Style>
 <Style x:Key='Kaydir' TargetType='Slider'><Setter Property='Maximum' Value='100'/><Setter Property='SmallChange' Value='5'/><Setter Property='LargeChange' Value='10'/><Setter Property='IsMoveToPointEnabled' Value='True'/><Setter Property='Height' Value='26'/><Setter Property='FocusVisualStyle' Value='{StaticResource Odak}'/>
  <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'><Track x:Name='PART_Track'><Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Style='{StaticResource Bos}' Background='{TemplateBinding Foreground}'/></Track.DecreaseRepeatButton><Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Style='{StaticResource Bos}' Background='#3A4452'/></Track.IncreaseRepeatButton>
   <Track.Thumb><Thumb Width='16' Height='16'><Thumb.Template><ControlTemplate><Ellipse Fill='#EEF1F6'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb></Track></ControlTemplate></Setter.Value></Setter></Style>
 <Style x:Key='Alt' TargetType='TextBlock'><Setter Property='Foreground' Value='#9AA5B5'/><Setter Property='FontSize' Value='12.5'/><Setter Property='TextWrapping' Value='Wrap'/><Setter Property='Margin' Value='0,2,0,0'/></Style>
</Window.Resources>
<Grid Margin='20,18,20,20'><StackPanel x:Name='ilk'>
 <Grid><TextBlock Text='Şu an dinlediğin' Foreground='#9AA5B5' VerticalAlignment='Center'/><StackPanel Orientation='Horizontal' HorizontalAlignment='Right'><TextBlock x:Name='pil' Foreground='#9AA5B5' VerticalAlignment='Center' Margin='0,0,12,0'/><Button x:Name='ayarAc' Content='Ayarlar' Style='{StaticResource Hap}'/></StackPanel></Grid>
 <TextBlock x:Name='ana' FontFamily='Segoe UI Variable Display, Segoe UI' FontWeight='SemiBold' FontSize='32' Margin='0,0,0,2'/>
 <TextBlock x:Name='neden' TextWrapping='Wrap' MinHeight='20' Foreground='#C9D1DC'/>
 <Grid Margin='0,16,0,0'><Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition Width='12'/><ColumnDefinition/></Grid.ColumnDefinitions>
  <Button x:Name='kPc' Style='{StaticResource Kart}' AutomationProperties.Name='Bilgisayarı dinle'><StackPanel>
   <Path x:Name='iPc' Data='M3,4 H27 V20 H3 Z M10,26 H20 M15,20 V26' StrokeThickness='2.2' StrokeLineJoin='Round' StrokeStartLineCap='Round' StrokeEndLineCap='Round' HorizontalAlignment='Left' Width='30' Height='30'/>
   <TextBlock Text='Bilgisayar' Foreground='#EEF1F6' FontWeight='SemiBold' FontSize='16' Margin='0,10,0,0'/><TextBlock x:Name='dPc' Style='{StaticResource Alt}'/></StackPanel></Button>
  <Button x:Name='kTel' Grid.Column='2' Style='{StaticResource Kart}' AutomationProperties.Name='Telefonu dinle'><StackPanel>
   <Path x:Name='iTel' Data='M8,2 H20 A2,2 0 0 1 22,4 V26 A2,2 0 0 1 20,28 H8 A2,2 0 0 1 6,26 V4 A2,2 0 0 1 8,2 Z M12,24 H16' StrokeThickness='2.2' StrokeLineJoin='Round' StrokeStartLineCap='Round' StrokeEndLineCap='Round' HorizontalAlignment='Left' Width='30' Height='30'/>
   <TextBlock Text='Telefon' Foreground='#EEF1F6' FontWeight='SemiBold' FontSize='16' Margin='0,10,0,0'/><TextBlock x:Name='dTel' Style='{StaticResource Alt}'/></StackPanel></Button>
 </Grid>
 <Button x:Name='ara' Style='{StaticResource Kart}' Margin='0,12,0,0' AutomationProperties.Name='Arama kilidi'><Grid Margin='0,-4'><Grid.ColumnDefinitions><ColumnDefinition Width='Auto'/><ColumnDefinition/></Grid.ColumnDefinitions>
  <Path x:Name='iAra' Data='M5,2 L9,2 L11,8 L8,10 C9.5,13 11,14.5 14,16 L16,13 L22,15 L22,19 C22,21 20.5,22 19,22 C10,21.5 2.5,14 2,5 C2,3.5 3,2 5,2 Z' StrokeThickness='2' StrokeLineJoin='Round' Width='24' Height='24' VerticalAlignment='Center'/>
  <StackPanel Grid.Column='1' Margin='14,0,0,0'><TextBlock x:Name='araAd' Foreground='#EEF1F6' FontWeight='SemiBold'/><TextBlock x:Name='dAra' Style='{StaticResource Alt}'/></StackPanel></Grid></Button>
 <Border Background='#1B2029' CornerRadius='14' Padding='16,4' Margin='0,12,0,0'><StackPanel>
  <Grid Margin='0,7'><Grid.ColumnDefinitions><ColumnDefinition Width='100'/><ColumnDefinition/><ColumnDefinition Width='48'/></Grid.ColumnDefinitions><TextBlock Text='Bilgisayar' VerticalAlignment='Center'/><Slider x:Name='sPc' Grid.Column='1' Style='{StaticResource Kaydir}' Foreground='#5AB0FF' AutomationProperties.Name='Bilgisayar ses düzeyi'/><TextBlock x:Name='sPcY' Grid.Column='2' TextAlignment='Right' VerticalAlignment='Center' Foreground='#9AA5B5'/></Grid>
  <Grid Margin='0,7'><Grid.ColumnDefinitions><ColumnDefinition Width='100'/><ColumnDefinition/><ColumnDefinition Width='48'/></Grid.ColumnDefinitions><TextBlock Text='Telefon' VerticalAlignment='Center'/><Slider x:Name='sTel' Grid.Column='1' Style='{StaticResource Kaydir}' Foreground='#FFB454' AutomationProperties.Name='Telefon ses düzeyi'/><TextBlock x:Name='sTelY' Grid.Column='2' TextAlignment='Right' VerticalAlignment='Center' Foreground='#9AA5B5'/></Grid>
  <TextBlock x:Name='dSes' Style='{StaticResource Alt}' Margin='0,0,0,9'/>
 </StackPanel></Border>
 <Border Background='#1B2029' CornerRadius='14' Padding='16,4' Margin='0,12,0,0'><StackPanel>
  <Grid Margin='0,10'><StackPanel HorizontalAlignment='Left' VerticalAlignment='Center'><TextBlock Text='Telefonda kal'/><TextBlock x:Name='dSure' Style='{StaticResource Alt}'/></StackPanel><StackPanel Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Center'><Button x:Name='s15' Content='15 dk' Style='{StaticResource Hap}'/><Button x:Name='s30' Content='30 dk' Style='{StaticResource Hap}' Margin='6,0'/><Button x:Name='s60' Content='1 saat' Style='{StaticResource Hap}'/><Button x:Name='sIptal' Content='İptal' Style='{StaticResource Hap}' Visibility='Collapsed'/></StackPanel></Grid>
 </StackPanel></Border>
</StackPanel>
<StackPanel x:Name='ayarlar' Visibility='Collapsed'>
 <Grid><TextBlock Text='Ayarlar' FontFamily='Segoe UI Variable Display, Segoe UI' FontWeight='SemiBold' FontSize='26'/><Button x:Name='ayarKapat' Content='Geri' Style='{StaticResource Hap}' HorizontalAlignment='Right' VerticalAlignment='Center'/></Grid>
 <Border Background='#1B2029' CornerRadius='14' Padding='16,4' Margin='0,12,0,0'><StackPanel>
  <Grid Margin='0,11'><Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions><StackPanel Margin='0,0,14,0'><TextBlock Text='Kendiliğinden geç'/><TextBlock x:Name='dOto' Style='{StaticResource Alt}'/></StackPanel><CheckBox x:Name='oto' Grid.Column='1' Style='{StaticResource Anahtar}' AutomationProperties.Name='Kendiliğinden geç'/></Grid>
  <Rectangle Height='1' Fill='#2A313C'/>
  <Grid Margin='0,11'><Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions><StackPanel Margin='0,0,14,0'><TextBlock Text='İki sesi birlikte ver'/><TextBlock x:Name='dBt' Style='{StaticResource Alt}'/></StackPanel><CheckBox x:Name='bt' Grid.Column='1' Style='{StaticResource Anahtar}' AutomationProperties.Name='İki sesi birlikte ver'/></Grid>
  <Rectangle Height='1' Fill='#2A313C'/>
  <Grid Margin='0,11'><Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions><StackPanel Margin='0,0,14,0'><TextBlock Text='Konuşurken diğer sesleri kıs'/><TextBlock Style='{StaticResource Alt}' Text='PC mikrofonuna konuşunca müzik kısılır, susunca açılır.'/></StackPanel><CheckBox x:Name='kisma' Grid.Column='1' Style='{StaticResource Anahtar}' AutomationProperties.Name='Konuşurken diğer sesleri kıs'/></Grid>
  <Rectangle Height='1' Fill='#2A313C'/>
  <Grid Margin='0,11'><Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions><StackPanel Margin='0,0,14,0'><TextBlock Text='Windows ile aç'/><TextBlock Style='{StaticResource Alt}' Text='Bilgisayar açılınca saatin yanında başlar.'/></StackPanel><CheckBox x:Name='basla' Grid.Column='1' Style='{StaticResource Anahtar}' AutomationProperties.Name='Windows ile aç'/></Grid>
  <Rectangle Height='1' Fill='#2A313C'/>
  <Grid Margin='0,11'><Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions><StackPanel Margin='0,0,14,0'><TextBlock Text='PC sessizken bekleme'/><TextBlock Text='Müziği duraklatırsan beklemez.' Style='{StaticResource Alt}'/></StackPanel>
   <StackPanel Grid.Column='1' Orientation='Horizontal' VerticalAlignment='Center'><Button x:Name='eksi' Content='−' Style='{StaticResource Kucuk}' AutomationProperties.Name='Azalt'/><TextBlock x:Name='sure' Width='58' TextAlignment='Center' VerticalAlignment='Center'/><Button x:Name='arti' Content='+' Style='{StaticResource Kucuk}' AutomationProperties.Name='Artır'/></StackPanel></Grid>
  <Rectangle Height='1' Fill='#2A313C'/>
  <Grid Margin='0,11'><Grid.ColumnDefinitions><ColumnDefinition Width='Auto'/><ColumnDefinition/></Grid.ColumnDefinitions><TextBlock Text='PC mikrofonu'/><TextBlock x:Name='mik' Grid.Column='1' TextAlignment='Right' TextWrapping='Wrap' Margin='14,0,0,0'/></Grid>
 </StackPanel></Border>
 <TextBlock x:Name='kis' Style='{StaticResource Alt}' Margin='2,12,2,0'/>
 <TextBlock Text='Resmî olmayan bir araçtır, SteelSeries ile bağlantısı yoktur.' Style='{StaticResource Alt}' Margin='2,8,2,0'/>
</StackPanel></Grid></Window>";

  [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int n);
  readonly SolidColorBrush bPc = new SolidColorBrush(Sonuk), bTel = new SolidColorBrush(Sonuk), fPc = new SolidColorBrush(Soluk), fTel = new SolidColorBrush(Soluk), fAna = new SolidColorBrush(Yazi), bAra = new SolidColorBrush(Sonuk), fAra = new SolidColorBrush(Soluk); bool eskiAra;
  public Pencere() {
    W = (Window)XamlReader.Parse(Xaml); F<Button>("kPc").BorderBrush = bPc; F<Button>("kTel").BorderBrush = bTel; F<Path>("iPc").Stroke = fPc; F<Path>("iTel").Stroke = fTel; F<TextBlock>("ana").Foreground = fAna;
    F<Button>("ara").BorderBrush = bAra; F<Path>("iAra").Stroke = fAra; F<Button>("ara").Click += delegate { Ara(); };
    F<Button>("kPc").Click += delegate { Sec(0); }; F<Button>("kTel").Click += delegate { Sec(1); };
    RoutedEventHandler oto = delegate { if (!doluyor) Sec(F<CheckBox>("oto").IsChecked == true ? -1 : -2); }; F<CheckBox>("oto").Checked += oto; F<CheckBox>("oto").Unchecked += oto;
    Anahtar("bt", delegate(bool v) { A.Bt = v; }); Anahtar("kisma", delegate(bool v) { A.Kis = v; }); Anahtar("basla", delegate(bool v) { A.Baslat = v; });
    F<Button>("eksi").Click += delegate { A.Sn = Math.Max(3, A.Sn - (A.Sn > 15 ? 5 : 1)); Kaydet(); }; F<Button>("arti").Click += delegate { A.Sn = Math.Min(120, A.Sn + (A.Sn >= 15 ? 5 : 1)); Kaydet(); };
    F<Slider>("sPc").ValueChanged += delegate { if (!doluyor) { A.PcSes = (int)Math.Round(F<Slider>("sPc").Value); Kirli = true; Y("sPcY", "%" + A.PcSes); } }; F<Slider>("sTel").ValueChanged += delegate { if (!doluyor) { A.TelSes = (int)Math.Round(F<Slider>("sTel").Value); Kirli = true; Y("sTelY", "%" + A.TelSes); } };
    F<Button>("s15").Click += delegate { Sureli(15); }; F<Button>("s30").Click += delegate { Sureli(30); }; F<Button>("s60").Click += delegate { Sureli(60); }; F<Button>("sIptal").Click += delegate { Sureli(0); };
    F<Button>("ayarAc").Click += delegate { Sayfa(true); }; F<Button>("ayarKapat").Click += delegate { Sayfa(false); };
    W.SourceInitialized += delegate { int v = 1; try { DwmSetWindowAttribute(new WindowInteropHelper(W).Handle, 20, ref v, 4); } catch { } };
  }
  bool doluyor; public bool Kirli;
  void Anahtar(string n, Action<bool> v) { CheckBox c = F<CheckBox>(n); RoutedEventHandler e = delegate { if (doluyor) return; v(c.IsChecked == true); Kaydet(); }; c.Checked += e; c.Unchecked += e; }
  public void Sayfa(bool ayar) { F<StackPanel>("ilk").Visibility = ayar ? Visibility.Collapsed : Visibility.Visible; F<StackPanel>("ayarlar").Visibility = ayar ? Visibility.Visible : Visibility.Collapsed; }
  static void Renk(SolidColorBrush b, Color c, bool canli) { if (canli && SystemParameters.ClientAreaAnimation) b.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(c, TimeSpan.FromMilliseconds(220))); else { b.BeginAnimation(SolidColorBrush.ColorProperty, null); b.Color = c; } }
  void Y(string n, string s) { TextBlock t = F<TextBlock>(n); if (t.Text != s) t.Text = s; }
  static string Ad(string p) { return p.Length == 0 ? "Bir uygulama" : char.ToUpper(p[0]) + p.Substring(1); }
  public static string Kisa(Durum d) { return d.Test ? "Mikrofon testi sürüyor" : d.Kapali ? "Kulaklık kapalı" : d.Src < 0 ? "Kulaklığa ulaşılamıyor" : d.Src == 1 ? "Telefonu dinliyorsun" : d.Bagli ? "Bilgisayar ve telefon birlikte" : "Bilgisayarı dinliyorsun"; }
  string onceki;
  public void Goster(Durum d, bool canli) {
    string imza = string.Join("|", new object[] { d.Kapali, d.Src, d.Zorla, d.Sn, d.Neden, d.Kim, d.Bt, d.Bagli, d.BtIstek, d.Test, d.Kisayol, d.Arama, F<CheckBox>("oto").IsChecked, F<CheckBox>("bt").IsChecked, F<CheckBox>("kisma").IsChecked, F<CheckBox>("basla").IsChecked, d.Kis, d.Baslat, d.Kisik, d.PcSes, d.TelSes, d.Pil, d.PilZaman, d.Kalan }); if (imza == onceki) return; onceki = imza;
    int hal = d.Test || d.Kapali || d.Src < 0 ? -1 : d.Src == 1 ? 1 : d.Bagli ? 2 : 0; bool pc = hal == 0 || hal == 2, tel = hal == 1 || hal == 2;
    if (hal != eskiHal) { eskiHal = hal; Renk(bPc, pc ? Pc : Sonuk, canli); Renk(bTel, tel ? Tel : Sonuk, canli); Renk(fPc, pc ? Pc : Soluk, canli); Renk(fTel, tel ? Tel : Soluk, canli); Renk(fAna, hal == 0 ? Pc : hal == 1 ? Tel : Yazi, canli); }
    if (d.Arama != eskiAra) { eskiAra = d.Arama; Renk(bAra, d.Arama ? Tel : Sonuk, canli); Renk(fAra, d.Arama ? Tel : Soluk, canli); }
    Y("araAd", d.Arama ? "Arama bitti" : "Aramadayım"); Y("dAra", d.Arama ? "Kilitli: hiçbir şey seni telefondan ayırmaz. Bitince tıkla." : "Tıkla ya da Ctrl + Alt + F10. Kapatana kadar telefonda kalır.");
    Y("ana", d.Test ? "Test sürüyor" : d.Kapali ? "Kulaklık kapalı" : hal == -1 ? "Bağlantı yok" : hal == 2 ? "İkisi birlikte" : hal == 1 ? "Telefon" : "Bilgisayar");
    string k = Ad(d.Kim), n = d.Neden;
    Y("neden", d.Test ? "Mikrofon testi bitince geri döner." : d.Kapali ? "Kapandı ya da menzilden çıktı. Açılınca kendiliğinden devam eder." : hal == -1 ? "Dongle takılı mı, kulaklık açık mı?" : n == "arama" ? "Arama kilidi açık." : n == "sure" ? "Seçtiğin süre boyunca telefondasın." : n == "sen" ? "Sen seçtin. Kendiliğinden geçiş kapalı." : hal == 2 ? "Telefonun sesi bilgisayar üzerinden geliyor." : n == "mik" ? k + " mikrofonunu kullanıyor." : n == "uzak" ? "Telefon uzaklaştı. Dönünce bilgisayar sesi gelir." : hal == 1 ? "Bilgisayar sessiz." : "Bilgisayarda ses var ya da yeni sustu.");
    string yok = d.Kapali ? "Kulaklık kapalı" : "Bilinmiyor"; Y("dPc", pc ? "Kulaklıkta" : hal == -1 ? yok : "Dinlemek için tıkla"); Y("dTel", hal == 2 ? "Kulaklıkta, PC üzerinden" : tel ? "Kulaklığa bağlıysa duyarsın" : hal == -1 ? yok : "Dinlemek için tıkla");
    doluyor = true; F<CheckBox>("oto").IsChecked = d.Zorla < 0; F<CheckBox>("bt").IsChecked = d.BtIstek; F<CheckBox>("kisma").IsChecked = d.Kis; F<CheckBox>("basla").IsChecked = d.Baslat;
    F<Slider>("sPc").Value = d.PcSes; F<Slider>("sTel").Value = d.TelSes; doluyor = false; Y("sPcY", "%" + d.PcSes); Y("sTelY", "%" + d.TelSes); F<Slider>("sTel").IsEnabled = d.Bagli; F<Slider>("sTel").Opacity = d.Bagli ? 1 : 0.4;
    Y("dSes", d.Kisik ? "Konuşuyorsun, diğer sesler kısıldı." : d.Bagli ? "İki sesi istediğin gibi dengele." : "Telefonun düzeyi, telefon PC'ye bağlıyken ayarlanır.");
    Y("pil", d.Pil < 0 ? "Pil bekleniyor" : "Pil %" + d.Pil); F<TextBlock>("pil").ToolTip = d.Pil < 0 ? "Kulaklık pili değişince kendisi bildirir." : "Kulaklığın son bildirdiği: " + d.PilZaman;
    Y("dSure", d.Kalan > 0 ? d.Kalan + " dk kaldı" : "PC sesi araya girmez."); foreach (string b in new string[] { "s15", "s30", "s60" }) F<Button>(b).Visibility = d.Kalan > 0 ? Visibility.Collapsed : Visibility.Visible; F<Button>("sIptal").Visibility = d.Kalan > 0 ? Visibility.Visible : Visibility.Collapsed;
    Y("dOto", d.Zorla < 0 ? "PC'de ses başlayınca PC'ye, durunca telefona." : "Kapalı. Seçtiğin sesi dinlersin."); Y("dBt", d.Bt); Y("sure", d.Sn + " sn");
    Y("mik", hal == -1 ? yok : hal == 1 ? (n == "arama" ? "Aramada kapalı" : n == "sure" ? "Süre bitene kadar kapalı" : n == "sen" ? "Kapalı. Açmak için Bilgisayar'a tıkla" : "Gerekince kendiliğinden açılır") : n == "mik" ? k + " kullanıyor" : "Hazır");
    Y("kis", d.Kisayol ? "Ctrl + Alt + F9 öbür sese geçirir, tekrar basınca geri alır." : "Ctrl + Alt + F9 kısayolunu başka bir program kullanıyor.");
  }
  // Tepsi ve pencere simgesi: iki kulagi iki ayri kaynak rengi olan kulaklik
  public static D.Icon Simge(int b, bool pc, bool tel) { D.Color g = D.Color.FromArgb(120, 130, 145), p = pc ? D.Color.FromArgb(90, 176, 255) : g, t = tel ? D.Color.FromArgb(255, 180, 84) : g;
    using (D.Bitmap m = new D.Bitmap(b, b)) { using (D.Graphics x = D.Graphics.FromImage(m)) { x.SmoothingMode = D.Drawing2D.SmoothingMode.AntiAlias; x.ScaleTransform(b / 32f, b / 32f);
        using (D.Pen a = new D.Pen(p, 3.4f)) x.DrawArc(a, 5, 4, 22, 24, 180, 91); using (D.Pen a = new D.Pen(t, 3.4f)) x.DrawArc(a, 5, 4, 22, 24, 270, 90);
        using (D.Brush q = new D.SolidBrush(p)) x.FillEllipse(q, 2, 14, 9, 15); using (D.Brush q = new D.SolidBrush(t)) x.FillEllipse(q, 21, 14, 9, 15); } return D.Icon.FromHandle(m.GetHicon()); } }
  public static BitmapSource Resim(D.Icon i) { return Imaging.CreateBitmapSourceFromHIcon(i.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions()); }
}

static class Program {
  [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, int m, int k);
  [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
  static Durum Oku(Worker w, bool kis) { Durum d = new Durum(); d.Src = w.Src; d.Kapali = w.Kapali; d.Zorla = w.Zorla; d.Sn = w.A.Sn; d.Kis = w.A.Kis; d.Kisik = w.S.Kisik; d.Baslat = w.A.Baslat; d.PcSes = w.A.PcSes; d.TelSes = w.A.TelSes; d.Pil = w.A.Pil; d.PilZaman = w.A.PilZaman; d.Kalan = w.Kalan; d.Neden = w.Neden; d.Kim = w.Who; d.Bagli = w.Tel.Bagli; d.BtIstek = w.Tel.Istek; d.Test = w.Test; d.Kisayol = kis; d.Arama = w.Arama;
    d.Bt = d.BtIstek ? w.Tel.Durum : "Kapalı. Telefon PC'ye bağlanmaz."; return d; }
  [STAThread] static void Main(string[] a) {
    if (a.Length == 2 && a[0] == "/onizleme") { Onizleme(a[1]); return; }
    bool ilk; EventWaitHandle ac = new EventWaitHandle(false, EventResetMode.AutoReset, "IkiSes_goster");
    using (Mutex m = new Mutex(true, "IkiSes_tek", out ilk)) { if (!ilk) { ac.Set(); return; }
      Application app = new Application(); app.ShutdownMode = ShutdownMode.OnExplicitShutdown; Pencere p = new Pencere(); Worker w = new Worker(); bool cik = false, kis = false, durdu = false;
      p.Ara = delegate { w.Arama = !w.Arama; p.Goster(Oku(w, kis), true); }; p.Sec = delegate(int z) { if (w.Arama) w.Arama = false; w.Zorla = z == -2 ? Math.Max(0, w.Src) : z; p.Goster(Oku(w, kis), true); }; p.A = w.A; Action baslangic = delegate { try { Ayar.Baslangic(w.A.Baslat); } catch (Exception x) { w.Log("windows ile acilma ayarlanamadi: " + x.Message); } }; baslangic(); p.Sureli = delegate(int dk) { w.Sureli(dk); p.Goster(Oku(w, kis), true); }; bool bas = w.A.Baslat;
      p.Kaydet = delegate { w.Uygula(); if (bas != w.A.Baslat) { bas = w.A.Baslat; baslangic(); } p.Goster(Oku(w, kis), true); };
      D.Icon iPc = Pencere.Simge(32, true, false), iTel = Pencere.Simge(32, false, true), iIki = Pencere.Simge(32, true, true), iYok = Pencere.Simge(32, false, false); p.W.Icon = Pencere.Resim(Pencere.Simge(64, true, true));
      Action goster = delegate { p.W.Show(); if (p.W.WindowState == WindowState.Minimized) p.W.WindowState = WindowState.Normal; p.W.Activate(); };
      WF.NotifyIcon tray = new WF.NotifyIcon(); WF.ContextMenu cm = new WF.ContextMenu(); cm.MenuItems.Add("Pencereyi aç", delegate { goster(); }); cm.MenuItems.Add("Kendiliğinden geç", delegate { p.Sec(-1); }); cm.MenuItems.Add("Bilgisayarı dinle", delegate { p.Sec(0); }); cm.MenuItems.Add("Telefonu dinle", delegate { p.Sec(1); });
      Action kapat = delegate { if (durdu) return; durdu = true; tray.Visible = false; w.Stop(); };
      cm.MenuItems.Add("Arama kilidini aç / kapat", delegate { p.Ara(); }); cm.MenuItems.Add("Çıkış", delegate { cik = true; kapat(); app.Shutdown(); }); tray.ContextMenu = cm; tray.DoubleClick += delegate { goster(); }; tray.Icon = iPc; tray.Visible = true;
      p.W.Closing += delegate(object s, System.ComponentModel.CancelEventArgs e) { if (!cik) { e.Cancel = true; p.W.Hide(); } };
      app.SessionEnding += delegate { cik = true; kapat(); }; app.Exit += delegate { kapat(); };
      IntPtr h = new WindowInteropHelper(p.W).EnsureHandle(); kis = RegisterHotKey(h, 1, 0x4003, 0x78); bool kis2 = RegisterHotKey(h, 2, 0x4003, 0x79);
      HwndSource.FromHwnd(h).AddHook(delegate(IntPtr hw, int msg, IntPtr wp, IntPtr lp, ref bool ok) { if (msg == 0x312) { if (wp.ToInt32() == 2) w.Arama = !w.Arama; else { if (w.Arama) w.Arama = false; else w.Kisayol(); } p.Goster(Oku(w, kis), true); ok = true; } return IntPtr.Zero; });
      ThreadPool.RegisterWaitForSingleObject(ac, delegate { app.Dispatcher.BeginInvoke(goster); }, null, -1, false);
      Action guncel = delegate { if (p.Kirli) { p.Kirli = false; w.Uygula(); } Durum d = Oku(w, kis); if (p.W.IsVisible) p.Goster(d, true); D.Icon i = d.Kapali || d.Src < 0 ? iYok : d.Src == 1 ? iTel : d.Bagli ? iIki : iPc; if (tray.Icon != i) tray.Icon = i; string t = "İkiSes: " + Pencere.Kisa(d) + (d.Pil >= 0 ? ", pil %" + d.Pil : ""); if (tray.Text != t) tray.Text = t; };
      DispatcherTimer dt = new DispatcherTimer(); dt.Interval = TimeSpan.FromMilliseconds(250); dt.Tick += delegate { guncel(); }; dt.Start();
      p.W.IsVisibleChanged += delegate { guncel(); }; w.Start(); p.Goster(Oku(w, kis), false); if (Array.IndexOf(a, "/sessiz") < 0) goster(); app.Run(); if (kis) UnregisterHotKey(h, 1); if (kis2) UnregisterHotKey(h, 2); GC.KeepAlive(ac); }
  }
  // Pencereyi ornek durumlarla resme doker; kulakliga dokunmaz.
  static void Onizleme(string klasor) { Durum[] l = { new Durum { Src = 0, Neden = "bag", Bagli = true, Bt = "Bağlı: Telefon", Pil = 67, TelSes = 60 }, new Durum { Src = 1, Neden = "sessiz", Bt = "PC'nin Bluetooth'u kapalı", Pil = 67 }, new Durum { Src = 1, Neden = "sure", Kalan = 28, Bt = "Telefon bekleniyor" }, new Durum { Src = 1, Neden = "arama", Arama = true, Bt = "Bağlı: Telefon", Bagli = true, Pil = 9, Kisik = true }, new Durum { Src = 0, Neden = "bag", Bagli = true, Bt = "Bağlı: Telefon", Pil = 67 }, new Durum { Kapali = true, Bt = "Kulaklık kapalı. Açılınca telefon yeniden bağlanır.", Pil = 60 } };
    Application app = new Application(); for (int i = 0; i < l.Length; i++) { Pencere p = new Pencere(); p.Goster(l[i], false); p.Sayfa(i == 4); p.W.ShowInTaskbar = false; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = -5000; p.W.Top = 0; p.W.Show(); p.W.UpdateLayout(); p.W.Dispatcher.Invoke(new Action(delegate { }), DispatcherPriority.ApplicationIdle); Thread.Sleep(250); p.W.Dispatcher.Invoke(new Action(delegate { }), DispatcherPriority.ApplicationIdle);
      FrameworkElement e = (FrameworkElement)p.W.Content; double o = 1.5, gw = p.W.ActualWidth, gh = e.ActualHeight + e.Margin.Top + e.Margin.Bottom; DrawingVisual v = new DrawingVisual(); using (DrawingContext c = v.RenderOpen()) { c.DrawRectangle(p.W.Background, null, new Rect(0, 0, gw, gh)); c.DrawRectangle(new VisualBrush(e) { Stretch = Stretch.None }, null, new Rect(e.Margin.Left, e.Margin.Top, e.ActualWidth, e.ActualHeight)); }
      RenderTargetBitmap b = new RenderTargetBitmap((int)(gw * o), (int)(gh * o), 96 * o, 96 * o, PixelFormats.Pbgra32); b.Render(v); PngBitmapEncoder en = new PngBitmapEncoder(); en.Frames.Add(BitmapFrame.Create(b)); using (System.IO.FileStream f = System.IO.File.Create(System.IO.Path.Combine(klasor, "pencere" + (i + 1) + ".png"))) en.Save(f); Console.WriteLine(p.W.ActualHeight); p.W.Hide(); } }
}
