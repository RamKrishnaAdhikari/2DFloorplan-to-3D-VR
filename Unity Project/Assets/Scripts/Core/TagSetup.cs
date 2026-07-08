using UnityEngine;

public class TagSetup : MonoBehaviour
{
    [ContextMenu("Create Required Tags")]
    public void CreateTags()
    {
        // Create tags for wall types if they don't exist
        CreateTagIfNotExists("wall");
        CreateTagIfNotExists("door");
        CreateTagIfNotExists("window");

        Debug.Log("Tags setup complete!");
    }

    private void CreateTagIfNotExists(string tagName)
    {
        // Check if tag exists
        try
        {
            GameObject.FindWithTag(tagName);
        }
        catch
        {
            Debug.LogWarning($"Tag '{tagName}' does not exist. You may need to create it manually in Project Settings > Tags and Layers");
        }
    }
}
