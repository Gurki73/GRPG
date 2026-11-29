using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoneyUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI moneyAmountText;
    [SerializeField] private Image currencyIconImage;
    [SerializeField] private GameObject moneyContainer;
    [SerializeField] private GameObject noMoneyWarning;

    [Header("Animation Settings")]
    [SerializeField] private float updateDuration = 0.5f;
    [SerializeField] private AnimationCurve updateCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private Color positiveChangeColor = Color.green;
    [SerializeField] private Color negativeChangeColor = Color.red;
    [SerializeField] private Color normalColor = Color.white;

    [Header("Currency Settings")]
    [SerializeField] private CurrencyName defaultCurrency = CurrencyName.Euro;
    [SerializeField] private bool showCurrencySymbol = true;
    [SerializeField] private bool abbreviateLargeNumbers = true;

    // Private fields
    private CurrencyName currentCurrency;
    private float currentDisplayAmount;
    private float targetDisplayAmount;
    private bool isUpdating = false;
    private Coroutine updateCoroutine;
    private Coroutine warningCoroutine;

    // Cache for sprite atlas
    private Sprite[] currencySprites;
    private bool spritesCached = false;

    // Events
    public System.Action<float> OnMoneyChanged;
    public System.Action<CurrencyName> OnCurrencyChanged;

    private void Awake()
    {
        // Find references if not set
        if (moneyAmountText == null)
            moneyAmountText = GetComponentInChildren<TextMeshProUGUI>();

        if (currencyIconImage == null)
            currencyIconImage = GetComponentInChildren<Image>();

        if (moneyContainer == null)
            moneyContainer = gameObject;

        // Set default currency
        currentCurrency = defaultCurrency;
        currentDisplayAmount = 0f;
        targetDisplayAmount = 0f;

        // Cache currency sprites from atlas
        CacheCurrencySprites();
    }

    private void Start()
    {
        UpdateMoneyDisplay();
        UpdateCurrencyIcon();
    }

    private void OnEnable()
    {
        // Refresh when enabled (e.g., returning from menu)
        RefreshMoney();
    }

    #region Sprite Atlas Management

    private void CacheCurrencySprites()
    {
        if (spritesCached) return;

        if (CurrencyManager.Instance != null && CurrencyManager.Instance.currencySprites != null)
        {
            Sprite atlasSprite = CurrencyManager.Instance.currencySprites;

            // Extract individual sprites from atlas
            // Assuming the atlas is a grid with all currency symbols
            Texture2D texture = atlasSprite.texture;
            Rect textureRect = atlasSprite.textureRect;

            // Calculate sprite size (assuming equal distribution)
            int columns = 8; // Adjust based on your atlas layout
            int rows = 5;    // Adjust based on your atlas layout
            float spriteWidth = textureRect.width / columns;
            float spriteHeight = textureRect.height / rows;

            List<Sprite> extractedSprites = new List<Sprite>();

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    Rect spriteRect = new Rect(
                        textureRect.x + (col * spriteWidth),
                        textureRect.y + (row * spriteHeight),
                        spriteWidth,
                        spriteHeight
                    );

                    Sprite sprite = Sprite.Create(
                        texture,
                        spriteRect,
                        new Vector2(0.5f, 0.5f),
                        atlasSprite.pixelsPerUnit
                    );

                    extractedSprites.Add(sprite);
                }
            }

            currencySprites = extractedSprites.ToArray();
            spritesCached = true;

            Debug.Log($"Cached {currencySprites.Length} currency sprites from atlas");
        }
        else
        {
            Debug.LogWarning("CurrencyManager or currency sprites not available");
        }
    }

    private Sprite GetCurrencySpriteFromAtlas(CurrencyName currency)
    {
        if (!spritesCached)
            CacheCurrencySprites();

        if (currencySprites == null || currencySprites.Length == 0)
        {
            Debug.LogWarning("No currency sprites available");
            return null;
        }

        // Get the index from CurrencyManager
        int index = CurrencyManager.Instance.GetCurrencyIndex(currency);

        if (index >= 0 && index < currencySprites.Length)
        {
            return currencySprites[index];
        }
        else
        {
            Debug.LogWarning($"Currency index {index} out of range for {currency}");
            return null;
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Refresh money display with current values
    /// </summary>
    public void RefreshMoney()
    {
        if (CurrencyManager.Instance == null)
        {
            Debug.LogWarning("CurrencyManager not found!");
            return;
        }

        string moneyString = CurrencyManager.Instance.GetCurrentMoney(currentCurrency);
        float amount = ParseMoneyString(moneyString);
        SetMoney(amount, false); // Don't animate on refresh

        UpdateCurrencyIcon();
    }

    /// <summary>
    /// Set money with smooth animation
    /// </summary>
    public void SetMoney(float newAmount, bool animate = true)
    {
        targetDisplayAmount = newAmount;

        if (animate && gameObject.activeInHierarchy)
        {
            if (updateCoroutine != null)
                StopCoroutine(updateCoroutine);
            updateCoroutine = StartCoroutine(AnimateMoneyChange(currentDisplayAmount, newAmount));
        }
        else
        {
            currentDisplayAmount = newAmount;
            UpdateMoneyDisplay();
        }

        OnMoneyChanged?.Invoke(newAmount);
    }

    /// <summary>
    /// Change currency (e.g., when traveling to different location)
    /// </summary>
    public void SetCurrency(CurrencyName newCurrency)
    {
        if (currentCurrency != newCurrency)
        {
            currentCurrency = newCurrency;
            UpdateCurrencyIcon();
            RefreshMoney();
            OnCurrencyChanged?.Invoke(newCurrency);
        }
    }

    /// <summary>
    /// Set currency based on Location
    /// </summary>
    public void SetCurrencyFromLocation(Location location)
    {
        if (location == null) return;

        CurrencyName currency = MapLocationToCurrency(location);
        SetCurrency(currency);
    }

    /// <summary>
    /// Show a temporary warning when money is low
    /// </summary>
    public void ShowLowMoneyWarning(float threshold = 10f)
    {
        if (currentDisplayAmount < threshold)
        {
            if (warningCoroutine != null)
            {
                noMoneyWarning.SetActive(false);
                moneyAmountText.gameObject.SetActive(true);
                return;
            }
            noMoneyWarning.SetActive(true);
            moneyAmountText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Purchase check with feedback
    /// </summary>
    public bool TryPurchase(float price, CurrencyName currency)
    {
        if (CurrencyManager.Instance == null) return false;

        float convertedPrice = ConvertPriceToCurrentCurrency(price, currency);

        if (currentDisplayAmount >= convertedPrice)
        {
            CurrencyManager.Instance.MakePurchase(convertedPrice);
            RefreshMoney();
            return true;
        }
        else
        {
            ShowLowMoneyWarning(convertedPrice);
            return false;
        }
    }

    /// <summary>
    /// Earn money with animation
    /// </summary>
    public void EarnMoney(float amount)
    {
        if (CurrencyManager.Instance == null) return;

        CurrencyManager.Instance.EarnMoney(amount);
        RefreshMoney();
    }

    /// <summary>
    /// Update currency icon from atlas
    /// </summary>
    public void UpdateCurrencyIcon()
    {
        if (currencyIconImage == null) return;

        Sprite currencySprite = GetCurrencySpriteFromAtlas(currentCurrency);
        if (currencySprite != null)
        {
            currencyIconImage.sprite = currencySprite;
            currencyIconImage.enabled = true;

            // Set proper sprite settings
            currencyIconImage.preserveAspect = true;
        }
        else
        {
            currencyIconImage.enabled = false;
            Debug.LogWarning($"No sprite found for currency: {currentCurrency}");
        }
    }

    #endregion

    #region Private Methods

    private IEnumerator AnimateMoneyChange(float from, float to)
    {
        isUpdating = true;
        float elapsed = 0f;

        Color startColor = normalColor;
        if (to > from)
            startColor = positiveChangeColor;
        else if (to < from)
            startColor = negativeChangeColor;

        if (moneyAmountText != null)
            moneyAmountText.color = startColor;

        while (elapsed < updateDuration)
        {
            elapsed += Time.deltaTime;
            float t = updateCurve.Evaluate(elapsed / updateDuration);
            currentDisplayAmount = Mathf.Lerp(from, to, t);
            UpdateMoneyDisplay();
            yield return null;
        }

        currentDisplayAmount = to;
        UpdateMoneyDisplay();

        if (moneyAmountText != null)
            moneyAmountText.color = normalColor;

        isUpdating = false;
        updateCoroutine = null;
    }

    private void UpdateMoneyDisplay()
    {
        if (moneyAmountText == null) return;

        string displayText = FormatMoney(currentDisplayAmount);

        // Add currency symbol if enabled
        if (showCurrencySymbol)
        {
            string symbol = GetCurrencySymbol(currentCurrency);
            displayText = $"{symbol}{displayText}";
        }

        moneyAmountText.text = displayText;
    }

    private string FormatMoney(float amount)
    {
        if (!abbreviateLargeNumbers)
            return amount.ToString("F2");

        if (amount >= 1000000f)
            return (amount / 1000000f).ToString("F1") + "M";
        else if (amount >= 1000f)
            return (amount / 1000f).ToString("F1") + "K";
        else
            return amount.ToString("F2");
    }

    private string GetCurrencySymbol(CurrencyName currency)
    {
        // Map CurrencyName to symbol
        switch (currency)
        {
            case CurrencyName.Dollar: return "$";
            case CurrencyName.Euro: return "€";
            case CurrencyName.Pound: return "£";
            case CurrencyName.Yen: return "¥";
            case CurrencyName.Yuan: return "¥";
            case CurrencyName.Rupee: return "₹";
            case CurrencyName.Rouble: return "₽";
            case CurrencyName.Won: return "₩";
            case CurrencyName.Lira: return "₺";
            case CurrencyName.Franc: return "₣";
            case CurrencyName.Peso: return "₱";
            case CurrencyName.Dong: return "₫";
            case CurrencyName.Kip: return "₭";
            case CurrencyName.Lari: return "₾";
            case CurrencyName.Manat: return "₼";
            case CurrencyName.Gil: return "Gil";
            case CurrencyName.Bitcoin: return "₿";
            case CurrencyName.Tugrik: return "₮";
            case CurrencyName.Naira: return "₦";
            case CurrencyName.Guarani: return "₲";
            case CurrencyName.Hryvni: return "₴";
            case CurrencyName.Schekel: return "₪";
            case CurrencyName.Cedi: return "₵";
            case CurrencyName.Dram: return "֏";
            case CurrencyName.Riyal: return "﷼";
            case CurrencyName.Afghani: return "؋";
            case CurrencyName.Rupiah: return "Rp";
            case CurrencyName.Baht: return "฿";
            default: return "";
        }
    }

    private float ParseMoneyString(string moneyString)
    {
        if (string.IsNullOrEmpty(moneyString)) return 0f;

        // Remove currency symbols
        string cleanString = moneyString;
        char[] symbols = { '$', '€', '£', '¥', '₹', '₽', '₩', '₺', '₣', '₱', '₫', '₭', '₾', '₼', '₿', '₮', '₦', '₲', '₴', '₪', '₵', '֏', '﷼', '؋' };
        foreach (char symbol in symbols)
        {
            cleanString = cleanString.Replace(symbol.ToString(), "");
        }

        if (cleanString.EndsWith("K") || cleanString.EndsWith("k"))
        {
            string numberPart = cleanString.Substring(0, cleanString.Length - 1);
            if (float.TryParse(numberPart, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value))
                return value * 1000f;
        }
        else if (cleanString.EndsWith("M") || cleanString.EndsWith("m"))
        {
            string numberPart = cleanString.Substring(0, cleanString.Length - 1);
            if (float.TryParse(numberPart, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value))
                return value * 1000000f;
        }
        else
        {
            if (float.TryParse(cleanString, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value))
                return value;
        }

        return 0f;
    }

    private float ConvertPriceToCurrentCurrency(float price, CurrencyName priceCurrency)
    {
        // Use your existing currency conversion
        float basePrice = Currency.ConvertPrice(price, priceCurrency.ToString());

        if (CurrencyManager.Instance != null)
        {
            string converted = CurrencyManager.Instance.CalculatePrice(basePrice, currentCurrency);
            return ParseMoneyString(converted);
        }

        return price;
    }

    private CurrencyName MapLocationToCurrency(Location location)
    {
        if (location == null) return defaultCurrency;

        string locationName = location.name.ToLower();

        // Expanded location mapping
        var locationCurrencyMap = new Dictionary<string, CurrencyName>
        {
            // Americas
            { "usa", CurrencyName.Dollar },
            { "america", CurrencyName.Dollar },
            { "canada", CurrencyName.Dollar },
            { "mexico", CurrencyName.Peso },
            { "brazil", CurrencyName.Riyal },
            { "argentina", CurrencyName.Peso },
            { "chile", CurrencyName.Peso },
            { "colombia", CurrencyName.Peso },
            { "peru", CurrencyName.Sum },
            
            // Europe
            { "uk", CurrencyName.Pound },
            { "britain", CurrencyName.Pound },
            { "london", CurrencyName.Pound },
            { "england", CurrencyName.Pound },
            { "germany", CurrencyName.Euro },
            { "france", CurrencyName.Euro },
            { "spain", CurrencyName.Euro },
            { "italy", CurrencyName.Euro },
            { "switzerland", CurrencyName.Franc },
            { "russia", CurrencyName.Rouble },
            { "moscow", CurrencyName.Rouble },
            { "turkey", CurrencyName.Lira },
            { "ukraine", CurrencyName.Hryvni },
            { "georgia", CurrencyName.Lari },
            
            // Asia
            { "japan", CurrencyName.Yen },
            { "tokyo", CurrencyName.Yen },
            { "china", CurrencyName.Yuan },
            { "beijing", CurrencyName.Yuan },
            { "india", CurrencyName.Rupee },
            { "south korea", CurrencyName.Won },
            { "korea", CurrencyName.Won },
            { "indonesia", CurrencyName.Rupiah },
            { "thailand", CurrencyName.Baht },
            { "vietnam", CurrencyName.Dong },
            { "laos", CurrencyName.Kip },
            { "mongolia", CurrencyName.Tugrik },
            { "kazakhstan", CurrencyName.Tenge },
            { "uzbekistan", CurrencyName.Sum },
            { "israel", CurrencyName.Schekel },
            
            // Middle East
            { "saudi", CurrencyName.Riyal },
            { "arabia", CurrencyName.Riyal },
            { "iran", CurrencyName.Riyal },
            { "iraq", CurrencyName.Dinar },
            { "kuwait", CurrencyName.Dinar },
            { "bahrain", CurrencyName.Dinar },
            { "oman", CurrencyName.Riyal },
            { "qatar", CurrencyName.Riyal },
            { "uae", CurrencyName.Gil },
            { "emirates", CurrencyName.Gil },
            
            // Africa
            { "nigeria", CurrencyName.Naira },
            { "ghana", CurrencyName.Cedi },
            { "south africa", CurrencyName.Rand },
            { "egypt", CurrencyName.Pound },
            { "morocco", CurrencyName.Gil },
            { "kenya", CurrencyName.Gil },
            { "tanzania", CurrencyName.Gil },
            { "uganda", CurrencyName.Gil },
            
            // Oceania
            { "australia", CurrencyName.Austral },
            { "new zealand", CurrencyName.Dollar },
            { "tonga", CurrencyName.PaAnga },
            { "samoa", CurrencyName.Taka }
        };

        foreach (var mapping in locationCurrencyMap)
        {
            if (locationName.Contains(mapping.Key))
                return mapping.Value;
        }

        return defaultCurrency;
    }

    #endregion

    #region Public Properties

    public float CurrentMoney => currentDisplayAmount;
    public CurrencyName CurrentCurrency => currentCurrency;
    public bool IsUpdating => isUpdating;

    #endregion
}