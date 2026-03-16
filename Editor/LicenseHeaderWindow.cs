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
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace LicenseHeaderTool.Editor
{
    internal sealed class LicenseHeaderWindow : EditorWindow
    {
        private const string WINDOW_TITLE = "License Header Tool";
        private const float MIN_WIDTH = 750f;
        private const float MIN_HEIGHT = 600f;

        // Regex to detect an existing license block comment at the start of a file
        private static readonly Regex licenseBlockRegex = new Regex(
            @"^\s*/\*.*?\*/\s*",
            RegexOptions.Singleline | RegexOptions.Compiled);

        // Configuration
        private DefaultAsset targetFolder;
        private LicenseType selectedLicense = LicenseType.MIT;
        private string copyrightHolder = "Your Name Here";
        private int copyrightYear;

        // State
        private List<ScriptFileInfo> scannedFiles = new List<ScriptFileInfo>();
        private int totalFileCount;
        private bool hasScanned;
        private Vector2 scrollFiles;
        private Vector2 scrollPreview;
        private Vector2 scrollLicenseInfo;
        private string statusMessage = "";
        private MessageType statusMessageType = MessageType.None;

        // Styles
        private GUIStyle headerStyle;
        private GUIStyle boxStyle;
        private GUIStyle previewStyle;
        private GUIStyle tagPermission;
        private GUIStyle tagCondition;
        private GUIStyle tagLimitation;
        private bool stylesInitialized;

        // Foldouts
        private bool showLicenseDetails = true;
        private bool showPreview = true;
        private bool showFileList;

        [MenuItem("Tools/License Header Tool")]
        public static void ShowWindow()
        {
            var window = GetWindow<LicenseHeaderWindow>(WINDOW_TITLE);
            window.minSize = new Vector2(MIN_WIDTH, MIN_HEIGHT);
            window.Show();
        }

        private void OnEnable()
        {
            copyrightYear = DateTime.Now.Year;
        }

        private void InitStyles()
        {
            if (stylesInitialized)
            {
                return;
            }

            headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 14,
                margin = new RectOffset(0, 0, 10, 10)
            };

            boxStyle = new GUIStyle("box")
            {
                padding = new RectOffset(10, 10, 10, 10),
                margin = new RectOffset(0, 0, 5, 5)
            };

            previewStyle = new GUIStyle(EditorStyles.textArea)
            {
                wordWrap = true,
                richText = false,
                font = Font.CreateDynamicFontFromOSFont("Consolas", 11),
                fontSize = 11
            };

            tagPermission = CreateTagStyle(new Color(0.2f, 0.65f, 0.32f));
            tagCondition = CreateTagStyle(new Color(0.2f, 0.45f, 0.75f));
            tagLimitation = CreateTagStyle(new Color(0.75f, 0.25f, 0.25f));

            stylesInitialized = true;
        }

        private static GUIStyle CreateTagStyle(Color bgColor)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, bgColor);
            tex.Apply();

            return new GUIStyle(EditorStyles.miniLabel)
            {
                normal = { background = tex, textColor = Color.white },
                padding = new RectOffset(6, 6, 2, 2),
                margin = new RectOffset(2, 2, 2, 2),
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = 10
            };
        }

        private void OnGUI()
        {
            InitStyles();

            EditorGUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);
            {
                DrawHeader();
                DrawConfiguration();
                DrawLicenseInfo();
                DrawPreview();
                DrawActions();
                DrawStatusMessage();
                DrawFileList();
            }
            EditorGUILayout.EndVertical();
        }

        // ── Header ──

        private void DrawHeader()
        {
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("License Header Tool", headerStyle);
            EditorGUILayout.HelpBox(
                "Scan a folder of C# scripts and apply a license header to each file.\n" +
                "Existing license headers (block comments at file start) are detected and can be replaced.",
                MessageType.Info);
            EditorGUILayout.Space(5);
        }

        // ── Configuration ──

        private void DrawConfiguration()
        {
            EditorGUILayout.BeginVertical(boxStyle);
            {
                EditorGUILayout.LabelField("Configuration", EditorStyles.boldLabel);
                EditorGUILayout.Space(3);

                // Folder
                EditorGUILayout.BeginHorizontal();
                {
                    targetFolder = (DefaultAsset)EditorGUILayout.ObjectField(
                        new GUIContent("Target Folder", "Folder containing .cs scripts to process"),
                        targetFolder,
                        typeof(DefaultAsset),
                        false);

                    if (GUILayout.Button("Scan", GUILayout.Width(60)))
                    {
                        ScanFolder();
                    }
                }
                EditorGUILayout.EndHorizontal();

                if (hasScanned)
                {
                    int withLicense = 0;
                    int withoutLicense = 0;
                    foreach (var f in scannedFiles)
                    {
                        if (f.HasLicense)
                        {
                            withLicense++;
                        }
                        else
                        {
                            withoutLicense++;
                        }
                    }
                    EditorGUILayout.HelpBox(
                        $"Found {totalFileCount} .cs files  |  {withLicense} with license  |  {withoutLicense} without license",
                        MessageType.None);
                }

                EditorGUILayout.Space(5);

                // Copyright holder
                copyrightHolder = EditorGUILayout.TextField(
                    new GUIContent("Copyright Holder", "Your name / company as it will appear in the header"),
                    copyrightHolder);

                // Year
                copyrightYear = EditorGUILayout.IntField(
                    new GUIContent("Year", "Copyright year"),
                    copyrightYear);

                EditorGUILayout.Space(3);

                // License type
                selectedLicense = (LicenseType)EditorGUILayout.EnumPopup(
                    new GUIContent("License", "Choose a license to apply"),
                    selectedLicense);
            }
            EditorGUILayout.EndVertical();
        }

        // ── License Details ──

        private void DrawLicenseInfo()
        {
            var info = LicenseDatabase.Get(selectedLicense);

            showLicenseDetails = EditorGUILayout.Foldout(showLicenseDetails, "License Details", true);
            if (!showLicenseDetails)
            {
                return;
            }

            EditorGUILayout.BeginVertical(boxStyle);
            {
                EditorGUILayout.LabelField(info.Name, EditorStyles.boldLabel);
                EditorGUILayout.Space(2);
                EditorGUILayout.LabelField(info.Description, EditorStyles.wordWrappedLabel);
                EditorGUILayout.Space(8);

                EditorGUILayout.BeginHorizontal();
                {
                    // Permissions column
                    EditorGUILayout.BeginVertical(GUILayout.MinWidth(200));
                    {
                        EditorGUILayout.LabelField("Permissions", EditorStyles.boldLabel);
                        foreach (var p in info.Permissions)
                        {
                            EditorGUILayout.BeginHorizontal();
                            GUILayout.Label("\u2713", tagPermission, GUILayout.Width(18));
                            EditorGUILayout.LabelField(p);
                            EditorGUILayout.EndHorizontal();
                        }
                    }
                    EditorGUILayout.EndVertical();

                    // Conditions column
                    EditorGUILayout.BeginVertical(GUILayout.MinWidth(200));
                    {
                        EditorGUILayout.LabelField("Conditions", EditorStyles.boldLabel);
                        if (info.Conditions.Length == 0)
                        {
                            EditorGUILayout.LabelField("None", EditorStyles.miniLabel);
                        }
                        foreach (var c in info.Conditions)
                        {
                            EditorGUILayout.BeginHorizontal();
                            GUILayout.Label("\u24D8", tagCondition, GUILayout.Width(18));
                            EditorGUILayout.LabelField(c);
                            EditorGUILayout.EndHorizontal();
                        }
                    }
                    EditorGUILayout.EndVertical();

                    // Limitations column
                    EditorGUILayout.BeginVertical(GUILayout.MinWidth(200));
                    {
                        EditorGUILayout.LabelField("Limitations", EditorStyles.boldLabel);
                        foreach (var l in info.Limitations)
                        {
                            EditorGUILayout.BeginHorizontal();
                            GUILayout.Label("\u2717", tagLimitation, GUILayout.Width(18));
                            EditorGUILayout.LabelField(l);
                            EditorGUILayout.EndHorizontal();
                        }
                    }
                    EditorGUILayout.EndVertical();
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndVertical();
        }

        // ── Preview ──

        private void DrawPreview()
        {
            showPreview = EditorGUILayout.Foldout(showPreview, "Header Preview", true);
            if (!showPreview)
            {
                return;
            }

            var info = LicenseDatabase.Get(selectedLicense);
            string preview = info.GenerateHeader(copyrightHolder, copyrightYear);

            EditorGUILayout.BeginVertical(boxStyle);
            {
                if (string.IsNullOrEmpty(preview))
                {
                    EditorGUILayout.HelpBox("No license selected — no header will be applied.", MessageType.Warning);
                }
                else
                {
                    scrollPreview = EditorGUILayout.BeginScrollView(scrollPreview, GUILayout.MaxHeight(200));
                    {
                        EditorGUILayout.TextArea(preview, previewStyle, GUILayout.ExpandHeight(true));
                    }
                    EditorGUILayout.EndScrollView();
                }
            }
            EditorGUILayout.EndVertical();
        }

        // ── Actions ──

        private void DrawActions()
        {
            EditorGUILayout.Space(5);
            EditorGUILayout.BeginHorizontal();
            {
                bool canApply = hasScanned && scannedFiles.Count > 0 && selectedLicense != LicenseType.NoLicense;

                GUI.enabled = canApply;
                if (GUILayout.Button("Apply to files WITHOUT license", GUILayout.Height(30)))
                {
                    ApplyLicense(false);
                }
                if (GUILayout.Button("Apply / Replace ALL files", GUILayout.Height(30)))
                {
                    if (EditorUtility.DisplayDialog(
                        "Replace All License Headers",
                        $"This will overwrite existing license headers in {scannedFiles.Count} files.\n\nContinue?",
                        "Yes, Replace All",
                        "Cancel"))
                    {
                        ApplyLicense(true);
                    }
                }
                GUI.enabled = true;

                GUI.enabled = hasScanned && scannedFiles.Count > 0;
                GUI.backgroundColor = new Color(1f, 0.45f, 0.45f);
                if (GUILayout.Button("Remove ALL licenses", GUILayout.Height(30), GUILayout.Width(160)))
                {
                    if (EditorUtility.DisplayDialog(
                        "Remove All License Headers",
                        "This will remove existing license headers from ALL scanned files.\n\nContinue?",
                        "Yes, Remove All",
                        "Cancel"))
                    {
                        RemoveAllLicenses();
                    }
                }
                GUI.backgroundColor = Color.white;
                GUI.enabled = true;
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(3);
        }

        // ── Status ──

        private void DrawStatusMessage()
        {
            if (!string.IsNullOrEmpty(statusMessage))
            {
                EditorGUILayout.HelpBox(statusMessage, statusMessageType);
            }
        }

        // ── File List ──

        private void DrawFileList()
        {
            if (!hasScanned || scannedFiles.Count == 0)
            {
                return;
            }

            showFileList = EditorGUILayout.Foldout(showFileList, $"Scanned Files ({scannedFiles.Count})", true);
            if (!showFileList)
            {
                return;
            }

            EditorGUILayout.BeginVertical(boxStyle);
            {
                scrollFiles = EditorGUILayout.BeginScrollView(scrollFiles, GUILayout.MaxHeight(250));
                {
                    foreach (var file in scannedFiles)
                    {
                        EditorGUILayout.BeginHorizontal();
                        {
                            var icon = file.HasLicense
                                ? EditorGUIUtility.IconContent("TestPassed")
                                : EditorGUIUtility.IconContent("TestNormal");
                            GUILayout.Label(icon, GUILayout.Width(20), GUILayout.Height(18));

                            string label = file.RelativePath;
                            if (file.HasLicense)
                            {
                                label += "  [has license]";
                            }
                            EditorGUILayout.LabelField(label);
                        }
                        EditorGUILayout.EndHorizontal();
                    }
                }
                EditorGUILayout.EndScrollView();
            }
            EditorGUILayout.EndVertical();
        }

        // ── Logic ──

        private void ScanFolder()
        {
            scannedFiles.Clear();
            hasScanned = false;
            totalFileCount = 0;
            statusMessage = "";

            if (targetFolder == null)
            {
                statusMessage = "Please assign a target folder first.";
                statusMessageType = MessageType.Warning;
                return;
            }

            string folderPath = AssetDatabase.GetAssetPath(targetFolder);
            string fullPath = Path.GetFullPath(folderPath);

            if (!Directory.Exists(fullPath))
            {
                statusMessage = "Selected asset is not a valid folder.";
                statusMessageType = MessageType.Error;
                return;
            }

            string[] files = Directory.GetFiles(fullPath, "*.cs", SearchOption.AllDirectories);
            totalFileCount = files.Length;

            foreach (string file in files)
            {
                string content = File.ReadAllText(file);
                bool hasLicense = HasLicenseHeader(content);
                string relative = "Assets" + file.Substring(Application.dataPath.Length).Replace('\\', '/');

                scannedFiles.Add(new ScriptFileInfo
                {
                    FullPath = file,
                    RelativePath = relative,
                    HasLicense = hasLicense
                });
            }

            hasScanned = true;
            statusMessage = $"Scan complete: {totalFileCount} files found.";
            statusMessageType = MessageType.Info;
            Repaint();
        }

        private void ApplyLicense(bool replaceExisting)
        {
            var info = LicenseDatabase.Get(selectedLicense);
            string header = info.GenerateHeader(copyrightHolder, copyrightYear);
            int applied = 0;
            int skipped = 0;

            foreach (var file in scannedFiles)
            {
                string content = File.ReadAllText(file.FullPath);

                if (HasLicenseHeader(content))
                {
                    if (!replaceExisting)
                    {
                        skipped++;
                        continue;
                    }
                    content = RemoveLicenseHeader(content);
                }

                string newContent = header + "\n" + content;
                File.WriteAllText(file.FullPath, newContent);
                file.HasLicense = true;
                applied++;
            }

            AssetDatabase.Refresh();
            statusMessage = $"Applied license to {applied} files. Skipped {skipped} files (already had license).";
            statusMessageType = MessageType.Info;
            Repaint();
        }

        private void RemoveAllLicenses()
        {
            int removed = 0;

            foreach (var file in scannedFiles)
            {
                if (!file.HasLicense)
                {
                    continue;
                }

                string content = File.ReadAllText(file.FullPath);
                string cleaned = RemoveLicenseHeader(content);
                File.WriteAllText(file.FullPath, cleaned);
                file.HasLicense = false;
                removed++;
            }

            AssetDatabase.Refresh();
            statusMessage = $"Removed license headers from {removed} files.";
            statusMessageType = MessageType.Info;
            Repaint();
        }

        // ── Helpers ──

        private static bool HasLicenseHeader(string content)
        {
            string trimmed = content.TrimStart();
            if (!trimmed.StartsWith("/*"))
            {
                return false;
            }

            // Check if the block comment contains license-like keywords
            int endIndex = trimmed.IndexOf("*/", StringComparison.Ordinal);
            if (endIndex < 0)
            {
                return false;
            }

            string block = trimmed.Substring(0, endIndex + 2).ToLowerInvariant();
            return block.Contains("copyright")
                || block.Contains("license")
                || block.Contains("permission")
                || block.Contains("warranty")
                || block.Contains("public domain")
                || block.Contains("redistribute");
        }

        private static string RemoveLicenseHeader(string content)
        {
            var match = licenseBlockRegex.Match(content);
            if (!match.Success)
            {
                return content;
            }

            string block = match.Value.ToLowerInvariant();
            bool isLicense = block.Contains("copyright")
                || block.Contains("license")
                || block.Contains("permission")
                || block.Contains("warranty")
                || block.Contains("public domain")
                || block.Contains("redistribute");

            if (!isLicense)
            {
                return content;
            }

            return content.Substring(match.Length);
        }

        private sealed class ScriptFileInfo
        {
            public string FullPath;
            public string RelativePath;
            public bool HasLicense;
        }
    }
}
