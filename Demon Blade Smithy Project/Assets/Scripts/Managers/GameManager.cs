using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Combat, Rest, Crafting }
    public GameState CurrentState { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ChangeState(GameState.Combat);
    }

    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        Debug.Log($"Game State changed to: {newState}");
        
        switch (newState)
        {
            case GameState.Combat:
                // Start combat logic
                break;
            case GameState.Rest:
                // Start rest logic (HP regen)
                break;
            case GameState.Crafting:
                // Crafting UI opened or active
                break;
        }
    }
}
