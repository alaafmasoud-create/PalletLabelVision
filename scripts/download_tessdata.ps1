$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$tessdataDir = Join-Path $repoRoot "tessdata"

if (-not (Test-Path $tessdataDir)) {
    New-Item -ItemType Directory -Path $tessdataDir | Out-Null
}

$target = Join-Path $tessdataDir "eng.traineddata"
$url = "https://github.com/tesseract-ocr/tessdata_best/raw/main/eng.traineddata"

Write-Host "Downloading eng.traineddata to $target ..."
Invoke-WebRequest -Uri $url -OutFile $target
Write-Host "Done."
