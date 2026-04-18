# PalletLabel Vision (C#)

A complete **C# / .NET 8** computer vision project for detecting pallet or box labels in images, rectifying the label region, running OCR, and exporting results to CSV with annotated output images.

## What it does

- Detects a likely pallet label region from a full image.
- Applies a perspective transform to obtain a front-facing crop.
- Preprocesses the crop for OCR.
- Reads the label text using Tesseract OCR.
- Saves:
  - annotated original image,
  - rectified label crop,
  - optional debug images,
  - a `results.csv` file with OCR output and confidence.

## Project structure

```text
PalletLabelVision/
├── README.md
├── LICENSE
├── .gitignore
├── scripts/
│   ├── download_tessdata.ps1
│   └── run-example.ps1
├── samples/
│   └── input/
├── tessdata/
├── outputs/
│   ├── annotated/
│   ├── crops/
│   └── debug/
└── src/
    └── PalletLabelVision/
        ├── PalletLabelVision.csproj
        ├── Program.cs
        ├── config/
        │   └── appsettings.json
        ├── Models/
        ├── Services/
        └── Utils/
```

## Requirements

- **.NET 8 SDK**
- **Windows**
- Visual Studio 2022 **17.8+** or `dotnet` CLI with .NET 8
- Internet access once to restore NuGet packages
- `eng.traineddata` inside `tessdata/`

This repository uses:

- `OpenCvSharp4.Windows` for OpenCV bindings
- `Tesseract` (.NET wrapper)
- `eng.traineddata` downloaded via the included PowerShell script

## Quick start

### 1) Download tessdata

Run this in PowerShell from the repository root:

```powershell
.\scripts\download_tessdata.ps1
```

### 2) Add input images

Place your `.jpg`, `.jpeg`, `.png`, `.bmp`, `.tif`, or `.tiff` files in:

```text
samples/input
```

### 3) Run

From the project folder:

```powershell
cd .\src\PalletLabelVision
dotnet restore
dotnet run -- --input ..\..\samples\input --output ..\..\outputs --tessdata ..\..\tessdata --lang eng --debug true
```

Or use the helper script from repo root:

```powershell
.\scripts\run-example.ps1
```

## Command-line arguments

```text
--input <path>       Input image file or folder
--output <path>      Output folder
--tessdata <path>    Path to Tesseract traineddata folder
--lang <code>        OCR language code (default: eng)
--debug <true|false> Save debug images (default: true)
--help               Show help
```

## Notes on OCR quality

This project is designed for pallet labels with relatively clear printed text. OCR accuracy improves when:

- the label occupies a meaningful area in the image,
- the image is not motion-blurred,
- text has decent contrast,
- lighting is even.

For production-grade logistics reading, consider adding:

- barcode / QR reading,
- multi-label detection,
- rotated text classification,
- regex validation per customer or SKU scheme,
- confidence-based retry pipelines.

## Troubleshooting

### `Tesseract.TesseractException: Failed to initialise tesseract engine`
Usually means:
- `eng.traineddata` is missing,
- `--tessdata` path is wrong,
- required native runtime prerequisites are missing.

### `Unable to load DLL 'OpenCvSharpExtern'`
Restore packages again and ensure the app is running on Windows.

### No label found
Try:
- moving the camera closer,
- increasing label size in the image,
- improving contrast,
- adjusting `MinContourAreaRatio` in `config/appsettings.json`.

## Suggested GitHub extras

To make the repo look more polished after you test it locally:

- Add real sample images and before/after screenshots.
- Add a GIF showing the pipeline.
- Add a `docs/` folder with architecture diagrams.
- Add a future roadmap section.

## Author credit

Built by Alan Masoud
