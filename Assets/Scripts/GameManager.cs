using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] UIDocument uiDocument;

    Label scoreLabel;
    Label winLabel;

    int score;
    int remainingObstacles;
    bool gameWon;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (uiDocument == null)
            uiDocument = FindAnyObjectByType<UIDocument>();

        if (uiDocument != null)
        {
            VisualElement root =
                uiDocument.rootVisualElement;

            scoreLabel = root.Q<Label>("ScoreLabel");
            winLabel = root.Q<Label>("WinLabel");

            if (winLabel != null)
                winLabel.style.display = DisplayStyle.None;
        }

        remainingObstacles =
            FindObjectsByType<Obstacle>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None
            ).Length;

        UpdateScore();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScore();
    }

    public void ObstacleDestroyed()
    {
        remainingObstacles--;

        if (remainingObstacles <= 0)
            WinGame();
    }

    void UpdateScore()
    {
        if (scoreLabel != null)
            scoreLabel.text = "Score: " + score;
    }

    void WinGame()
    {
        if (gameWon)
            return;

        gameWon = true;

        if (winLabel != null)
        {
            winLabel.text = "YOU WIN!";
            winLabel.style.display = DisplayStyle.Flex;
        }

        Debug.Log("YOU WIN!");
    }
}