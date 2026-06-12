using System.IO;
using SFB;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class FilePicker : MonoBehaviour
{
    public TextMeshProUGUI textMeshPro;
    public Button startButton;

    private void Start()
    {
        startButton.interactable = false;
    }
    public void StartGame()
    {
            SceneManager.LoadScene("MainScene");       
    }
    
    public void PickFile()
    {
        string[] paths = StandaloneFileBrowser.OpenFilePanel("Open File", "", "json", false);
        if (paths.Length == 0)
            return;

        string sourcePath = paths[0];
        string jsonContent = File.ReadAllText(sourcePath);
        string targetPath = Path.Combine(Application.persistentDataPath, "floorplan.json");
        
        File.WriteAllText(targetPath, jsonContent);
        
        textMeshPro.text = Path.GetFileName(sourcePath);
        startButton.interactable = true;
        Debug.Log("Floorplan gespeichert unter: " + targetPath);
    }
}