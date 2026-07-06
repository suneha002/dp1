using UnityEngine;
using UnityEngine.SceneManagement;

public class LocationButton : MonoBehaviour
{
    [Header("Scene Name")]
    public string sceneToLoad;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}