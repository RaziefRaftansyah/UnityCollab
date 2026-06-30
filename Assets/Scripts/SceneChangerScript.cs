using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class SceneChangeScript : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Exact name of the scene to load (must be added in File > Build Settings)")]
    public string sceneToLoad;

    [Header("Filtering")]
    [Tooltip("Only objects with this tag will trigger the scene change. Leave empty to allow any object.")]
    public string requiredTag = "Player";

    [Header("Optional Delay")]
    public float delay = 0f;

    private bool hasTriggered = false;

    void Reset()
    {
        // Auto-set the collider to trigger mode when the script is first added
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        // Check tag filter (skip check if requiredTag is left blank)
        if (!string.IsNullOrEmpty(requiredTag) && !other.CompareTag(requiredTag))
            return;

        hasTriggered = true;

        if (delay > 0f)
            Invoke(nameof(LoadScene), delay);
        else
            LoadScene();
    }

    void LoadScene()
    {
        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogError("SceneChangeTrigger: No scene name set in the Inspector!");
            return;
        }

        SceneManager.LoadScene(sceneToLoad);
    }
}