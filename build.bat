@echo off
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
"%CSC%" /target:winexe /out:WindowFrames.exe ^
  /reference:System.dll ^
  /reference:System.Windows.Forms.dll ^
  /reference:System.Drawing.dll ^
  /reference:System.Web.Extensions.dll ^
  /reference:Microsoft.VisualBasic.dll ^
  Program.cs Win32.cs PinnedWindow.cs LayoutProfile.cs MainForm.cs AssemblyInfo.cs
if %ERRORLEVEL% neq 0 ( echo BUILD FAILED & pause & exit /b 1 )
echo BUILD OK
pause