using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace com.meronmks.assetscatalogue
{
    [Serializable]
    internal class PackageInfo
    {
        public string packageName;
        public string displayName;
        public string version;
        public string importPath;
        public string importDate;
        public string originalFileName;

        public PackageInfo(string fileName, params string[] path)
        {
            originalFileName = fileName;
            importPath = GetCommonSegmentPath(path);
            importDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            ExtractInfo(fileName);
        }

        public PackageInfo(string fileName, string path, string manualPackageName, string manualVersion)
        {
            originalFileName = fileName;
            importPath = GetCommonSegmentPath(path);
            importDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            packageName = manualPackageName;
            displayName = manualPackageName;
            version = manualVersion;
        }

        private void ExtractInfo(string fileName)
        {
            // 場合によってはバージョン表記末尾の .0 が拡張子として認識されてしまうので指定
            // そもそも既に拡張子は省かれてくるはずだが一応念のため
            string nameWithoutExtension = RemoveSpecificExtension(fileName, ".unitypackage");
            
            string[] versionPatterns = new[]
            {
                @"v(?:er)?(\d+\.\d+\.\d+(?:\.\d+)?)$", // v1.0.0, ver1.0.0, v1.0.0.0, ver1.0.0.0
                @"\d+\.\d+\.\d+\.\d+$", // 1.0.0.0
                @"v(?:er)?(\d+_\d+_\d+(?:_\d+)?)$", // v1_0_0, ver1_0_0, v1_0_0_0, ver1_0_0_0
                @"\d+_\d+_\d+(?:_\d+)?$", // 1_0_0, 1_0_0_0
                @"(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-((?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*)(?:\.(?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*))*))?(?:\+([0-9a-zA-Z-]+(?:\.[0-9a-zA-Z-]+)*))?$", // SemVer 2.0.0
                @"(\d{2}|\d{4}).(\d{1}|\d{2})(\.(\d{1}|\d{2})?((\.|\-|_)?)[a-zA-Z0-9].*)$", // カレンダーバージョニング
                @"v(?:er)?\.?\d+\.\d+$", // v1.0, ver1.01
                @"\d+\.\d+$", // 1.0, 1.01
                @"v(?:er)?_\d+_\d+",
                @"(\d{6,8})$", // 日付形式（YYYYMMDD, YYMMDD）
                @"\d+r$", // 数字+r が末尾
            };

            Match versionMatch = null;
            foreach (var pattern in versionPatterns)
            {
                versionMatch = Regex.Match(nameWithoutExtension, pattern, RegexOptions.IgnoreCase);
                if (versionMatch.Success)
                    break;
            }

            if (versionMatch != null && versionMatch.Success)
            {
                version = versionMatch.Groups[0].Value;
                packageName = nameWithoutExtension.Substring(0, versionMatch.Index);
            }
            else
            {
                version = "Unknown";
                packageName = nameWithoutExtension;
            }

            char[] trimChars = { ' ', '-', '_', '　', 'v' };
            packageName = packageName.TrimEnd(trimChars);

            version = version.Replace("ver", "");
            version = version.TrimStart(trimChars);

            displayName = packageName;
        }

        private string GetCommonSegmentPath(params string[] assetPaths)
        {
            if (assetPaths == null || assetPaths.Length == 0) return "";

            if (assetPaths.Length == 1) return assetPaths[0];

            var pathSegments = assetPaths.Select(p => p.Replace("\\", "/").Split("/")).ToArray();

            var commonSegments = new List<string>();
            var minLength = pathSegments.Min(s => s.Length);

            for (int i = 0; i < minLength; i++)
            {
                var segment = pathSegments[0][i];
                if (pathSegments.All(s => s[i] == segment))
                {
                    commonSegments.Add(segment);
                }
                else
                {
                    break;
                }
            }

            return string.Join("/", commonSegments);
        }
        
        private string RemoveSpecificExtension(string fileName, string extension)
        {
            if (fileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            {
                return fileName.Remove(fileName.Length - extension.Length);
            }
            
            return fileName;
        }
    }
}