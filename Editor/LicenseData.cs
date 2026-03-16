/*
Copyright (c) 2026 Xavier Arpa López Thomas Peter ('xavierarpa')

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/
using System;
using System.Collections.Generic;

namespace LicenseHeaderTool.Editor
{
    internal enum LicenseType
    {
        NoLicense,
        AllRightsReserved,
        Proprietary,
        Apache2,
        GPLv3,
        MIT,
        BSD2Clause,
        BSD3Clause,
        BoostSoftware1,
        CC0_1_0,
        EclipsePublic2,
        AGPLv3,
        GPLv2,
        LGPLv2_1,
        LGPLv3,
        MozillaPublic2,
        Unlicense
    }

    internal sealed class LicenseInfo
    {
        public string Name { get; }
        public string ShortId { get; }
        public string[] Permissions { get; }
        public string[] Conditions { get; }
        public string[] Limitations { get; }
        public string Description { get; }
        public Func<string, int, string> GenerateHeader { get; }

        public LicenseInfo(
            string name,
            string shortId,
            string description,
            string[] permissions,
            string[] conditions,
            string[] limitations,
            Func<string, int, string> generateHeader)
        {
            Name = name;
            ShortId = shortId;
            Description = description;
            Permissions = permissions;
            Conditions = conditions;
            Limitations = limitations;
            GenerateHeader = generateHeader;
        }
    }

    internal static class LicenseDatabase
    {
        private static readonly Dictionary<LicenseType, LicenseInfo> licenses = new Dictionary<LicenseType, LicenseInfo>
        {
            [LicenseType.NoLicense] = new LicenseInfo(
                "No License",
                "NONE",
                "No license — all rights reserved. Others cannot copy, distribute, or modify your work without permission.",
                Array.Empty<string>(),
                Array.Empty<string>(),
                new[] { "No permission" },
                (holder, year) => ""
            ),

            [LicenseType.AllRightsReserved] = new LicenseInfo(
                "All Rights Reserved",
                "PROPRIETARY",
                "Simple copyright notice. All rights are reserved by the author. No permissions are granted to copy, modify, or distribute.",
                Array.Empty<string>(),
                new[] { "Copyright notice" },
                new[] { "No distribution", "No modification", "No commercial use", "No private use" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}
All rights reserved.

This source code is not licensed for use, copying, modification,
or distribution of any kind without the express written permission
of the copyright holder.
*/"
            ),

            [LicenseType.Proprietary] = new LicenseInfo(
                "Proprietary & Confidential",
                "PROPRIETARY",
                "Strict proprietary license for confidential code. Explicitly prohibits any use, copying, or distribution. Suitable for internal/private projects and trade secrets.",
                Array.Empty<string>(),
                new[] { "Copyright notice", "Confidentiality" },
                new[] { "No distribution", "No modification", "No commercial use", "No private use", "No reverse engineering" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}
PROPRIETARY AND CONFIDENTIAL

This file contains proprietary and confidential information.
Unauthorized copying, distribution, modification, or use of this file,
via any medium, is strictly prohibited.

This source code is provided under a strict non-disclosure agreement
and may not be disclosed to third parties, copied, or duplicated
in any form, in whole or in part, without the prior written
permission of the copyright holder.
*/"
            ),

            [LicenseType.Apache2] = new LicenseInfo(
                "Apache License 2.0",
                "Apache-2.0",
                "A permissive license whose main conditions require preservation of copyright and license notices. Contributors provide an express grant of patent rights.",
                new[] { "Commercial use", "Distribution", "Modification", "Patent use", "Private use" },
                new[] { "License and copyright notice", "State changes" },
                new[] { "Liability", "Trademark use", "Warranty" },
                (holder, year) =>
$@"/*
Copyright {year} {holder}

Licensed under the Apache License, Version 2.0 (the ""License"");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an ""AS IS"" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/"
            ),

            [LicenseType.GPLv3] = new LicenseInfo(
                "GNU General Public License v3.0",
                "GPL-3.0",
                "Permissions of this strong copyleft license are conditioned on making available complete source code of licensed works and modifications under the same license.",
                new[] { "Commercial use", "Distribution", "Modification", "Patent use", "Private use" },
                new[] { "Disclose source", "License and copyright notice", "Same license", "State changes" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (C) {year} {holder}

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program. If not, see <https://www.gnu.org/licenses/>.
*/"
            ),

            [LicenseType.MIT] = new LicenseInfo(
                "MIT License",
                "MIT",
                "A short and simple permissive license with conditions only requiring preservation of copyright and license notices.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                new[] { "License and copyright notice" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the ""Software""), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED ""AS IS"", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/"
            ),

            [LicenseType.BSD2Clause] = new LicenseInfo(
                "BSD 2-Clause \"Simplified\" License",
                "BSD-2-Clause",
                "A permissive license that comes in two variants, the BSD 2-Clause and BSD 3-Clause. Both have very minimal restrictions on how the software can be redistributed.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                new[] { "License and copyright notice" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice,
   this list of conditions and the following disclaimer.

2. Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS ""AS IS""
AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
*/"
            ),

            [LicenseType.BSD3Clause] = new LicenseInfo(
                "BSD 3-Clause \"New\" or \"Revised\" License",
                "BSD-3-Clause",
                "A permissive license similar to BSD 2-Clause, but with a 3rd clause that prohibits others from using the name of the copyright holder to endorse derived products without written consent.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                new[] { "License and copyright notice" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice,
   this list of conditions and the following disclaimer.

2. Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

3. Neither the name of the copyright holder nor the names of its contributors
   may be used to endorse or promote products derived from this software
   without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS ""AS IS""
AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
*/"
            ),

            [LicenseType.BoostSoftware1] = new LicenseInfo(
                "Boost Software License 1.0",
                "BSL-1.0",
                "A simple permissive license only requiring preservation of copyright and license notices for source (and not binary) distribution.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                new[] { "License and copyright notice for source" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}

Distributed under the Boost Software License, Version 1.0.
(See accompanying file LICENSE_1_0.txt or copy at
https://www.boost.org/LICENSE_1_0.txt)
*/"
            ),

            [LicenseType.CC0_1_0] = new LicenseInfo(
                "Creative Commons Zero v1.0 Universal",
                "CC0-1.0",
                "The Creative Commons CC0 Public Domain Dedication waives copyright interest in a work you've created and dedicates it to the world-wide public domain. Use CC0 to opt out of copyright entirely and ensure your work has the widest reach.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                Array.Empty<string>(),
                new[] { "Liability", "Patent use", "Trademark use", "Warranty" },
                (holder, year) =>
$@"/*
To the extent possible under law, {holder} has waived all copyright
and related or neighboring rights to this software. This work is
published from: worldwide.

See <https://creativecommons.org/publicdomain/zero/1.0/> for details.
*/"
            ),

            [LicenseType.EclipsePublic2] = new LicenseInfo(
                "Eclipse Public License 2.0",
                "EPL-2.0",
                "This commercially-friendly copyleft license provides the ability to commercially license binaries; a modern royalty-free patent license grant; and the ability for linked works to use other licenses, including commercial ones.",
                new[] { "Commercial use", "Distribution", "Modification", "Patent use", "Private use" },
                new[] { "Disclose source", "License and copyright notice", "Same license" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}

This program and the accompanying materials are made available under the
terms of the Eclipse Public License 2.0 which is available at
http://www.eclipse.org/legal/epl-2.0.

SPDX-License-Identifier: EPL-2.0
*/"
            ),

            [LicenseType.AGPLv3] = new LicenseInfo(
                "GNU Affero General Public License v3.0",
                "AGPL-3.0",
                "Permissions of this strongest copyleft license are conditioned on making available complete source code of licensed works and modifications, which include larger works using a licensed work, under the same license. When a modified version is used to provide a service over a network, the complete source code must be made available.",
                new[] { "Commercial use", "Distribution", "Modification", "Patent use", "Private use" },
                new[] { "Disclose source", "License and copyright notice", "Network use is distribution", "Same license", "State changes" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (C) {year} {holder}

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published
by the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program. If not, see <https://www.gnu.org/licenses/>.
*/"
            ),

            [LicenseType.GPLv2] = new LicenseInfo(
                "GNU General Public License v2.0",
                "GPL-2.0",
                "The GNU GPL is the most widely used free software license and has a strong copyleft requirement. When distributing derived works, the source code of the work must be made available under the same license.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                new[] { "Disclose source", "License and copyright notice", "Same license", "State changes" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (C) {year} {holder}

This program is free software; you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation; either version 2 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License along
with this program; if not, write to the Free Software Foundation, Inc.,
51 Franklin Street, Fifth Floor, Boston, MA 02110-1301 USA.
*/"
            ),

            [LicenseType.LGPLv2_1] = new LicenseInfo(
                "GNU Lesser General Public License v2.1",
                "LGPL-2.1",
                "Primarily used for software libraries, the GNU LGPL requires that derived works be licensed under the same license, but works that only link to it do not fall under this restriction.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                new[] { "Disclose source", "License and copyright notice", "Same license (library)", "State changes" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (C) {year} {holder}

This library is free software; you can redistribute it and/or
modify it under the terms of the GNU Lesser General Public
License as published by the Free Software Foundation; either
version 2.1 of the License, or (at your option) any later version.

This library is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU
Lesser General Public License for more details.

You should have received a copy of the GNU Lesser General Public
License along with this library; if not, write to the Free Software
Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA 02110-1301 USA
*/"
            ),

            [LicenseType.LGPLv3] = new LicenseInfo(
                "GNU Lesser General Public License v3.0",
                "LGPL-3.0",
                "Permissions of this copyleft license are conditioned on making available complete source code of licensed works and modifications under the same or the GNU GPLv3 license.",
                new[] { "Commercial use", "Distribution", "Modification", "Patent use", "Private use" },
                new[] { "Disclose source", "License and copyright notice", "Same license (library)" },
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (C) {year} {holder}

This library is free software; you can redistribute it and/or modify
it under the terms of the GNU Lesser General Public License as published
by the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This library is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
GNU Lesser General Public License for more details.

You should have received a copy of the GNU Lesser General Public License
along with this library. If not, see <https://www.gnu.org/licenses/>.
*/"
            ),

            [LicenseType.MozillaPublic2] = new LicenseInfo(
                "Mozilla Public License 2.0",
                "MPL-2.0",
                "Permissions of this weak copyleft license are conditioned on making available source code of licensed files and modifications under the same license.",
                new[] { "Commercial use", "Distribution", "Modification", "Patent use", "Private use" },
                new[] { "Disclose source", "License and copyright notice", "Same license (file)" },
                new[] { "Liability", "Trademark use", "Warranty" },
                (holder, year) =>
$@"/*
Copyright (c) {year} {holder}

This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
*/"
            ),

            [LicenseType.Unlicense] = new LicenseInfo(
                "The Unlicense",
                "Unlicense",
                "A license with no conditions whatsoever which dedicates works to the public domain. Unlicensed works, modifications, and larger works may be distributed under different terms and without source code.",
                new[] { "Commercial use", "Distribution", "Modification", "Private use" },
                Array.Empty<string>(),
                new[] { "Liability", "Warranty" },
                (holder, year) =>
$@"/*
This is free and unencumbered software released into the public domain.

Anyone is free to copy, modify, publish, use, compile, sell, or distribute
this software, either in source code form or as a compiled binary, for any
purpose, commercial or non-commercial, and by any means.

In jurisdictions that recognize copyright laws, the author or authors of this
software dedicate any and all copyright interest in the software to the
public domain. We make this dedication for the benefit of the public at
large and to the detriment of our heirs and successors. We intend this
dedication to be an overt act of relinquishment in perpetuity of all present
and future rights to this software under copyright law.

THE SOFTWARE IS PROVIDED ""AS IS"", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN
ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

For more information, please refer to <https://unlicense.org>
*/"
            ),
        };

        public static LicenseInfo Get(LicenseType type)
        {
            return licenses[type];
        }

        public static string[] GetDisplayNames()
        {
            var types = (LicenseType[])Enum.GetValues(typeof(LicenseType));
            var names = new string[types.Length];
            for (int i = 0; i < types.Length; i++)
            {
                names[i] = licenses[types[i]].Name;
            }
            return names;
        }
    }
}
