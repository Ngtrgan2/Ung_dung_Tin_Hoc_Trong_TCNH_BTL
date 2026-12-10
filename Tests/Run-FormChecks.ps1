param([switch]$Database)
$ErrorActionPreference = 'Stop'
$repoPath = Split-Path -Parent $PSScriptRoot
Push-Location $repoPath
try {
    $sdkRoot = Join-Path $env:ProgramFiles 'dotnet/sdk'
    $compiler = Get-ChildItem $sdkRoot -Filter csc.dll -Recurse | Where-Object { $_.FullName -match 'Roslyn\\bincore' } | Sort-Object FullName -Descending | Select-Object -First 1
    if (!$compiler) { throw 'Không tìm thấy trình biên dịch C# trong .NET SDK.' }
    $framework = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319'
    $sources = Get-ChildItem QuanLyTienNuoc -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\obj\\|\\bin\\' } | ForEach-Object { $_.FullName }
    $refs = @('mscorlib','System','System.Core','System.Data','System.Data.DataSetExtensions','System.Drawing','System.Windows.Forms','System.Configuration','System.Xml') | ForEach-Object { '/r:' + (Join-Path $framework ($_ + '.dll')) }
    $refs += Get-ChildItem QuanLyTienNuoc/bin/Debug/Crystal*.dll | ForEach-Object { '/r:' + $_.FullName }
    & dotnet $compiler.FullName /nologo /target:exe /main:FormChecks /out:Tests/FormChecks.exe $refs $sources Tests/FormChecks.cs
    if ($LASTEXITCODE -ne 0) { throw 'Biên dịch kiểm thử thất bại.' }
    (Get-Content QuanLyTienNuoc/App.config -Raw).Replace('Data Source=.\SQLEXPRESS','Data Source=lpc:.\SQLEXPRESS') | Set-Content Tests/FormChecks.exe.config
    if ($Database) { & ./Tests/FormChecks.exe --database } else { & ./Tests/FormChecks.exe }
    if ($LASTEXITCODE -ne 0) { throw 'Kiểm thử thất bại.' }
} finally { Pop-Location }
