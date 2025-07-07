using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;

public class AddressablesKeyCleaner
{
    [MenuItem("Ninja/Clean Addressable Keys")]
    public static void CleanKeys()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            UnityEngine.Debug.LogError("AddressableAssetSettings not found!");
            return;
        }

        foreach (var group in settings.groups)
        {
            foreach (var entry in group.entries)
            {
                string path = AssetDatabase.GUIDToAssetPath(entry.guid);
                string fileName = Path.GetFileNameWithoutExtension(path);

                if (entry.address != fileName)
                {
                    UnityEngine.Debug.Log($"Key changed: {entry.address} -> {fileName}");
                    entry.SetAddress(fileName);
                }
            }
        }

        AssetDatabase.SaveAssets();
        UnityEngine.Debug.Log("✅ Addressable keys cleaned!");
    }
}
