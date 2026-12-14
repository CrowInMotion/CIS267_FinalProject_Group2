using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GUIButtonHandler : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject shopUI;

    [Header("Game Over Settings")]
    [SerializeField] private TMP_Text gameOverTitle;

    private int totalEnemies;
    private int remainingEnemies;

    private bool gameStarted = false;
    private bool gamePaused = false;

    void Start()
    {
        //Counts all enemies in the scene
        totalEnemies = FindObjectsByType<EnemyController>().Length;

        remainingEnemies = totalEnemies;

        Debug.Log("Total Enemies: " + totalEnemies);

        showMainMenu();
    }

    void Update()
    {
        //Prevents pausing before the game starts or while shopping
        if (!gameStarted || shopUI.activeInHierarchy)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.P))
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

    public void showGameOverMenu(bool victory = false)
    {
        hideAllMenus();

        gameStarted = false;
        gamePaused = false;

        //Determines the game over title
        if (victory)
        {
            gameOverTitle.text = "VICTORY";
        }
        else
        {
            gameOverTitle.text = "YOU DIED";
        }

        gameOverMenu.SetActive(true);
        hud.SetActive(false);
        shopUI.SetActive(false);

        Time.timeScale = 0f;
    }

    public void enemyDefeated()
    {
        if (!gameStarted || remainingEnemies <= 0)
        {
            return;
        }

        remainingEnemies--;

        Debug.Log("Remaining Enemies: " + remainingEnemies);

        //Ends the game when all enemies are defeated
        if (remainingEnemies == 0)
        {
            showGameOverMenu(true);
        }
    }
}