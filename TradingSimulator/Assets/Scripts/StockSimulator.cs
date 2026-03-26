using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Drives the fake stock price using Geometric Brownian Motion with
/// regime switching (calm <-> chaos) and mean reversion.
/// Attach this to an empty GameObject in the scene.
/// </summary>
public class StockSimulator : MonoBehaviour
{
    [Header("Stock Identity")]
    public string tickerSymbol = "VLTX";
    public string companyName  = "Voltex Industries";

    [Header("Price Settings")]
    public float startingPrice = 100f;
    public float fairValue     = 100f;   // price mean-reverts toward this

    [Header("Tick Settings")]
    [Tooltip("Seconds between each price update")]
    public float tickInterval  = 1f;

    [Tooltip("If false, stock won't move until StartSimulation() is called")]
    public bool autoStart = false;

    [Header("Calm Regime")]
    public float calmVolatility = 0.012f;
    public float calmDrift      = 0.0004f;

    [Header("Chaos Regime")]
    public float chaosVolatility = 0.065f;
    public float chaosDrift      = -0.001f;

    [Header("Regime Switching")]
    [Tooltip("Probability per tick of switching between calm and chaos")]
    public float regimeSwitchChance = 0.005f;

    [Header("Chart History")]
    [Tooltip("How many price points to keep for the chart")]
    public int historyLength = 80;

    // --- Runtime State (read by UI) ---
    public float  CurrentPrice    { get; private set; }
    public float  PreviousPrice   { get; private set; }
    public float  OpenPrice       { get; private set; }   // price at session start
    public bool   IsChaosRegime   { get; private set; }
    public string RegimeLabel     => IsChaosRegime ? "VOLATILE" : "STABLE";

    public float ChangeAmount  => CurrentPrice - OpenPrice;
    public float ChangePercent => (OpenPrice > 0f) ? (ChangeAmount / OpenPrice) * 100f : 0f;

    public IReadOnlyList<float> PriceHistory => _history;

    // Fired every tick so UI can refresh without polling
    public UnityEvent OnPriceUpdated = new UnityEvent();

    // --- Private ---
    private List<float> _history     = new List<float>();
    private float        _momentum   = 0f;
    private float        _timer      = 0f;
    private float        _volatility;
    private float        _drift;
    private bool         _running    = false;

    public void StartSimulation()
    {
        _running = true;
    }

    void Awake()
    {
        CurrentPrice  = startingPrice;
        PreviousPrice = startingPrice;
        OpenPrice     = startingPrice;
        _volatility   = calmVolatility;
        _drift        = calmDrift;

        _history.Add(CurrentPrice);
        _running = autoStart;
    }

    void Update()
    {
        if (!_running) return;

        _timer += Time.deltaTime;
        if (_timer >= tickInterval)
        {
            _timer -= tickInterval;
            Tick();
        }
    }

    void Tick()
    {
        // --- Regime switching ---
        if (Random.value < regimeSwitchChance)
        {
            IsChaosRegime = !IsChaosRegime;
            _volatility   = IsChaosRegime ? chaosVolatility : calmVolatility;
            _drift        = IsChaosRegime ? chaosDrift       : calmDrift;
        }

        // --- Geometric Brownian Motion ---
        float shock      = _volatility * GaussianRandom();
        float meanRevert = 0.008f * (Mathf.Log(fairValue) - Mathf.Log(CurrentPrice));
        float momentum   = 0.25f  * _momentum;

        float totalReturn = _drift + shock + meanRevert + momentum;
        _momentum  = totalReturn;

        PreviousPrice = CurrentPrice;
        CurrentPrice  = Mathf.Max(CurrentPrice * Mathf.Exp(totalReturn), 0.01f);

        // --- History ---
        _history.Add(CurrentPrice);
        if (_history.Count > historyLength)
            _history.RemoveAt(0);

        OnPriceUpdated.Invoke();
    }

    // Box-Muller transform: uniform noise -> Gaussian noise
    float GaussianRandom()
    {
        float u1 = Mathf.Max(1f - Random.value, 1e-6f);
        float u2 = 1f - Random.value;
        return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Sin(2f * Mathf.PI * u2);
    }
}
