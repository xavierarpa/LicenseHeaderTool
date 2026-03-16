# Changelog

All notable changes to this package will be documented in this file.

## [1.0.0] - 2026-03-16

### Added
- **EditorWindow** accessible via `Tools > License Header Tool`
- **14 open-source licenses** — MIT, Apache 2.0, GPL v3, GPL v2, LGPL v3, LGPL v2.1, AGPL v3, BSD 2-Clause, BSD 3-Clause, Boost Software 1.0, Creative Commons Zero v1.0, Eclipse Public License 2.0, Mozilla Public License 2.0, The Unlicense
- **2 proprietary options** — "All Rights Reserved" (simple copyright) and "Proprietary & Confidential" (strict NDA-style) for private/internal code
- **"No License" option** — does not generate any header
- **License details panel** — shows permissions, conditions, and limitations for each license (similar to choosealicense.com)
- **Live header preview** — real-time preview with your name and year
- **Folder scanning** — recursively finds all `.cs` files and reports how many have/don't have a license header
- **Smart detection** — recognizes existing license headers by detecting keywords (copyright, license, warranty, etc.) in block comments
- **Apply to files without license** — only adds headers to files that don't have one
- **Apply / Replace all** — overwrites existing license headers across all scanned files (with confirmation dialog)
- **Remove all licenses** — strips license headers from all scanned files (with confirmation dialog)
- **File list view** — shows all scanned files with icons indicating license status
- **Customizable copyright holder and year**
