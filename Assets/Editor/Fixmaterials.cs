using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class FixMaterials : MonoBehaviour
{
    [MenuItem("Tools/1 - Convert All Materials to URP")]
    static void FixAllMaterials()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");
        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;
            if (mat.shader.name.Contains("Standard") ||
                mat.shader.name.Contains("Legacy") ||
                mat.shader.name.Contains("Built-in") ||
                mat.shader.name.Contains("Default"))
            {
                Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
                if (urpShader != null)
                {
                    mat.shader = urpShader;
                    count++;
                }
            }
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"Done! {count} materials converted to URP.");
    }

    [MenuItem("Tools/2 - Match Textures By Name")]
    static void MatchTexturesByName()
    {
        string[] texGuids = AssetDatabase.FindAssets("t:Texture2D");
        var texDict = new Dictionary<string, Texture2D>();
        foreach (string texGuid in texGuids)
        {
            string texPath = AssetDatabase.GUIDToAssetPath(texGuid);
            string texName = Path.GetFileNameWithoutExtension(texPath).ToLower();
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null && !texDict.ContainsKey(texName))
                texDict[texName] = tex;
        }

        string[] matGuids = AssetDatabase.FindAssets("t:Material");
        int count = 0;
        foreach (string matGuid in matGuids)
        {
            string matPath = AssetDatabase.GUIDToAssetPath(matGuid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) continue;
            string matName = mat.name.ToLower();
            if (texDict.ContainsKey(matName))
            {
                mat.SetTexture("_BaseMap", texDict[matName]);
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Done! {count} textures assigned.");
    }
}