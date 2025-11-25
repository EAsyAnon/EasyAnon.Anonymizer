# EasyAnon.Anonymizer

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/8.0)

A robust, open-source tool for anonymizing files across multiple formats including DICOM, CSV, and more. Extensible architecture allows the open-source community to add support for additional formats.

## ⚠️ Important Disclaimer

**EasyAnon.Anonymizer is provided as-is for research and educational purposes. It is not a medical device and is not intended for diagnostic or clinical use. Always verify anonymization results manually. The developers are not responsible for data breaches or regulatory compliance issues arising from use of this software.**

### Data Privacy & Compliance

- **HIPAA/GDPR**: Users are responsible for ensuring compliance with applicable data protection regulations
- **Verification Required**: Always manually verify anonymization completeness before sharing files
- **No Warranty**: This software is provided without warranty of any kind
- **Security**: Report security vulnerabilities responsibly - see [SECURITY.md](SECURITY.md)
- **Test Data Only**: Never use real patient data in development or testing environments

## Features

- ✅ **DICOM Format Support** - Full DICOM anonymization with comprehensive tag removal
- ✅ **CSV Format Support** - Coming soon (community contributions welcome!)
- ✅ **Batch Processing** - Anonymize entire folders with recursive scanning
- ✅ **Progress Reporting** - Real-time progress updates during batch operations
- ✅ **Configurable Anonymization** - Choose what metadata to remove
- ✅ **Comprehensive Audit Trails** - Complete logging of all operations
- ✅ **Command-line Interface** - Easy integration into workflows
- ✅ **Extensible Architecture** - Easy to add support for new formats
- ✅ **Smart Output Management** - Preserve directory structure in batch operations

## Installation

### Prerequisites

- .NET 8.0 SDK or later

### Install as Global Tool

```bash
dotnet tool install --global EasyAnon.Anonymizer
```

### Build from Source

```bash
git clone https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer.git
cd EasyAnon.Anonymizer
dotnet build
```

## Quick Start

### Basic Usage - Single File

```bash
# Anonymize a DICOM file
easyanon --input myfile.dcm

# Specify output file
easyanon --input myfile.dcm --output anonymized.dcm

# Overwrite existing output file
easyanon --input myfile.dcm --output anonymized.dcm --overwrite
```

### Batch Processing - Folders

```bash
# Anonymize all files in a folder (recursive by default)
easyanon --input /path/to/folder

# Process only specific file types
easyanon --input /path/to/folder --pattern "*.dcm"

# Non-recursive (top-level folder only)
easyanon --input /path/to/folder --recursive false

# Specify output folder (preserves directory structure)
easyanon --input /path/to/input --output /path/to/output

# Combine with file pattern and options
easyanon --input /path/to/folder --output /path/to/output --pattern "*.dcm" --overwrite
```

### Advanced Options

```bash
# Keep patient name (not recommended)
easyanon --input myfile.dcm --keep-patient-name

# Keep dates
easyanon --input myfile.dcm --keep-dates

# Keep patient ID (not recommended)
easyanon --input myfile.dcm --keep-patient-id

# Process folder with custom settings
easyanon --input /path/to/folder --pattern "*.dcm" --keep-dates --recursive false
```

### Example Output - Single File

```
EasyAnon WSI Anonymizer
======================

Mode: Single File
Input file: sample.dcm

Processing...

✓ Anonymization successful!

Format:           Dicom
Output file:      sample_anonymized.dcm
Original size:    125.45 MB
Anonymized size:  124.98 MB
Duration:         1,234ms

Please verify the anonymized file before sharing.
```

### Example Output - Batch Processing

```
EasyAnon WSI Anonymizer
======================

Mode: Batch Processing
Input folder: /path/to/dicom/files
Recursive: True
Pattern: *.dcm

Discovering files...
Processing 15/15: image_015.dcm

======================
BATCH PROCESSING SUMMARY
======================

Total files found:    15
Successfully processed: 14
Skipped (unsupported): 1

Success rate:         93.3%
Total duration:       12,456ms (12.5s)
Original size:        1.85 GB
Anonymized size:      1.83 GB
Size reduction:       20.45 MB (1.1%)

✓ All files processed successfully!

Please verify the anonymized files before sharing.
```

