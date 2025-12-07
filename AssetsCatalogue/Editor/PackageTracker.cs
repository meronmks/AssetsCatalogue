using System;
using UnityEditor;
using UnityEngine;

namespace com.meronmks.assetscatalogue
{
    internal class PackageTracker : AssetPostprocessor
    {
        private static string[] importedAssets;
        
        [InitializeOnLoadMethod]
        internal static void Init()
        {
            AssetDatabase.importPackageCompleted -= OnImportPackageCompleted;
            AssetDatabase.importPackageCompleted += OnImportPackageCompleted;
        }

        private static void OnImportPackageCompleted(string packageName)
        {
            if (importedAssets == null || importedAssets.Length == 0) return;
            
            PackageImportDatabase.Instance.AddOrUpdatePackage(packageName, importedAssets);
        }

        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            PackageTracker.importedAssets = importedAssets;
        }
    }
}