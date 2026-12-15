$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$log = & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /platform:x64 /target:winexe /optimize+ /out:ThanksCardMaker.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll Card.cs Maker.cs Test.cs
if ($LASTEXITCODE) { Write-Host "::error::Compiler $log"; throw "Compile failed" }
$test = Start-Process .\ThanksCardMaker.exe -ArgumentList "--test `"$env:TEMP`"" -Wait -PassThru -RedirectStandardError test.err -RedirectStandardOutput test.log
Get-Content test.log
if ($test.ExitCode) {
  $detail = (Get-Content test.err | Select-Object -First 6) -join ' '
  Write-Host "::error::Test $detail"
  throw 'Card smoke test failed'
}
$result = & "${env:ProgramFiles(x86)}\NSIS\makensis.exe" /INPUTCHARSET UTF8 setup.nsi
if ($LASTEXITCODE) { Write-Host "::error::NSIS $($result | Select-Object -Last 6)"; throw "Installer build failed" }
