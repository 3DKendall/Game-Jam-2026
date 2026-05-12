using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Canvases")]
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject optionsMenuCanvas;
    [SerializeField] private GameObject selectMaskCanvas;

    [Header("Character Pages")]
    [SerializeField] private GameObject plutoPage;
    [SerializeField] private GameObject dianaPage;

    [Header("First Selected Buttons")]
    [SerializeField] private GameObject mainMenuFirstButton;
    [SerializeField] private GameObject optionsMenuFirstButton;
    [SerializeField] private GameObject selectMaskFirstButton;

    [Header("Character Page First Buttons")]
    [SerializeField] private GameObject plutoFirstButton;
    [SerializeField] private GameObject dianaFirstButton;

    [Header("Confirm Button")]
    [SerializeField] private Button confirmButton;

    private string selectedMask = ""; // "Pluto" or "Diana"

    private void Start()
    {
        OpenMainMenu();
        confirmButton.interactable = false;

        plutoPage.SetActive(false);
        dianaPage.SetActive(false);
    }

    // ---------------------------------------------------------
    // CANVAS MANAGEMENT
    // ---------------------------------------------------------

    private void OpenMainMenu()
    {
        mainMenuCanvas.SetActive(true);
        optionsMenuCanvas.SetActive(false);
        selectMaskCanvas.SetActive(false);

        plutoPage.SetActive(false);
        dianaPage.SetActive(false);

        EventSystem.current.SetSelectedGameObject(mainMenuFirstButton);
    }

    private void OpenOptionsMenu()
    {
        mainMenuCanvas.SetActive(false);
        optionsMenuCanvas.SetActive(true);
        selectMaskCanvas.SetActive(false);

        plutoPage.SetActive(false);
        dianaPage.SetActive(false);

        EventSystem.current.SetSelectedGameObject(optionsMenuFirstButton);
    }

    private void OpenSelectMaskMenu()
    {
        mainMenuCanvas.SetActive(false);
        optionsMenuCanvas.SetActive(false);
        selectMaskCanvas.SetActive(true);

        plutoPage.SetActive(false);
        dianaPage.SetActive(false);

        selectedMask = "";
        confirmButton.interactable = false;

        EventSystem.current.SetSelectedGameObject(selectMaskFirstButton);
    }

    // ---------------------------------------------------------
    // BUTTON ACTIONS
    // ---------------------------------------------------------

    public void OnPlayGamePressed()
    {
        OpenSelectMaskMenu();
    }

    public void OnOptionsPressed()
    {
        OpenOptionsMenu();
    }

    public void OnExitPressed()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnOptionsBackPressed()
    {
        OpenMainMenu();
    }

    public void OnMaskSelectBackPressed()
    {
        OpenMainMenu();
    }

    // ---------------------------------------------------------
    // CHARACTER SELECTION (Pluto / Diana)
    // ---------------------------------------------------------

    public void OnPlutoPressed()
    {
        selectedMask = "Pluto";

        plutoPage.SetActive(true);
        dianaPage.SetActive(false);

        confirmButton.interactable = true;

        // Fix controller navigation
        EventSystem.current.SetSelectedGameObject(plutoFirstButton);
    }

    public void OnDianaPressed()
    {
        selectedMask = "Diana";

        plutoPage.SetActive(false);
        dianaPage.SetActive(true);

        confirmButton.interactable = true;

        // Fix controller navigation
        EventSystem.current.SetSelectedGameObject(dianaFirstButton);
    }

    // ---------------------------------------------------------
    // CONFIRM
    // ---------------------------------------------------------

    public void OnMaskConfirmed()
    {
        if (selectedMask == "")
            return;

        SceneManager.LoadScene(1);
    }
}