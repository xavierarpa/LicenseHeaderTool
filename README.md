# License Header Tool

Unity Editor tool for managing license headers in C# scripts.

[![Unity](https://img.shields.io/badge/Unity-2020.3+-black.svg)](https://unity3d.com/get-unity/download/archive)
[![MIT License](https://img.shields.io/badge/License-MIT-green.svg)](https://choosealicense.com/licenses/mit/)

## Features

- **14 open-source licenses** — MIT, Apache 2.0, GPL v3/v2, LGPL v3/v2.1, AGPL v3, BSD 2/3-Clause, Boost 1.0, CC0 1.0, EPL 2.0, MPL 2.0, Unlicense
- **Proprietary options** — All Rights Reserved and Proprietary & Confidential for private/internal code
- **License details** — permissions, conditions, and limitations displayed like [choosealicense.com](https://choosealicense.com)
- **Live preview** — see the exact header that will be inserted
- **Smart detection** — recognizes existing license headers in block comments
- **Batch operations** — apply, replace, or remove headers across entire folders
- **Customizable** — set your copyright holder name and year

## Installation

### Unity Package Manager (git URL)

1. Open **Window > Package Manager**
2. Click **+** > **Add package from git URL...**
3. Paste:
```
https://github.com/xavierarpa/LicenseHeaderTool.git
```

### Manual

Copy the folder into your project's `Assets/` or `Packages/` directory.

## Usage

1. Open **Tools > License Header Tool**
2. Drag a folder into the **Target Folder** field
3. Click **Scan** to find all `.cs` files
4. Set your **Copyright Holder** name and **Year**
5. Choose a **License** from the dropdown
6. Review the **License Details** (permissions, conditions, limitations)
7. Check the **Header Preview**
8. Click one of:
   - **Apply to files WITHOUT license** — only adds to files missing a header
   - **Apply / Replace ALL files** — overwrites existing headers (confirmation required)
   - **Remove ALL licenses** — strips headers from all files (confirmation required)

## Supported Licenses

| License | Type |
|---------|------|
| All Rights Reserved | Proprietary |
| Proprietary & Confidential | Proprietary |
| MIT License | Permissive |
| Apache License 2.0 | Permissive |
| BSD 2-Clause "Simplified" | Permissive |
| BSD 3-Clause "New" or "Revised" | Permissive |
| Boost Software License 1.0 | Permissive |
| Creative Commons Zero v1.0 | Public Domain |
| The Unlicense | Public Domain |
| Mozilla Public License 2.0 | Weak Copyleft |
| Eclipse Public License 2.0 | Weak Copyleft |
| GNU Lesser General Public License v2.1 | Weak Copyleft |
| GNU Lesser General Public License v3.0 | Weak Copyleft |
| GNU General Public License v2.0 | Strong Copyleft |
| GNU General Public License v3.0 | Strong Copyleft |
| GNU Affero General Public License v3.0 | Strong Copyleft |

## How Detection Works

The tool detects existing license headers by looking for a `/* ... */` block comment at the start of a file that contains any of these keywords: `copyright`, `license`, `permission`, `warranty`, `public domain`, `redistribute`.

## Requirements

- Unity 2020.3 or later

## License

[MIT](LICENSE)