## What Gets Anonymized?

By default, the following information is removed from DICOM files:

- ✅ Patient Name
- ✅ Patient ID
- ✅ Patient Birth Date
- ✅ Institution Name
- ✅ Physician Names (Referring, Performing, Operators)
- ✅ Study/Series/Acquisition Dates and Times
- ✅ All Private Tags
- ✅ Patient Address, Phone Numbers, Insurance Information
- ✅ Other identifying information

The **image data is preserved** to maintain diagnostic quality.

## Architecture

**Clean Architecture** with 4 projects following Domain-Driven Design:

```
EasyAnon.Anonymizer/
├── src/
│   ├── EasyAnon.Anonymizer.Domain/               # 💎 Pure domain (0 dependencies)
│   │   ├── Models, Exceptions, Interfaces
│   │
│   ├── EasyAnon.Anonymizer.Application/          # 🎯 Business logic
│   │   ├── Services, Validators, Strategies
│   │   └── Depends on: Domain
│   │
│   ├── EasyAnon.Anonymizer.Infrastructure.Dicom/ # 🏥 DICOM implementation
│   │   ├── DICOM format handler
│   │   └── Depends on: Domain, Application, fo-dicom
│   │
│   └── EasyAnon.Anonymizer.Console/              # 🖥️ CLI
│       ├── Command-line interface
│       └── Depends on: All layers
│
├── tests/
│   └── EasyAnon.Anonymizer.Tests/       # Unit tests
└── docs/                                    # Documentation
```

**Benefits**: Modular, testable, extensible. Add new formats without modifying existing code!

## Development

### Building

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```

### Running Locally

```bash
cd src/EasyAnon.Anonymizer.Console
dotnet run -- --input ../../test-files/sample.dcm
```

## Logging

All operations are logged to:
- Console (for immediate feedback)
- `logs/easyanon-YYYYMMDD.txt` (for audit trails)

Logs include:
- Timestamp
- Operation details
- File information (name, format, size)
- Success/failure status
- Duration
- Error details (if any)

## Configuration

Configuration can be customized in `appsettings.json`:

```json
{
  "AnonymizationDefaults": {
    "RemovePatientName": true,
    "RemovePatientId": true,
    "RemovePatientBirthDate": true,
    "RemoveInstitutionName": true,
    "RemovePhysicianNames": true,
    "RemoveDates": true,
    "RemovePrivateTags": true,
    "PreserveImageData": true
  }
}
```

## Contributing

We welcome contributions! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

- 📝 [Contributing Guidelines](CONTRIBUTING.md)
- 📋 [Code of Conduct](CODE_OF_CONDUCT.md)
- 🔒 [Security Policy](SECURITY.md)
- 👥 [Contributors](CONTRIBUTORS.md)

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Citation

If you use EasyAnon.Anonymizer in your research, please cite:

```bibtex
@software{easyanon_anonymizer,
  title = {EasyAnon.Anonymizer: Open-Source File Anonymization Tool},
  author = {EasyAnon Contributors},
  year = {2024},
  url = {https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer},
  license = {MIT}
}
```

## Acknowledgments

- Built with [Fellow Oak DICOM](https://github.com/fo-dicom/fo-dicom) for DICOM support
- Logging powered by [Serilog](https://serilog.net/)
- Command-line parsing with [System.CommandLine](https://github.com/dotnet/command-line-api)

## Support

- 📖 [Documentation](docs/)
- 🐛 [Report Issues](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/issues)
- 💬 [Discussions](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/discussions)

## Roadmap

- [x] DICOM format support
- [x] Batch processing support
- [x] Recursive folder scanning
- [x] Progress reporting
- [ ] SVS (Aperio) format support
- [ ] NDPI (Hamamatsu) format support
- [ ] MRXS (MIRAX) format support
- [ ] GUI application
- [ ] Web API
- [ ] Docker support
- [ ] Parallel processing for large batches

---

**Made with ❤️ by the EasyAnon Contributors**

