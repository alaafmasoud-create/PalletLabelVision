# PalletLabel Vision (C#)

it built for detecting pallet or box labels in images, rectifying the label region, running OCR, and exporting results to CSV with annotated output images.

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

### Unable to load DLL 'OpenCvSharpExtern'`
Restore packages again and ensure the app is running on Windows.

### No label found
Try:
- moving the camera closer,
- increasing label size in the image,
- improving contrast,
- adjusting `MinContourAreaRatio` in `config/appsettings.json`.


## Author credit

Built by Alan Masoud
