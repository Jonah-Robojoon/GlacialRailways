using Newtonsoft.Json;
using System.IO;
using UnityEngine;
public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SaveSection<T>(string saveFolder, string sectionName, T data)
    {
        UnityEngine.Debug.Log($"Saving section: {sectionName} in folder: {saveFolder}");
        string dir = Path.Combine(Application.persistentDataPath, saveFolder);
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, sectionName + ".json");
        File.WriteAllText(path, JsonConvert.SerializeObject(data, Formatting.Indented));
    }

    public T LoadSection<T>(string saveFolder, string sectionName)
    {
        string path = Path.Combine(Application.persistentDataPath, saveFolder, sectionName + ".json");
        if (File.Exists(path))
            return JsonConvert.DeserializeObject<T>(File.ReadAllText(path));
        return default;
    }

}
