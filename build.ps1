$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /platform:x64 /target:winexe /optimize+ /out:ThanksCardMaker.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll Card.cs Maker.cs Test.cs
if ($LASTEXITCODE) { throw 'Compile failed' }
$test = Start-Process .\ThanksCardMaker.exe -ArgumentList "--test `"$env:TEMP`"" -Wait -PassThru
if ($test.ExitCode) { throw 'Card smoke test failed' }
& "${env:ProgramFiles(x86)}\NSIS\makensis.exe" /INPUTCHARSET UTF8 setup.nsi
if ($LASTEXITCODE) { throw 'Installer build failed' }
