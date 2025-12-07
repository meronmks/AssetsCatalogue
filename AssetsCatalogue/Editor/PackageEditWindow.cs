using UnityEditor;
using UnityEngine;

namespace com.meronmks.assetscatalogue
{
    internal class PackageEditWindow : EditorWindow
    {
       private PackageInfo packageInfo;

       public static void ShowWindow(PackageInfo package)
       {
           var window = GetWindow<PackageEditWindow>(true, "Edit Package", true);
           window.packageInfo = package;
           window.minSize = new Vector2(450, 250);
           window.ShowUtility();
       }

       private void OnGUI()
       {
           EditorGUILayout.Space(10);
           EditorGUILayout.LabelField("Package Info Edit", EditorStyles.boldLabel);
           EditorGUILayout.Space(10);
           
           EditorGUILayout.LabelField("Package Name:");
           packageInfo.packageName = EditorGUILayout.TextField(packageInfo.packageName);
           EditorGUILayout.Space(5);
           EditorGUILayout.LabelField("Display Name:");
           packageInfo.displayName = EditorGUILayout.TextField(packageInfo.displayName);
           EditorGUILayout.Space(5);
           EditorGUILayout.LabelField("Version:");
           packageInfo.version = EditorGUILayout.TextField(packageInfo.version);
           EditorGUILayout.Space(10);
           using (new EditorGUILayout.HorizontalScope())
           {
               if (GUILayout.Button("Save", GUILayout.Width(100)))
               {
                   if (string.IsNullOrEmpty(packageInfo.packageName))
                   {
                       EditorUtility.DisplayDialog("Error","Package Name is empty.", "OK");
                       return;
                   }
                   PackageImportDatabase.Instance.AddOrUpdatePackage(packageInfo);
                   Close();
               }
           }
       }
    }
}