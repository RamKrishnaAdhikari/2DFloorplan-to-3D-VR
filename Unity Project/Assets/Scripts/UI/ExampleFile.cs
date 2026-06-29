using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExampleFile : MonoBehaviour
{
    public TextMeshProUGUI text;

    // Example 1 button: bundled German apartment (Resources/floorplan.json)
    public void LoadExample1()
    {
        LoadExample("floorplan");
    }

    // Example 2 button: bundled Finnish apartment (Resources/floorplan2.json)
    public void LoadExample2()
    {
        LoadExample("floorplan2");
    }

    private void LoadExample(string resourceName)
    {
        TextAsset jsonAsset = Resources.Load<TextAsset>(resourceName);
        if (jsonAsset == null)
        {
            text.text = "Beispiel nicht gefunden: " + resourceName;
            Debug.LogError("Beispiel-Floorplan nicht in Resources gefunden: " + resourceName);
            return;
        }

        string targetPath = Path.Combine(Application.persistentDataPath, "floorplan.json");
        File.WriteAllText(targetPath, jsonAsset.text);

        Debug.Log("Beispiel-Floorplan gespeichert unter: " + targetPath);
        SceneManager.LoadScene("MainScene");
    }
}
