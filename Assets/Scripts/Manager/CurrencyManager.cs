using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public enum CurrencyName
{
    Schekel, Cedi, Guarani, Riel, Gil, Pulla, Crown, Afghani, Rand, Dinar, Riyal, Lev, PaAnga, Yen, Taka, Naira, Lari, Colon,
    Kip, Won, Sum, Rupiah, Manat, Austral, Bitcoin, Rupee, Dollar, Peso, Dram, Tugrik, Tenge, Lira, ThaiDollar,
    Dong, Euro, Yuan, Rouble, Franc, Hryvni, Pound, Baht
}

[System.Serializable]
public class CurrencyWallet
{
    public CurrencyName currency;
    public float amount;
    public bool hasBeenEncountered;
    public bool isActive; // Currently held by player

    public CurrencyWallet(CurrencyName currency, float amount = 0f)
    {
        this.currency = currency;
        this.amount = amount;
        this.hasBeenEncountered = false;
        this.isActive = false;
    }
}

[System.Serializable]
public class BankAccount
{
    public int characterIndex;
    public string characterName;
    public List<CurrencyWallet> wallets = new List<CurrencyWallet>();
    public float totalWealthInEuro;

    public BankAccount(int index, string name)
    {
        characterIndex = index;
        characterName = name;
        wallets = new List<CurrencyWallet>();
    }
}

public class CurrencyManager : MonoBehaviour
{
    private static CurrencyManager _instance;

