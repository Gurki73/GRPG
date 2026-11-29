using System.Collections.Generic;
   
public static class Currency
{
    private static Dictionary<string, float> exchangeRates;
    static Currency()  // <== thats simply a Constuctor
    {
        exchangeRates = new Dictionary<string, float>
        {
            {"₯", 0.0058f },    // Kip
            {"₱", 0.19f },      // Philippine Peso
            {"₷", 0.0025f },    // Lari
            {"₼", 0.9f },       // Manat
            {"$", 1.21f },      // US Dollar
            {"€", 1.0f },       // Euro
            {"₹", 0.012f },     // Indian Rupee
            {"P", 0.0023f },    // Peso
            {"₶", 0.0013f },    // Azerbaijani manat
            {"¥", 0.0093f },    // Japanese Yen
            {"₭", 0.0013f },    // Kip
            {"₾", 0.0037f },    // Georgian Lari
            {"₵", 0.0034f },    // Cedi
            {"₪", 0.3f },       // New Israeli Sheqel
            {"₽", 0.013f },     // Russian Ruble
            {"₩", 0.00091f },   // South Korean Won
            {"฿", 0.03f },      // Thai Baht
            {"ℓ", 0.0042f },    // Lek
            {"₣", 1.06f },      // Swiss Franc
            {"₳", 0.0001f },    // Argentine Peso
            {"₮", 0.0005f },    // Tugrik
            {"₦", 0.0029f },    // Naira
            {"₲", 0.0004f },    // Guarani
            {"£", 1.37f },      // British Pound
            {"₺", 0.11f },      // Turkish Lira
            {"₴", 0.032f },     // Hryvnia
            {"₫", 0.00005f },   // Dong
            {"Gil", 0.25f }     // Fantasy Currency
        };
    }
    public static float ConvertPrice(float price, string currency)
    {
        float exchangeRate = exchangeRates.ContainsKey(currency) ? exchangeRates[currency] : 1.0f;
        return price * exchangeRate;
    }
}

