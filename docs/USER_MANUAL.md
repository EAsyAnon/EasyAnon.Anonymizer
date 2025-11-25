# EasyAnon.Anonymizer User Manual

## Table of Contents

1. [Introduction](#introduction)
2. [Installation](#installation)
3. [Quick Start](#quick-start)
4. [Command-Line Options](#command-line-options)
5. [Usage Examples](#usage-examples)
6. [Supported Formats](#supported-formats)
7. [Anonymization Options](#anonymization-options)
8. [Batch Processing](#batch-processing)
9. [Logging and Audit Trails](#logging-and-audit-trails)
10. [Troubleshooting](#troubleshooting)
11. [Best Practices](#best-practices)
12. [FAQ](#faq)

---

## Introduction

**EasyAnon.Anonymizer** is a robust, open-source command-line tool for anonymizing files across multiple formats. Currently, it supports DICOM files, with an extensible architecture that allows the community to add support for additional formats like CSV, SVS, NDPI, and MRXS.

### Key Features

- ✅ **DICOM Format Support** - Full DICOM anonymization with comprehensive tag removal
- ✅ **Batch Processing** - Anonymize entire folders with recursive scanning
- ✅ **Progress Reporting** - Real-time progress updates during batch operations
- ✅ **Configurable Anonymization** - Choose what metadata to remove
- ✅ **Comprehensive Audit Trails** - Complete logging of all operations
- ✅ **Command-line Interface** - Easy integration into workflows
- ✅ **Extensible Architecture** - Easy to add support for new formats

---

## Installation

### Prerequisites

- **.NET 8.0 SDK** or later
- Windows, Linux, or macOS

### Install as Global Tool (Recommended)

The easiest way to install EasyAnon.Anonymizer is as a .NET global tool:

```bash
dotnet tool install --global EasyAnon.Anonymizer
```

After installation, you can use the `easyanon` command from anywhere in your terminal.

### Build from Source

If you prefer to build from source:

```bash
git clone https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer.git
cd EasyAnon.Anonymizer
dotnet build
```

Then run the application from the build output:

```bash
cd src/EasyAnon.Anonymizer.Console/bin/Debug/net8.0
./EasyAnon.Anonymizer.Console.exe --input yourfile.dcm
```

### Verify Installation

To verify your installation, run:

```bash
easyanon --help
```

You should see the help information for the application.

---

## Quick Start

### Anonymize a Single File

The simplest usage is to anonymize a single file:

```bash
easyanon --input myfile.dcm
```

This will create an anonymized version with the suffix `_anonymized` added to the filename (e.g., `myfile_anonymized.dcm`).

### Specify Output File

To specify a custom output filename:

```bash
easyanon --input myfile.dcm --output anonymized.dcm
```

### Anonymize a Folder

To anonymize all files in a folder:

```bash
easyanon --input /path/to/folder
```

By default, this processes all files recursively (including subfolders).

---

## Command-Line Options

### Required Options

| Option | Short | Description |
|--------|-------|-------------|
| `--input` | `-i` | Path to the input file or folder to anonymize |

### Optional Options

| Option | Short | Description | Default |
|--------|-------|-------------|---------|
| `--output` | `-o` | Path to the output file (single file) or folder (batch processing) | Auto-generated |
| `--overwrite` | `-f` | Overwrite output file if it already exists | `false` |
| `--recursive` | `-r` | Process folders recursively (includes all subfolders) | `true` |
| `--pattern` | `-p` | File pattern for batch processing (e.g., `*.dcm`) | `*.*` |
| `--keep-patient-name` | | Keep patient name (not recommended) | `false` |
| `--keep-patient-id` | | Keep patient ID (not recommended) | `false` |
| `--keep-dates` | | Keep dates in the file | `false` |

### Option Details

#### `--input` / `-i` (Required)

The path to the file or folder you want to anonymize. Can be:
- A single file: `myfile.dcm`
- A folder: `C:\Data\DICOM\`
- A relative path: `./data/`
- An absolute path: `/home/user/data/`

**Examples:**
```bash
easyanon --input sample.dcm
easyanon --input C:\MedicalData\DICOM\
easyanon -i ./data/
```

#### `--output` / `-o` (Optional)

For **single file** mode:
- Specifies the output filename
- If omitted, creates a file with `_anonymized` suffix

For **batch processing** mode:
- Specifies the output folder
- If omitted, creates anonymized files in the same folder with `_anonymized` suffix
- Preserves directory structure when processing recursively

**Examples:**
```bash
# Single file
easyanon --input file.dcm --output anonymized.dcm

# Batch processing
easyanon --input ./input/ --output ./output/
```

#### `--overwrite` / `-f` (Optional)

When set to `true`, overwrites existing output files without prompting.

**Example:**
```bash
easyanon --input file.dcm --output output.dcm --overwrite
```

#### `--recursive` / `-r` (Optional)

Controls whether subfolders are processed during batch operations.

- `true` (default): Processes all files in subfolders
- `false`: Only processes files in the top-level folder

**Examples:**
```bash
# Process recursively (default)
easyanon --input ./data/

# Process only top-level folder
easyanon --input ./data/ --recursive false
```

#### `--pattern` / `-p` (Optional)

File pattern filter for batch processing. Uses standard wildcard patterns.

**Common Patterns:**
- `*.dcm` - Only DICOM files
- `*.dicom` - Alternative DICOM extension
- `*.*` - All files (default)
- `image_*.dcm` - Files starting with "image_"

**Examples:**
```bash
easyanon --input ./data/ --pattern "*.dcm"
easyanon --input ./data/ --pattern "image_*.dcm"
```

#### `--keep-patient-name` (Optional)

⚠️ **Not Recommended**: Keeps patient name in the anonymized file. This defeats the purpose of anonymization and should only be used for testing.

**Example:**
```bash
easyanon --input file.dcm --keep-patient-name
```

#### `--keep-patient-id` (Optional)

⚠️ **Not Recommended**: Keeps patient ID in the anonymized file. This defeats the purpose of anonymization and should only be used for testing.

**Example:**
```bash
easyanon --input file.dcm --keep-patient-id
```

#### `--keep-dates` (Optional)

Keeps dates in the anonymized file. May be useful if you need to preserve temporal information while removing patient identifiers.

**Example:**
```bash
easyanon --input file.dcm --keep-dates
```

---

## Usage Examples

### Example 1: Basic Single File Anonymization

```bash
easyanon --input patient_data.dcm
```

**Output:**
```
EasyAnon WSI Anonymizer
======================

Mode: Single File
Input file: patient_data.dcm

Processing...

✓ Anonymization successful!

Format:           Dicom
Output file:      patient_data_anonymized.dcm
Original size:    125.45 MB
Anonymized size:  124.98 MB
Duration:         1,234ms

Please verify the anonymized file before sharing.
```

### Example 2: Single File with Custom Output

```bash
easyanon --input original.dcm --output anonymized.dcm
```

### Example 3: Batch Processing - All Files in Folder

```bash
easyanon --input C:\MedicalData\DICOM\
```

### Example 4: Batch Processing - Specific File Type

```bash
easyanon --input ./data/ --pattern "*.dcm"
```

### Example 5: Batch Processing with Custom Output Folder

```bash
easyanon --input ./input/ --output ./anonymized/ --pattern "*.dcm"
```

### Example 6: Non-Recursive Processing

```bash
easyanon --input ./data/ --recursive false --pattern "*.dcm"
```

### Example 7: Overwrite Existing Files

```bash
easyanon --input file.dcm --output output.dcm --overwrite
```

### Example 8: Keep Dates (Preserve Temporal Information)

```bash
easyanon --input file.dcm --keep-dates
```

### Example 9: Complex Batch Processing

```bash
easyanon --input C:\Data\DICOM\ --output C:\Anonymized\ --pattern "*.dcm" --recursive true --overwrite
```

---

## Supported Formats

### Currently Supported

- **DICOM** (`.dcm`, `.dicom`) - Full support for DICOM anonymization

### Coming Soon

The extensible architecture allows community contributions for:
- CSV files
- SVS (Aperio) format
- NDPI (Hamamatsu) format
- MRXS (MIRAX) format

---

## Anonymization Options

### What Gets Anonymized by Default?

By default, EasyAnon.Anonymizer removes the following information from DICOM files:

- ✅ **Patient Name** - Patient's full name
- ✅ **Patient ID** - Unique patient identifier
- ✅ **Patient Birth Date** - Date of birth
- ✅ **Institution Name** - Healthcare facility name
- ✅ **Physician Names** - Referring, Performing, and Operator names
- ✅ **Study/Series/Acquisition Dates and Times** - All temporal identifiers
- ✅ **All Private Tags** - Custom vendor-specific tags
- ✅ **Patient Address** - Physical address information
- ✅ **Phone Numbers** - Contact information
- ✅ **Insurance Information** - Insurance details
- ✅ **Other Identifying Information** - Any other PHI (Protected Health Information)

### What is Preserved?

- ✅ **Image Data** - All pixel data is preserved to maintain diagnostic quality
- ✅ **Image Dimensions** - Width, height, bit depth
- ✅ **Image Format** - Compression and encoding
- ✅ **Technical Metadata** - Scanner settings, acquisition parameters (if not identifying)

### Customizing Anonymization

You can customize what gets removed using command-line options:

```bash
# Keep dates (preserve temporal information)
easyanon --input file.dcm --keep-dates

# Keep patient name (NOT RECOMMENDED - testing only)
easyanon --input file.dcm --keep-patient-name

# Keep patient ID (NOT RECOMMENDED - testing only)
easyanon --input file.dcm --keep-patient-id
```

⚠️ **Warning**: Keeping patient identifiers defeats the purpose of anonymization. Only use these options for testing with non-sensitive data.

---

## Batch Processing

### Overview

Batch processing allows you to anonymize multiple files at once, either from a single folder or recursively through a directory tree.

### Basic Batch Processing

```bash
easyanon --input /path/to/folder
```

This will:
- Process all files in the folder
- Include subfolders (recursive by default)
- Create anonymized files with `_anonymized` suffix
- Preserve directory structure

### Batch Processing Options

#### File Pattern Filtering

Process only specific file types:

```bash
easyanon --input ./data/ --pattern "*.dcm"
```

#### Non-Recursive Processing

Process only files in the top-level folder:

```bash
easyanon --input ./data/ --recursive false
```

#### Custom Output Folder

Specify where anonymized files should be saved:

```bash
easyanon --input ./input/ --output ./output/
```

The directory structure will be preserved in the output folder.

### Batch Processing Output

After batch processing, you'll see a summary:

```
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

### Progress Reporting

During batch processing, you'll see real-time progress:

```
Processing 5/15: image_005.dcm
```

---

## Logging and Audit Trails

### Log Files

All operations are automatically logged to:

- **Console** - Immediate feedback during execution
- **Log Files** - `logs/easyanon-YYYYMMDD.txt` (daily rotation)

### Log File Location

Log files are created in:
- **Windows**: `logs/easyanon-YYYYMMDD.txt` (in the application directory)
- **Linux/macOS**: `logs/easyanon-YYYYMMDD.txt` (in the current working directory)

### Log Contents

Each log entry includes:
- **Timestamp** - Exact time of operation
- **Operation Details** - What was performed
- **File Information** - File name, format, size
- **Success/Failure Status** - Operation result
- **Duration** - Processing time
- **Error Details** - Full error information (if any)

### Example Log Entry

```
2024-11-10 14:23:45.123 +00:00 [INF] Starting anonymization
File: sample.dcm
Format: Dicom
Size: 125,456,789 bytes
...
2024-11-10 14:23:46.357 +00:00 [INF] Anonymization completed successfully
Duration: 1234ms
Output: sample_anonymized.dcm
```

### Audit Trail Best Practices

1. **Review Logs Regularly** - Check logs after each batch operation
2. **Archive Logs** - Keep logs for compliance and troubleshooting
3. **Verify Anonymization** - Always manually verify anonymized files
4. **Secure Log Storage** - Logs may contain file paths and metadata

---

## Troubleshooting

### Common Issues

#### Issue: "Input path does not exist"

**Problem**: The specified input file or folder doesn't exist.

**Solution**:
- Check the path spelling
- Use absolute paths if relative paths don't work
- Ensure you have read permissions for the input location

```bash
# Use absolute path
easyanon --input C:\Full\Path\To\File.dcm

# Check if file exists first
dir file.dcm  # Windows
ls file.dcm   # Linux/macOS
```

#### Issue: "Output file already exists"

**Problem**: The output file already exists and `--overwrite` was not specified.

**Solution**:
- Use `--overwrite` flag to replace existing files
- Or specify a different output filename

```bash
easyanon --input file.dcm --output newfile.dcm --overwrite
```

#### Issue: "Unsupported format"

**Problem**: The file format is not supported.

**Solution**:
- Currently, only DICOM files (`.dcm`, `.dicom`) are supported
- Check the file extension
- Verify the file is a valid DICOM file

#### Issue: "Access denied" or Permission Errors

**Problem**: Insufficient permissions to read input or write output.

**Solution**:
- Run with appropriate permissions
- Check file/folder permissions
- Ensure output directory exists and is writable

```bash
# Windows: Run as Administrator if needed
# Linux/macOS: Use sudo if needed (not recommended for user files)
```

#### Issue: "Out of memory" or Slow Performance

**Problem**: Large files or many files causing performance issues.

**Solution**:
- Process files in smaller batches
- Ensure sufficient disk space
- Close other applications to free memory

### Error Codes

The application uses standard exit codes:
- `0` - Success
- `1` - Application error (known exception)
- `2` - Fatal error (unexpected exception)

### Getting Help

If you encounter issues:

1. **Check the Logs** - Review `logs/easyanon-YYYYMMDD.txt` for detailed error information
2. **Verify Input** - Ensure input files are valid and accessible
3. **Check Permissions** - Verify read/write permissions
4. **Report Issues** - Open an issue on GitHub with:
   - Error message
   - Log file excerpt
   - Input file type and size
   - Command used

---

## Best Practices

### Before Anonymization

1. **Backup Original Files** - Always keep a backup of original files
2. **Test on Sample Data** - Test anonymization on non-sensitive sample files first
3. **Verify File Format** - Ensure files are in supported formats
4. **Check Disk Space** - Ensure sufficient space for output files

### During Anonymization

1. **Monitor Progress** - Watch the console output for errors
2. **Check Logs** - Review log files for detailed information
3. **Don't Interrupt** - Let batch operations complete fully

### After Anonymization

1. **Verify Results** - Always manually verify anonymized files
2. **Check File Integrity** - Ensure files open correctly in DICOM viewers
3. **Review Logs** - Check logs for any warnings or errors
4. **Validate Anonymization** - Use DICOM tools to verify PHI removal
5. **Secure Storage** - Store anonymized files securely

### Security Best Practices

1. **Never Use Real Data for Testing** - Always use test/sample data
2. **Secure Log Files** - Logs may contain sensitive paths
3. **Verify Before Sharing** - Always verify anonymization before sharing files
4. **Follow Regulations** - Ensure compliance with HIPAA, GDPR, etc.
5. **Document Process** - Keep records of anonymization procedures

### Performance Tips

1. **Batch Processing** - Use batch mode for multiple files
2. **File Patterns** - Use `--pattern` to filter files efficiently
3. **Output Folder** - Specify output folder for better organization
4. **Recursive Processing** - Use `--recursive false` if you only need top-level files

---

## FAQ

### Q: Can I anonymize files other than DICOM?

**A**: Currently, only DICOM files are supported. The architecture is extensible, and community contributions for CSV, SVS, NDPI, and MRXS formats are welcome.

### Q: Does anonymization affect image quality?

**A**: No. Anonymization only removes metadata. All pixel data and image quality are preserved.

### Q: Can I undo anonymization?

**A**: No. Anonymization is irreversible. Always keep backups of original files.

### Q: Is the anonymization HIPAA compliant?

**A**: EasyAnon.Anonymizer provides tools for anonymization, but compliance is your responsibility. Always verify results and follow your organization's policies.

### Q: Can I anonymize files in place (overwrite originals)?

**A**: Yes, but it's not recommended. Use `--output` to specify the same file, but always keep backups.

### Q: How do I verify anonymization worked?

**A**: 
1. Check the log files for confirmation
2. Open files in a DICOM viewer and check metadata
3. Use DICOM tools to list all tags and verify PHI removal

### Q: What happens if a file fails during batch processing?

**A**: The file is skipped, and the error is logged. The batch continues processing other files. Check the summary and logs for details.

### Q: Can I customize what gets anonymized?

**A**: Yes, using `--keep-patient-name`, `--keep-patient-id`, and `--keep-dates` options. However, keeping identifiers defeats the purpose of anonymization.

### Q: How do I process only specific files in a folder?

**A**: Use the `--pattern` option with wildcards:
```bash
easyanon --input ./data/ --pattern "image_*.dcm"
```

### Q: Where are log files stored?

**A**: Log files are stored in the `logs/` directory relative to where you run the application, with daily rotation (e.g., `logs/easyanon-20241110.txt`).

---

## Additional Resources

- **GitHub Repository**: [https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer)
- **Documentation**: See the main [README.md](../README.md)
- **Contributing**: See [CONTRIBUTING.md](../CONTRIBUTING.md)
- **Issues**: Report issues on [GitHub Issues](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/issues)
- **Discussions**: Join discussions on [GitHub Discussions](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/discussions)

---

## Support

For support:
- 📖 Check this manual and the [README.md](../README.md)
- 🐛 [Report Issues](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/issues)
- 💬 [Start a Discussion](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/discussions)

---

**Last Updated**: November 2024  
**Version**: 1.0.0

