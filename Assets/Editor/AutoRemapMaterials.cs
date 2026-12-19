using UnityEditor;
using UnityEngine;

public class AutoRemapMaterials
{
    [MenuItem("Tools/Remap Material Semua FBX Terpilih")]
    static void RemapSelectedFBX()
    {
        foreach (Object obj in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;

            if (importer != null)
            {
                importer.SearchAndRemapMaterials(
                    ModelImporterMaterialName.BasedOnMaterialName,
                    ModelImporterMaterialSearch.Everywhere
                );
                importer.SaveAndReimport();
            }
        }
        Debug.Log("Selesai remap material untuk semua FBX terpilih!");
    }
}