using System.Linq;
using UnityEditor;
using UnityEngine;

namespace com.meronmks.assetscatalogue
{
    internal class AssetsCatalogueWindow : EditorWindow
    {
        private Vector2 scrollPosition;
        private string searchText = "";

        [MenuItem("Tools/AssetsCatalogue")]
        public static void ShowWindow()
        {
            var window = GetWindow<AssetsCatalogueWindow>("AssetsCatalogue");
            window.minSize = new Vector2(400, 300);
            window.Show();
        }

        private void OnGUI()
        {
            DrawToolbar();
            DrawSearchBar();

            EditorGUILayout.Space(5);
            DrawPackageList();
        }

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.FlexibleSpace();

                if (GUILayout.Button("ClearAll", EditorStyles.toolbarButton))
                {
                    PackageImportDatabase.Instance.ClearAll();
                    Repaint();
                }
            }
        }

        private void DrawSearchBar()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                string newSearchText = EditorGUILayout.TextField(searchText, EditorStyles.toolbarSearchField);

                if (newSearchText != searchText)
                {
                    searchText = newSearchText;
                    Repaint();
                }

                if (!string.IsNullOrEmpty(searchText))
                {
                    if (GUILayout.Button("x", GUILayout.Width(20)))
                    {
                        searchText = "";
                        GUI.FocusControl(null);
                        Repaint();
                    }
                }
            }
        }

        private void DrawPackageList()
        {
            var database = PackageImportDatabase.Instance;
            var packages = database.Packages;

            if (packages == null || packages.Count == 0)
            {
                EditorGUILayout.HelpBox("Package Not Found", MessageType.Info);
                return;
            }

            var filteredPackages = packages;

            if (!string.IsNullOrEmpty(searchText))
            {
                filteredPackages = packages.Where(p =>
                    p.packageName.ToLower().Contains(searchText.ToLower()) ||
                    (!string.IsNullOrEmpty(p.displayName) && p.displayName.ToLower().Contains(searchText.ToLower())) ||
                    (!string.IsNullOrEmpty(p.version) && p.version.ToLower().Contains(searchText.ToLower())) ||
                    (!string.IsNullOrEmpty(p.importPath) && p.importPath.ToLower().Contains(searchText.ToLower()))
                ).ToList();
            }

            if (!string.IsNullOrEmpty(searchText))
            {
                EditorGUILayout.LabelField($"Result: {filteredPackages.Count}", EditorStyles.miniLabel);
                EditorGUILayout.Space(3);
            }

            using (var scroll = new EditorGUILayout.ScrollViewScope(scrollPosition))
            {
                scrollPosition = scroll.scrollPosition;

                foreach (var package in filteredPackages)
                {
                    DrawPackageItem(package);
                }
            }
        }

        private void DrawPackageItem(PackageInfo package)
        {
            using (new EditorGUILayout.VerticalScope())
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(package.displayName, EditorStyles.boldLabel);
                    EditorGUILayout.LabelField(package.packageName, EditorStyles.miniLabel);
                    GUILayout.FlexibleSpace();
                    EditorGUILayout.LabelField($"version {package.version}", EditorStyles.miniLabel);
                }

                EditorGUILayout.LabelField($"パス： {package.importPath}", EditorStyles.miniLabel);

                EditorGUILayout.LabelField($"インポート日時: {package.importDate}", EditorStyles.miniLabel);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("フォルダを選択", GUILayout.Width(120)))
                    {
                        SelectFolderInProject(package.importPath);
                        Repaint();
                    }

                    if (GUILayout.Button("Edit", GUILayout.Width(60)))
                    {
                        PackageEditWindow.ShowWindow(package);
                    }

                    if (GUILayout.Button("Delete", GUILayout.Width(60)))
                    {
                        if (EditorUtility.DisplayDialog("Warning", $"{package.packageName} is Delete?", "OK",
                                "Cancel"))
                        {
                            PackageImportDatabase.Instance.RemovePackage(package.packageName);
                            Repaint();
                        }
                    }
                }
            }
        }

        private void SelectFolderInProject(string path)
        {
            var loadedAsset = AssetDatabase.LoadAssetAtPath<Object>(path);

            if (loadedAsset != null)
            {
                Selection.activeObject = loadedAsset;
                EditorGUIUtility.PingObject(loadedAsset);
            }
            else
            {
                Debug.LogError($"Asset not found: {path}");
            }
        }
    }
}