    public Sprite currencySprites;
    public static CurrencyManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GameObject("CurrencyManager").AddComponent<CurrencyManager>();
                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }
    }

    // Events
    public System.Action<float> OnMoneyChanged;
    public System.Action<int> OnCharacterChanged;
    public System.Action<CurrencyName> OnCurrencyEncountered;
    public System.Action<CurrencyName, float> OnCurrencyExchanged;

    // Banking System
    [Header("Banking System")]
    [SerializeField] private List<BankAccount> bankAccounts = new List<BankAccount>();
    [SerializeField] private int currentCharacterIndex = 0;
    [SerializeField] private CurrencyName baseCurrency = CurrencyName.Euro;

    // Currency Data
    private static Dictionary<CurrencyName, float> exchangeRates;
    private static Dictionary<CurrencyName, int> currencyIconIndex;
    private static Dictionary<CurrencyName, string> currencyRegions;

    private List<float> playerAccount; // Legacy support

    #region Initialization

    public void Start()
    {
        InitializeCurrencyData();
        InitializeBankingSystem();
        InitializePlayerAccounts();

        // Add default currencies to the bank
        AddDefaultCurrencies();
    }

    private void InitializeCurrencyData()
    {
        exchangeRates = new Dictionary<CurrencyName, float>
        {
            { CurrencyName.Afghani, 78.12f },
            { CurrencyName.Austral, 1.66f },
            { CurrencyName.Bitcoin, 38909f },
            { CurrencyName.Cedi, 13.51f },
            { CurrencyName.Colon, 550f },
            { CurrencyName.Crown, 25.33f },
            { CurrencyName.Dinar, 0.33f },
            { CurrencyName.Dollar, 1.08f },
            { CurrencyName.Dong, 26613.66f },
            { CurrencyName.Dram, 434.81f },
            { CurrencyName.Euro, 1f },
            { CurrencyName.Franc, 0.95f },
            { CurrencyName.Gil, 2.84f },
            { CurrencyName.Guarani, 7.88f },
            { CurrencyName.Hryvni, 40.95f },
            { CurrencyName.Kip, 22490.53f },
            { CurrencyName.Lari, 2.84f },
            { CurrencyName.Lev, 1.96f },
            { CurrencyName.Lira, 33.73f },
            { CurrencyName.Manat, 1.08f },
            { CurrencyName.Naira, 1746.52f },
            { CurrencyName.PaAnga, 1f },
            { CurrencyName.Peso, 18.43f },
            { CurrencyName.Pulla, 14.82f },
            { CurrencyName.Pound, 0.86f },
            { CurrencyName.Rand, 20.73f },
            { CurrencyName.Riel, 4.39f },
            { CurrencyName.Rouble, 98.82f },
            { CurrencyName.Riyal, 4.05f },
            { CurrencyName.Rupiah, 16973.08f },
            { CurrencyName.Rupee, 89.52f },
            { CurrencyName.Schekel, 3.86f },
            { CurrencyName.Sum, 13498.64f },
            { CurrencyName.Taka, 118.30f },
            { CurrencyName.Tugrik, 3769.25f },
            { CurrencyName.Tenge, 486.72f },
            { CurrencyName.ThaiDollar, 38.69f },
            { CurrencyName.Won, 1443.58f },
            { CurrencyName.Yen, 161.97f },
            { CurrencyName.Yuan, 7.76f }
        };

        currencyIconIndex = new Dictionary<CurrencyName, int>
        {
            { CurrencyName.Afghani, 0 },
            { CurrencyName.Austral, 1 },
            { CurrencyName.Bitcoin, 2 },
            { CurrencyName.Cedi, 3 },
            { CurrencyName.Colon, 4 },
            { CurrencyName.Crown, 5 },
            { CurrencyName.Dinar, 6 },
            { CurrencyName.Dollar, 7 },
            { CurrencyName.Dong, 8 },
            { CurrencyName.Dram, 9 },
            { CurrencyName.Euro, 10 },
            { CurrencyName.Franc, 11 },
            { CurrencyName.Gil, 12 },
            { CurrencyName.Guarani, 13 },
            { CurrencyName.Hryvni, 14 },
            { CurrencyName.Kip, 15 },
            { CurrencyName.Lari, 16 },
            { CurrencyName.Lev, 17 },
            { CurrencyName.Lira, 18 },
            { CurrencyName.Manat, 19 },
            { CurrencyName.Naira, 20 },
            { CurrencyName.PaAnga, 21 },
            { CurrencyName.Peso, 22 },
            { CurrencyName.Pound, 23 },
            { CurrencyName.Pulla, 24 },
            { CurrencyName.Rand, 25 },
            { CurrencyName.Riel, 26 },
            { CurrencyName.Riyal, 27 },
            { CurrencyName.Rouble, 28 },
            { CurrencyName.Rupee, 29 },
            { CurrencyName.Rupiah, 30 },
            { CurrencyName.Schekel, 31 },
            { CurrencyName.Sum, 32 },
            { CurrencyName.Taka, 33 },
            { CurrencyName.Tenge, 34 },
            { CurrencyName.ThaiDollar, 35 },
            { CurrencyName.Tugrik, 36 },
            { CurrencyName.Won, 37 },
            { CurrencyName.Yen, 38 },
            { CurrencyName.Yuan, 39 }
        };

        currencyRegions = new Dictionary<CurrencyName, string>
        {
            { CurrencyName.Afghani, "Central Asia" },
            { CurrencyName.Austral, "Oceania" },
            { CurrencyName.Bitcoin, "Digital" },
            { CurrencyName.Cedi, "West Africa" },
            { CurrencyName.Colon, "Central America" },
            { CurrencyName.Crown, "Scandinavia" },
            { CurrencyName.Dinar, "Middle East" },
            { CurrencyName.Dollar, "Americas" },
            { CurrencyName.Dong, "Southeast Asia" },
            { CurrencyName.Dram, "Caucasus" },
            { CurrencyName.Euro, "Europe" },
            { CurrencyName.Franc, "Europe/Africa" },
            { CurrencyName.Gil, "Fantasy" },
            { CurrencyName.Guarani, "South America" },
            { CurrencyName.Hryvni, "Eastern Europe" },
            { CurrencyName.Kip, "Southeast Asia" },
            { CurrencyName.Lari, "Caucasus" },
            { CurrencyName.Lev, "Eastern Europe" },
            { CurrencyName.Lira, "Middle East" },
            { CurrencyName.Manat, "Central Asia" },
            { CurrencyName.Naira, "West Africa" },
            { CurrencyName.PaAnga, "Oceania" },
            { CurrencyName.Peso, "Americas" },
            { CurrencyName.Pulla, "Southern Africa" },
            { CurrencyName.Pound, "Europe/Africa" },
            { CurrencyName.Rand, "Southern Africa" },
            { CurrencyName.Riel, "Southeast Asia" },
            { CurrencyName.Riyal, "Middle East" },
            { CurrencyName.Rouble, "Eastern Europe" },
            { CurrencyName.Rupee, "South Asia" },
            { CurrencyName.Rupiah, "Southeast Asia" },
            { CurrencyName.Schekel, "Middle East" },
            { CurrencyName.Sum, "Central Asia" },
            { CurrencyName.Taka, "South Asia" },
            { CurrencyName.Tugrik, "Central Asia" },
            { CurrencyName.Tenge, "Central Asia" },
            { CurrencyName.ThaiDollar, "Southeast Asia" },
            { CurrencyName.Won, "East Asia" },
            { CurrencyName.Yen, "East Asia" },
            { CurrencyName.Yuan, "East Asia" }
        };
    }

    private void InitializeBankingSystem()
    {
        if (bankAccounts.Count == 0)
        {
            // Create default bank accounts
            bankAccounts.Add(new BankAccount(0, "Player 1"));
            bankAccounts.Add(new BankAccount(1, "Player 2"));
            bankAccounts.Add(new BankAccount(2, "Player 3"));
        }
    }

    private void InitializePlayerAccounts()
    {
        playerAccount = new List<float>();

        // Sync with bank accounts
        foreach (var account in bankAccounts)
        {
            playerAccount.Add(GetTotalWealthInEuro(account.characterIndex));
        }

        if (playerAccount.Count == 0)
        {
            playerAccount.Add(501.99f);
            playerAccount.Add(4751.53f);
            playerAccount.Add(1210.50f);
        }
    }

    private void AddDefaultCurrencies()
    {
        // Add some default currencies to each account
        foreach (var account in bankAccounts)
        {
            // Everyone starts with some Euros
            AddCurrencyToWallet(account.characterIndex, CurrencyName.Euro, 100f);

            // Random starting currencies based on character
            if (account.characterIndex == 0)
            {
                AddCurrencyToWallet(0, CurrencyName.Dollar, 50f);
                AddCurrencyToWallet(0, CurrencyName.Pound, 25f);
            }
            else if (account.characterIndex == 1)
            {
                AddCurrencyToWallet(1, CurrencyName.Yen, 10000f);
                AddCurrencyToWallet(1, CurrencyName.Yuan, 500f);
            }
            else if (account.characterIndex == 2)
            {
                AddCurrencyToWallet(2, CurrencyName.Rupee, 5000f);
                AddCurrencyToWallet(2, CurrencyName.Gil, 100f);
            }
        }
    }

    #endregion

    #region Banking System Methods

    /// <summary>
    /// Get the bank account for a character
    /// </summary>
    public BankAccount GetBankAccount(int characterIndex)
    {
        var account = bankAccounts.FirstOrDefault(a => a.characterIndex == characterIndex);
        if (account == null)
        {
            account = new BankAccount(characterIndex, $"Player {characterIndex + 1}");
            bankAccounts.Add(account);
        }
        return account;
    }

    /// <summary>
    /// Get all currencies the player has encountered
    /// </summary>
    public List<CurrencyName> GetEncounteredCurrencies(int characterIndex)
    {
        var account = GetBankAccount(characterIndex);
        return account.wallets
            .Where(w => w.hasBeenEncountered)
            .Select(w => w.currency)
            .ToList();
    }

    /// <summary>
    /// Get all currencies the player is currently holding (has balance > 0)
    /// </summary>
    public List<CurrencyName> GetActiveCurrencies(int characterIndex)
    {
        var account = GetBankAccount(characterIndex);
        return account.wallets
            .Where(w => w.isActive && w.amount > 0)
            .Select(w => w.currency)
            .ToList();
    }

    /// <summary>
    /// Get wallet balance for a specific currency
    /// </summary>
    public float GetCurrencyBalance(int characterIndex, CurrencyName currency)
    {
        var account = GetBankAccount(characterIndex);
        var wallet = account.wallets.FirstOrDefault(w => w.currency == currency);
        return wallet != null ? wallet.amount : 0f;
    }

    /// <summary>
    /// Add currency to wallet (encounters and tracks it)
    /// </summary>
    public void AddCurrencyToWallet(int characterIndex, CurrencyName currency, float amount)
    {
        var account = GetBankAccount(characterIndex);
        var wallet = account.wallets.FirstOrDefault(w => w.currency == currency);

        if (wallet == null)
        {
            wallet = new CurrencyWallet(currency);
            account.wallets.Add(wallet);
        }

        wallet.amount += amount;
        wallet.hasBeenEncountered = true;
        wallet.isActive = wallet.amount > 0;

        // Trigger event
        OnCurrencyEncountered?.Invoke(currency);
        OnMoneyChanged?.Invoke(GetTotalWealthInEuro(characterIndex));

        Debug.Log($"[currency] Added {amount} {currency} to character {characterIndex}. Total: {wallet.amount}");
    }

    /// <summary>
    /// Remove currency from wallet
    /// </summary>
    public bool RemoveCurrencyFromWallet(int characterIndex, CurrencyName currency, float amount)
    {
        var account = GetBankAccount(characterIndex);
        var wallet = account.wallets.FirstOrDefault(w => w.currency == currency);

        if (wallet == null || wallet.amount < amount)
            return false;

        wallet.amount -= amount;
        wallet.isActive = wallet.amount > 0;

        OnMoneyChanged?.Invoke(GetTotalWealthInEuro(characterIndex));
        return true;
    }

    /// <summary>
    /// Exchange currency at a bank (with optional fee)
    /// </summary>
    public bool ExchangeCurrency(int characterIndex, CurrencyName fromCurrency, CurrencyName toCurrency, float amount, float feePercentage = 0.02f)
    {
        if (fromCurrency == toCurrency)
        {
            Debug.LogWarning("Cannot exchange to same currency");
            return false;
        }

        // Check if player has enough of the source currency
        float sourceBalance = GetCurrencyBalance(characterIndex, fromCurrency);
        if (sourceBalance < amount)
        {
            Debug.LogWarning($"Insufficient {fromCurrency}. Have: {sourceBalance}, Need: {amount}");
            return false;
        }

        // Calculate exchange rate
        float fromRate = GetExchangeRate(fromCurrency);
        float toRate = GetExchangeRate(toCurrency);
        float rate = toRate / fromRate;

        // Apply bank fee
        float feeMultiplier = 1f - feePercentage;
        float exchangeAmount = amount * rate * feeMultiplier;

        // Perform exchange
        if (RemoveCurrencyFromWallet(characterIndex, fromCurrency, amount))
        {
            AddCurrencyToWallet(characterIndex, toCurrency, exchangeAmount);

            // Trigger exchange event
            OnCurrencyExchanged?.Invoke(toCurrency, exchangeAmount);

            Debug.Log($"Exchanged {amount} {fromCurrency} to {exchangeAmount} {toCurrency} (fee: {feePercentage * 100}%)");
            return true;
        }

        return false;
    }

    /// <summary>
    /// Get total wealth in base currency (Euro)
    /// </summary>
    public float GetTotalWealthInEuro(int characterIndex)
    {
        var account = GetBankAccount(characterIndex);
        float total = 0f;

        foreach (var wallet in account.wallets)
        {
            if (wallet.amount > 0)
            {
                float rate = GetExchangeRate(wallet.currency);
                total += wallet.amount / rate;
            }
        }

        return total;
    }

    /// <summary>
    /// Get wealth in a specific currency
    /// </summary>
    public float GetWealthInCurrency(int characterIndex, CurrencyName targetCurrency)
    {
        float totalInEuro = GetTotalWealthInEuro(characterIndex);
        float targetRate = GetExchangeRate(targetCurrency);
        return totalInEuro * targetRate;
    }

    /// <summary>
    /// Check if player has ever seen this currency
    /// </summary>
    public bool HasEncounteredCurrency(int characterIndex, CurrencyName currency)
    {
        var account = GetBankAccount(characterIndex);
        var wallet = account.wallets.FirstOrDefault(w => w.currency == currency);
        return wallet != null && wallet.hasBeenEncountered;
    }

    /// <summary>
    /// Get all currencies available for trading at a bank
    /// (Currencies the player has encountered plus some global ones)
    /// </summary>
    public List<CurrencyName> GetBankTradingCurrencies(int characterIndex)
    {
        // Get encountered currencies
        var encountered = GetEncounteredCurrencies(characterIndex);

        // Always include base currency
        if (!encountered.Contains(baseCurrency))
            encountered.Add(baseCurrency);

        // Add some common currencies that banks always have
        var commonCurrencies = new List<CurrencyName>
        {
            CurrencyName.Euro,
            CurrencyName.Dollar,
            CurrencyName.Pound,
            CurrencyName.Yen,
            CurrencyName.Yuan,
            CurrencyName.Rupee,
            CurrencyName.Gil
        };

        foreach (var currency in commonCurrencies)
        {
            if (!encountered.Contains(currency))
                encountered.Add(currency);
        }

        return encountered.OrderBy(c => c.ToString()).ToList();
    }

    /// <summary>
    /// Get exchange rate between two currencies
    /// </summary>
    public float GetExchangeRateBetween(CurrencyName fromCurrency, CurrencyName toCurrency)
    {
        float fromRate = GetExchangeRate(fromCurrency);
        float toRate = GetExchangeRate(toCurrency);
        return toRate / fromRate;
    }

    /// <summary>
    /// Get regional currencies for a specific region
    /// </summary>
    public List<CurrencyName> GetCurrenciesByRegion(string region)
    {
        return currencyRegions
            .Where(kvp => kvp.Value == region)
            .Select(kvp => kvp.Key)
            .ToList();
    }

    #endregion

    #region Legacy Methods (Maintained for Compatibility)

    public void CreateNewCharacter()
    {
        int newIndex = playerAccount.Count;
        playerAccount.Add(GenerateRandomMoney());
        bankAccounts.Add(new BankAccount(newIndex, $"Player {newIndex + 1}"));

        // Add default starting currency
        AddCurrencyToWallet(newIndex, CurrencyName.Euro, 100f);
    }

    public string GetCurrentMoney(CurrencyName currency)
    {
        // Check if WorldStateManager exists
        if (WorldStateManager.Instance == null)
        {
            Debug.LogWarning("WorldStateManager.Instance is null - using fallback character index 0");

            // Fallback: use the currentCharacterIndex from CurrencyManager itself
            if (currentCharacterIndex < 0 || currentCharacterIndex >= bankAccounts.Count)
            {
                Debug.Log($"Invalid character index: {currentCharacterIndex}. Bank accounts count: {bankAccounts.Count}");
                return "Error";
            }

            float amount = GetCurrencyBalance(currentCharacterIndex, currency);
            return CalculatePrice(amount, currency);
        }

        // Normal flow - get active character from WorldStateManager
        int activeCharacterIndex = WorldStateManager.Instance.getActiveCharacter();

        if (activeCharacterIndex < 0 || activeCharacterIndex >= bankAccounts.Count)
        {
            Debug.Log($"Invalid active character index: {activeCharacterIndex}. Bank accounts count: {bankAccounts.Count}");
            return "Error";
        }

        float normalAmount = GetCurrencyBalance(activeCharacterIndex, currency);
        return CalculatePrice(normalAmount, currency);
    }

    public void MakePurchase(float price)
    {
        int activeCharacterIndex = GameManager.Instance.GetCurrentPlayerIndex();
        if (activeCharacterIndex >= 0 && activeCharacterIndex < playerAccount.Count)
        {
            // Use Euro as default for purchases
            RemoveCurrencyFromWallet(activeCharacterIndex, CurrencyName.Euro, price);
        }
        else
        {
            Debug.LogError("Invalid active character index: " + activeCharacterIndex);
        }
    }

    public void EarnMoney(float salary)
    {
        int activeCharacterIndex = GameManager.Instance.GetCurrentPlayerIndex();
        if (activeCharacterIndex >= 0 && activeCharacterIndex < playerAccount.Count)
        {
            AddCurrencyToWallet(activeCharacterIndex, CurrencyName.Euro, salary);
        }
        else
        {
            Debug.LogError("Invalid active character index: " + activeCharacterIndex);
        }
    }

    public void SetActiveCharacter(int characterIndex)
    {
        currentCharacterIndex = characterIndex;
        OnCharacterChanged?.Invoke(characterIndex);
        OnMoneyChanged?.Invoke(GetTotalWealthInEuro(characterIndex));
    }

    public string GetMoneyForCharacter(int characterIndex, CurrencyName currency)
    {
        if (characterIndex < 0 || characterIndex >= playerAccount.Count)
        {
            Debug.LogError("Invalid character index: " + characterIndex);
            return "0.00";
        }
        float amount = GetCurrencyBalance(characterIndex, currency);
        return CalculatePrice(amount, currency);
    }

    public float GetRawMoneyForCharacter(int characterIndex)
    {
        return GetTotalWealthInEuro(characterIndex);
    }

    public int GetCurrencyIndex(CurrencyName currency)
    {
        if (currencyIconIndex != null && currencyIconIndex.ContainsKey(currency))
        {
            return currencyIconIndex[currency];
        }
        return -1;
    }

    public string CalculatePrice(float basePrice, CurrencyName currency)
    {
        if (exchangeRates.ContainsKey(currency))
        {
            float exchangeRate = exchangeRates[currency];
            float convertedPrice = basePrice * exchangeRate;

            if (convertedPrice >= 1000) return (convertedPrice / 1000f).ToString("F2") + "k";
            if (convertedPrice >= 100) return convertedPrice.ToString("F0");
            return convertedPrice.ToString("F2");
        }
        else
        {
            Debug.LogError("Exchange rate not found for currency: " + currency);
            return basePrice.ToString("F2");
        }
    }

    public Sprite GetCurrencySprite(CurrencyName currency)
    {
        if (currencyIconIndex.ContainsKey(currency))
        {
            int index = currencyIconIndex[currency];
            if (index >= 0 && index < currencySprites.textureRect.width / currencySprites.texture.width)
            {
                Rect spriteRect = new Rect(index * currencySprites.texture.width, 0,
                    currencySprites.texture.width, currencySprites.texture.height);

                return Sprite.Create(currencySprites.texture, spriteRect, Vector2.one * 0.5f);
            }
            else
            {
                Debug.LogError("Sprite index out of range for currency: " + currency);
                return null;
            }
        }
        else
        {
            Debug.LogError("Sprite index not found for currency: " + currency);
            return null;
        }
    }

    public float GetExchangeRate(CurrencyName currency)
    {
        if (exchangeRates.ContainsKey(currency))
            return exchangeRates[currency];
        return 1f;
    }

    private float GenerateRandomMoney()
    {
        float randomValue = Random.value;
        float generatedMoney;

        if (randomValue < 0.2f)
        {
            generatedMoney = Random.Range(50f, 351f);
        }
        else if (randomValue > 0.9f)
        {
            generatedMoney = Random.Range(2000f, 10001f);
        }
        else
        {
            generatedMoney = Random.Range(350f, 2001f);
        }
        generatedMoney = Mathf.Round(generatedMoney * 100f) / 100f;

        return generatedMoney;
    }

    #endregion

    #region Properties

    public List<BankAccount> BankAccounts => bankAccounts;
    public int CurrentCharacterIndex => currentCharacterIndex;
    public CurrencyName BaseCurrency => baseCurrency;

    #endregion
}