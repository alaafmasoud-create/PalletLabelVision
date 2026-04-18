$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectDir = Join-Path $repoRoot "src\PalletLabelVision"

Push-Location $projectDir
dotnet restore
dotnet run -- --input ..\..\samples\input --output ..\..\outputs --tessdata ..\..\tessdata --lang eng --debug true
Pop-Location
