using UnityEngine;
using UnityEngine.SceneManagement;

public class GUIButtonHandler : MonoBehaviour
{
    [Header("Menus")]
    public GameObject menu;

    [Header("GUI Buttons")]
    public GameObject playAgain;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hideMenu();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f)
        {
            showMenu();
        }
    }

    public void showMenu()
    {
        menu.SetActive(true);
    }

    public void hideMenu()
    {
        menu.SetActive(false);
    }

    public void loadGame()
    {
        hideMenu();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }
}
