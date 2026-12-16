using UnityEngine;
public class GameManager : MonoBehaviour

{
    public enum GameState { None, Start, Playing, Win, Lose }
    public GameState state = GameState.Start;

    public static GameManager Instance;
    public DialogSystemUI dialogSystemUI;
    public GameObject mainMenu;
    public GameObject optionsMenu;
    public GameObject gameUI;
    public GameObject winScreen;
    public GameObject loseScreen;

    void Start()
    {
        UpdateGameState();
    }

    public void SetGameState(GameState newState)
    {
        state = newState;
        UpdateGameState();
    }

    void UpdateGameState()
    {
        if (mainMenu != null)
            mainMenu.SetActive(state == GameState.Start);

        if (optionsMenu != null)
            optionsMenu.SetActive(false);

        if (gameUI != null)
            gameUI.SetActive(state == GameState.Playing);

        if (winScreen != null)
            winScreen.SetActive(state == GameState.Win);

        if (loseScreen != null)
            loseScreen.SetActive(state == GameState.Lose);
    }

    //  botones
    public void StartGame()
    {
        SetGameState(GameState.Playing);
    }
    public void OpenMenu()
    {
        SetGameState(GameState.Start);
    }
    public void WinGame()
    {
        SetGameState(GameState.Win);
    }
    public void LoseGame()
    {
        SetGameState(GameState.Lose);
    }
}