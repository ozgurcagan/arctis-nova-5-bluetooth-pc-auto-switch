@echo off
cd /d "%~dp0"
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /out:KararTest.exe KararTest.cs ..\kaynak\Karar.cs && .\KararTest.exe
