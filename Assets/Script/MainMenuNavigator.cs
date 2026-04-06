using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuNavigator : MonoBehaviour
{
    [SerializeField] private GameObject _authorsPanel;
    [SerializeField] private int _gameSceneIndex = 1;

    public void StartGame()
    {
        SceneManager.LoadScene(_gameSceneIndex);
    }

    public void ShowAuthors()
    {
        if (_authorsPanel != null)
        {
            _authorsPanel.SetActive(true);
        }
    }

    public void CloseAuthors()
    {
        if (_authorsPanel != null)
        {
            _authorsPanel.SetActive(false);
        }
    }

    public void ExitGame()
    {
        Debug.Log("Exit Button Pressed");
        Application.Quit();
    }
}