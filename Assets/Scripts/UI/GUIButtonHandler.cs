using UnityEngine;
using UnityEngine.SceneManagement;

public class GUIButtonHandler : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject shopUI;

    private bool gameStarted = false;
    private bool gamePaused = false;

    void Start()
    {
        showMainMenu();
    }

    void Update()
    {
        //Prevents pausing before the game starts or while shopping
        if (!gameStarted || shopUI.activeInHierarchy)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gamePaused)
            {
                unpauseGame();
            }
            else if (Time.timeScale != 0f)
            {
                showPauseMenu();
            }
        }
    }

    public void showMainMenu()
    {
        hideAllMenus();

        gameStarted = false;
        gamePaused = false;

        mainMenu.SetActive(true);
        hud.SetActive(false);

        Time.timeScale = 0f;
    }

    public void startGame()
    {
        gameStarted = true;

        unpauseGame();
    }

    public void showPauseMenu()
    {
        hideAllMenus();

        gamePaused = true;

        pauseMenu.SetActive(true);
        hud.SetActive(false);

        Time.timeScale = 0f;
    }

    public void unpauseGame()
    {
        hideAllMenus();

        gamePaused = false;

        hud.SetActive(true);

        Time.timeScale = 1f;
    }

    private void hideAllMenus()
    {
        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void exitGame()
    {
        Application.Quit();
        Debug.Log("Game Closed");
    }

    public void showGameOverMenu()
    {
        hideAllMenus();

        gameStarted = false;
        gamePaused = false;

        gameOverMenu.SetActive(true);
        hud.SetActive(false);
        shopUI.SetActive(false);

        Time.timeScale = 0f;
    }
}