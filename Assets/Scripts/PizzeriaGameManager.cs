using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PizzeriaGameManager : MonoBehaviour
{
    public static PizzeriaGameManager Instance { get; private set; }

    [System.Serializable]
    public class Order
    {
        public string customerName;
        public List<string> ingredients = new List<string>();
        public float timeLimit = 45f;
    }

    [Header("Configuración")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private int basePointsPerOrder = 100;
    [SerializeField] private int pointsPerSecondLeft = 5;
    [SerializeField] private List<Order> orderPool = new List<Order>();

    [Header("Eventos (conéctalos a tu UI en el Inspector)")]
    public UnityEvent<int> onScoreChanged;
    public UnityEvent<int> onLivesChanged;
    public UnityEvent<Order> onNewOrder;
    public UnityEvent<float> onTimeChanged;
    public UnityEvent onWrongIngredient;
    public UnityEvent onOrderCompleted;
    public UnityEvent<int> onGameOver;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public bool IsPlaying { get; private set; }

    private Order currentOrder;
    private int nextIngredientIndex;
    private float timeLeft;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start() => StartGame();

    public void StartGame()
    {
        Score = 0;
        Lives = maxLives;
        IsPlaying = true;
        onScoreChanged?.Invoke(Score);
        onLivesChanged?.Invoke(Lives);
        NextOrder();
    }

    private void Update()
    {
        if (!IsPlaying || currentOrder == null) return;

        timeLeft -= Time.deltaTime;
        onTimeChanged?.Invoke(Mathf.Max(0f, timeLeft));

        if (timeLeft <= 0f)
        {
            LoseLife();
            if (IsPlaying) NextOrder();
        }
    }

    private void NextOrder()
    {
        if (orderPool.Count == 0)
        {
            Debug.LogWarning("PizzeriaGameManager: no hay comandas en orderPool.");
            return;
        }

        currentOrder = orderPool[Random.Range(0, orderPool.Count)];
        nextIngredientIndex = 0;
        timeLeft = currentOrder.timeLimit;
        onNewOrder?.Invoke(currentOrder);
        Debug.Log("Nueva comanda de " + currentOrder.customerName);
    }

    public void SubmitIngredient(string ingredientName)
    {
        if (!IsPlaying || currentOrder == null) return;

        if (ingredientName == currentOrder.ingredients[nextIngredientIndex])
        {
            nextIngredientIndex++;
            if (nextIngredientIndex >= currentOrder.ingredients.Count)
                CompleteOrder();
        }
        else
        {
            onWrongIngredient?.Invoke();
            LoseLife();
        }
    }

    private void CompleteOrder()
    {
        Score += basePointsPerOrder + Mathf.CeilToInt(timeLeft) * pointsPerSecondLeft;
        onScoreChanged?.Invoke(Score);
        onOrderCompleted?.Invoke();
        Debug.Log("¡Comanda completada! Puntos: " + Score);
        NextOrder();
    }

    private void LoseLife()
    {
        Lives--;
        onLivesChanged?.Invoke(Lives);
        Debug.Log("Vida perdida. Vidas: " + Lives);

        if (Lives <= 0)
        {
            IsPlaying = false;
            onGameOver?.Invoke(Score);
            Debug.Log("GAME OVER. Puntuación final: " + Score);
        }
    }
}