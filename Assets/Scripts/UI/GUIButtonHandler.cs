using UnityEngine;
using UnityEngine.SceneManagement;

public class GUIButtonHandler : MonoBehaviour
{
    [Header("Menus")]
    public GameObject menu;
    public GameObject shopUI;

    [Header("GUI Buttons")]
    public GameObject playAgain;

    void Start()
    {
        hideMenu();
    }

    void Update()
    {
        //Prevents the menu from appearing while shopping
        if (Time.timeScale == 0f && !shopUI.activeSelf)
        {
            showMenu();
        }
        else
        {
            hideMenu();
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
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}