param([switch]$Database)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $compiler = Get-ChildItem (Join-Path $env:ProgramFiles 'dotnet/sdk') -Filter csc.dll -Recurse | Where-Object { $_.FullName -match 'Roslyn\\bincore' } | Select-Object -First 1
    $framework = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319'
    $refs = @('mscorlib','System','System.Core','System.Data','System.Data.DataSetExtensions','System.Drawing','System.Windows.Forms','System.Configuration','System.Xml') | ForEach-Object { '/r:' + (Join-Path $framework ($_ + '.dll')) }
    $refs += Get-ChildItem QuanLyTienNuoc/bin/Debug/Crystal*.dll | ForEach-Object { '/r:' + $_.FullName }
    $sources = Get-ChildItem QuanLyTienNuoc -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\obj\\|\\bin\\' } | ForEach-Object { $_.FullName }
    & dotnet $compiler.FullName /nologo /target:exe /main:CustomerFlowChecks /out:Tests/CustomerFlowChecks.exe $refs $sources Tests/CustomerFlowChecks.cs
    if ($LASTEXITCODE -ne 0) { throw 'Compile failed. Build the solution first to resolve Crystal references.' }
    (Get-Content QuanLyTienNuoc/App.config -Raw).Replace('Data Source=.\SQLEXPRESS','Data Source=lpc:.\SQLEXPRESS') | Set-Content Tests/CustomerFlowChecks.exe.config
    if ($Database) { & ./Tests/CustomerFlowChecks.exe --database } else { & ./Tests/CustomerFlowChecks.exe }
    if ($LASTEXITCODE -ne 0) { throw 'Checks failed.' }
} finally { Pop-Location }
