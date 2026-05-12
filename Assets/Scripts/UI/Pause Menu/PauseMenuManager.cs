using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Menu Canvases")]
    [SerializeField] private GameObject pauseMenuCanvas;
    [SerializeField] private GameObject optionsMenuCanvas;

    [Header("First Selected Buttons")]
    [SerializeField] private GameObject pauseMenuFirstButton;
    [SerializeField] private GameObject optionsMenuFirstButton;

    [Header("Player Scripts To Disable")]
    [SerializeField] private MonoBehaviour[] playerScripts;

    private bool isPaused;

    private void Start()
    {
        pauseMenuCanvas.SetActive(false);
        optionsMenuCanvas.SetActive(false);

        //Lock Cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (InputManager.instance.MenuOpenCloseInput)
        {
            if (!isPaused)
                Pause();
            else
                Resume();
        }
    }

    #region Pause Logic

    private void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;

        foreach (var script in playerScripts)
        {
            if (script != null)
                script.enabled = false;
        }

        OpenPauseMenu();
    }

    private void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;

        foreach (var script in playerScripts)
        {
            if (script != null)
                script.enabled = true;
        }

        CloseAllMenus();

        //Lock Cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
    }

    #endregion

    #region Canvas Management

    private void OpenPauseMenu()
    {
        pauseMenuCanvas.SetActive(true);
        optionsMenuCanvas.SetActive(false);
        EventSystem.current.SetSelectedGameObject(pauseMenuFirstButton);

        //Lock Cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OpenOptionsMenu()
    {
        pauseMenuCanvas.SetActive(false);
        optionsMenuCanvas.SetActive(true);
        EventSystem.current.SetSelectedGameObject(optionsMenuFirstButton);
    }

    private void CloseAllMenus()
    {
        pauseMenuCanvas.SetActive(false);
        optionsMenuCanvas.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    #endregion

    #region Button Actions

    public void OnResumePressed()
    {
        Resume();
    }

    public void OnOptionsPressed()
    {
        OpenOptionsMenu();
    }

    public void OnExitToMainMenuPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void OnOptionsBackPressed()
    {
        OpenPauseMenu();
    }

    #endregion
}
