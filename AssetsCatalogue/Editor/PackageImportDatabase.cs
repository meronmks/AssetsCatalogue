using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace com.meronmks.assetscatalogue
{
    internal class PackageImportDatabase : ScriptableObject
    {
        private const string DatabaseName = "Assets/com.meronmks.assetscatalogue.db.asset";
        private static PackageImportDatabase instance;

        [SerializeField]
        private List<PackageInfo> packages = new ();
        
        public List<PackageInfo> Packages => packages;

        public static PackageImportDatabase Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = AssetDatabase.LoadAssetAtPath<PackageImportDatabase>(DatabaseName);

                    if (instance == null)
                    {
                        instance = CreateInstance<PackageImportDatabase>();
                        
                        AssetDatabase.CreateAsset(instance, DatabaseName);
                        AssetDatabase.SaveAssets();
                    }
                }
                return instance;
            }
        }

        public void AddOrUpdatePackage(string fileName,params string[] importPath)
        {
            var newPackageInfo = new PackageInfo(fileName, importPath);

            var existingPackage = packages.FirstOrDefault(p => p.packageName == newPackageInfo.packageName);

            if (existingPackage != null)
            {
                RemovePackage(existingPackage.packageName);
            }
            
            packages.Add(newPackageInfo);
            
            packages = packages.OrderByDescending(p => p.importDate).ToList();
            
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }

        public void AddOrUpdatePackage(PackageInfo packageInfo)
        {
            var existingPackage = packages.FirstOrDefault(p => p.packageName == packageInfo.packageName);
            if (existingPackage != null)
            {
                RemovePackage(existingPackage.packageName);
            }
            
            packages.Add(packageInfo);

            packages = packages.OrderByDescending(p => p.importDate).ToList();
            
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }

        public void RemovePackage(string packageName)
        {
            packages.RemoveAll(p => p.packageName == packageName);
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }

        public void ClearAll()
        {
            packages.Clear();
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }
    }
}