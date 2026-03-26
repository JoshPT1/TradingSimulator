using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Simplified monitor UI.
///
/// UI LAYOUT:
///   Monitor Canvas
///   ├── GoalProgressBar      (UI > Slider  — fill shows progress to $10k goal)
///   ├── TxtTicker            (TextMeshPro - Text)
///   ├── TxtCompanyName       (TextMeshPro - Text)
///   ├── TxtRegime            (TextMeshPro - Text)
///   ├── TxtCurrentPrice      (TextMeshPro - Text)
///   ├── ChartImage           (UI > Raw Image  + StockChart component)
///   ├── BtnBuyOne            (UI > Button - TextMeshPro)
///   ├── BtnSellOne           (UI > Button - TextMeshPro)
///   ├── BtnBuyMax            (UI > Button - TextMeshPro)
///   └── BtnSellMax           (UI > Button - TextMeshPro)
/// </summary>
public class StockMonitorUI : MonoBehaviour
{
    [Header("References")]
    public StockSimulator  stock;
    public PlayerPortfolio portfolio;

    [Header("Progress Bar — use a UI Slider (set Min=0, Max=1, Interactable=OFF)")]
    public Slider goalProgressBar;

    [Header("Labels")]
    public TextMeshProUGUI txtTicker;
    public TextMeshProUGUI txtCompanyName;
    public TextMeshProUGUI txtCurrentPrice;
    public TextMeshProUGUI txtCash;

    [Header("Buttons")]
    public Button btnBuyOne;
    public Button btnSellOne;
    public Button btnBuyMax;
    public Button btnSellMax;

    [Header("Colors")]
    public Color colorPositive = new Color(0.2f, 1f,  0.4f);
    public Color colorNegative = new Color(1f,  0.3f, 0.3f);

    void Awake()
    {
        if (btnBuyOne)  btnBuyOne .onClick.AddListener(portfolio.BuyOne);
        if (btnSellOne) btnSellOne.onClick.AddListener(portfolio.SellOne);
        if (btnBuyMax)  btnBuyMax .onClick.AddListener(portfolio.BuyMax);
        if (btnSellMax) btnSellMax.onClick.AddListener(portfolio.SellMax);

        if (goalProgressBar) goalProgressBar.interactable = false;
    }

    void OnEnable()
    {
        if (stock     != null) stock    .OnPriceUpdated    .AddListener(RefreshPrice);
        if (portfolio != null) portfolio.OnPortfolioChanged.AddListener(RefreshPortfolio);
    }

    void OnDisable()
    {
        if (stock     != null) stock    .OnPriceUpdated    .RemoveListener(RefreshPrice);
        if (portfolio != null) portfolio.OnPortfolioChanged.RemoveListener(RefreshPortfolio);
    }

    void Start()
    {
        if (txtTicker)      txtTicker     .text = stock.tickerSymbol;
        if (txtCompanyName) txtCompanyName.text = stock.companyName;

        RefreshPrice();
        RefreshPortfolio();
    }

    void RefreshPrice()
    {
        if (txtCurrentPrice)
            txtCurrentPrice.text = $"${stock.CurrentPrice:F2}";

        if (btnBuyOne)  btnBuyOne .interactable = portfolio.Cash >= stock.CurrentPrice;
        if (btnBuyMax)  btnBuyMax .interactable = portfolio.Cash >= stock.CurrentPrice;
        if (btnSellOne) btnSellOne.interactable = portfolio.SharesOwned > 0;
        if (btnSellMax) btnSellMax.interactable = portfolio.SharesOwned > 0;
    }

    void RefreshPortfolio()
    {
        if (txtCash)
            txtCash.text = $"${portfolio.Cash:F2}";

        if (goalProgressBar)
        {
            float progress = Mathf.Clamp01(portfolio.PortfolioValue / portfolio.targetCash);
            goalProgressBar.value = progress;

            // Tint the fill green while gaining, red while below start
            Image fill = goalProgressBar.fillRect?.GetComponent<Image>();
            if (fill)
                fill.color = portfolio.PortfolioValue >= portfolio.startingCash ? colorPositive : colorNegative;
        }
    }
}
