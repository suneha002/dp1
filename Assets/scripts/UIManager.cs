using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject endPanel;

    public void StartGame()
    {
        startPanel.SetActive(false);

        SongManager.Instance.BeginSong();
    }

    public void ShowEndMenu()
    {
        endPanel.SetActive(true);
    }
}