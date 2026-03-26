using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Tracks the player's cash and stock holdings.
/// Call Buy() / Sell() from UI buttons.
/// Attach to the same GameObject as StockSimulator, or any GameObject.
/// </summary>
public class PlayerPortfolio : MonoBehaviour
{
    [Header("Starting Funds")]
    public float startingCash = 1000f;
    public float targetCash   = 3000f;

    [Header("References")]
    public StockSimulator stock;

    // --- Runtime State (read by UI) ---
    public float Cash          { get; private set; }
    public int   SharesOwned   { get; private set; }
    public float PortfolioValue => Cash + (SharesOwned * stock.CurrentPrice);
    public float ProfitLoss     => PortfolioValue - startingCash;
    public bool  HasWon         => PortfolioValue >= targetCash;
    public bool  HasLost        => PortfolioValue < 1f; // essentially bankrupt

    public string LastMessage   { get; private set; } = "Welcome! Buy low, sell high.";

    // Fired after any buy/sell so UI refreshes
    public UnityEvent OnPortfolioChanged = new UnityEvent();

    void Awake()
    {
        Cash = startingCash;
    }

    /// <summary>Buy a specific number of shares at the current price.</summary>
    public void Buy(int quantity)
    {
        if (quantity <= 0) return;

        float cost = quantity * stock.CurrentPrice;

        if (cost > Cash)
        {
            // Buy as many as we can afford instead
            quantity = Mathf.FloorToInt(Cash / stock.CurrentPrice);
            cost     = quantity * stock.CurrentPrice;
        }

        if (quantity <= 0)
        {
            LastMessage = "Not enough cash to buy even 1 share!";
            OnPortfolioChanged.Invoke();
            return;
        }

        Cash        -= cost;
        SharesOwned += quantity;
        LastMessage  = $"Bought {quantity} share{(quantity > 1 ? "s" : "")} @ ${stock.CurrentPrice:F2}";
        OnPortfolioChanged.Invoke();
    }

    /// <summary>Sell a specific number of shares at the current price.</summary>
    public void Sell(int quantity)
    {
        if (quantity <= 0) return;

        quantity = Mathf.Min(quantity, SharesOwned);

        if (quantity <= 0)
        {
            LastMessage = "No shares to sell!";
            OnPortfolioChanged.Invoke();
            return;
        }

        float proceeds = quantity * stock.CurrentPrice;
        Cash        += proceeds;
        SharesOwned -= quantity;
        LastMessage  = $"Sold {quantity} share{(quantity > 1 ? "s" : "")} @ ${stock.CurrentPrice:F2}";
        OnPortfolioChanged.Invoke();
    }

    /// <summary>Convenience: buy 1 share.</summary>
    public void BuyOne()  => Buy(1);

    /// <summary>Convenience: sell 1 share.</summary>
    public void SellOne() => Sell(1);

    /// <summary>Buy as many shares as cash allows.</summary>
    public void BuyMax()  => Buy(Mathf.FloorToInt(Cash / stock.CurrentPrice));

    /// <summary>Sell every share owned.</summary>
    public void SellMax() => Sell(SharesOwned);
}
