@echo off
rem Kullanim: derle.cmd [cikti.exe]
cd /d "%~dp0"
set F=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
set M=%WINDIR%\System32\WinMetadata
set O=%~1
if "%O%"=="" set O=IkiSes.exe
"%F%\csc.exe" /nologo /codepage:65001 /optimize /platform:x64 /target:winexe /out:%O% /win32icon:kaynak\ikises.ico /r:%F%\System.Runtime.dll /r:%F%\System.Runtime.WindowsRuntime.dll /r:%F%\System.Runtime.InteropServices.WindowsRuntime.dll /r:%F%\System.Xaml.dll /r:%F%\WPF\WindowsBase.dll /r:%F%\WPF\PresentationCore.dll /r:%F%\WPF\PresentationFramework.dll /r:%M%\Windows.Foundation.winmd /r:%M%\Windows.Media.winmd /r:%M%\Windows.Devices.winmd kaynak\Pencere.cs kaynak\Worker.cs kaynak\Ayar.cs kaynak\Ses.cs kaynak\Karar.cs kaynak\Medya.cs kaynak\Telefon.cs kaynak\Hid.cs kaynak\Mik.cs
