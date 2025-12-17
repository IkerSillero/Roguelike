using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public BoardManager BoardManager;
    public PlayerController PlayerController;
    public UIDocument UIDoc;

    private Label m_FoodLabel;
    private VisualElement m_GameOverPanel;
    private Label m_GameOverMessage;

    public TurnManager TurnManager { get; private set; }
    private int m_FoodAmount;
    private int m_CurrentLevel;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        // 1. Referencias que SOLO se buscan una vez al abrir el juego
        TurnManager = new TurnManager();
        TurnManager.OnTick += OnTurnHappen;

        m_FoodLabel = UIDoc.rootVisualElement.Q<Label>("FoodLabel");
        m_GameOverPanel = UIDoc.rootVisualElement.Q<VisualElement>("GameOverPanel");
        m_GameOverMessage = m_GameOverPanel.Q<Label>("GameOverMessage");

        // 2. Iniciamos el juego por primera vez
        StartNewGame();
    }

    public void StartNewGame()
    {
        // Reseteamos UI y estado
        m_GameOverPanel.style.visibility = Visibility.Hidden;
        m_CurrentLevel = 1;
        m_FoodAmount = 100; // O el valor que prefieras para empezar
        m_FoodLabel.text = "Food : " + m_FoodAmount;

        // Limpiamos y creamos el tablero
        BoardManager.Clean();
        BoardManager.Init();

        // Reseteamos al jugador (importante llamar a Init antes de Spawn)
        PlayerController.Init(); 
        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
    }

    public void NewLevel()
    {
        m_CurrentLevel++;
        BoardManager.Clean();
        BoardManager.Init();
        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
    }

    public void ChangeFood(int amount)
    {
        m_FoodAmount += amount;
        m_FoodLabel.text = "Food : " + m_FoodAmount;

        if (m_FoodAmount <= 0)
        {
            PlayerController.GameOver(); // Avisamos al jugador que se bloquee
            m_GameOverPanel.style.visibility = Visibility.Visible;
            m_GameOverMessage.text = "GAME OVER\n\nSobreviviste " + m_CurrentLevel + " niveles\n\nPresiona ENTER para reintentar";
        }
    }

    void OnTurnHappen() => ChangeFood(-1);
}