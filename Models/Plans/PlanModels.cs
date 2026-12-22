using System.Text.Json.Serialization;

namespace SuperWindowsServer.Models.Plans;

public class PlansData
{
    [JsonPropertyName("vps")]
    public List<PlanItem> Vps { get; set; } = new();

    [JsonPropertyName("dedicated")]
    public List<PlanItem> Dedicated { get; set; } = new();

    [JsonPropertyName("cloud")]
    public List<PlanItem> Cloud { get; set; } = new();
}

public class PlanItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("product")]
    public string Product { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("specs")]
    public Dictionary<string, string> Specs { get; set; } = new();

    [JsonPropertyName("price")]
    public decimal? Price { get; set; }

    [JsonPropertyName("originalPrice")]
    public decimal? OriginalPrice { get; set; }

    [JsonPropertyName("priceUsd")]
    public decimal? PriceUsd { get; set; }

    [JsonPropertyName("yearlyPrice")]
    public decimal? YearlyPrice { get; set; }

    [JsonPropertyName("yearlyPriceUsd")]
    public decimal? YearlyPriceUsd { get; set; }

    [JsonPropertyName("yearlyMonthlyEq")]
    public decimal? YearlyMonthlyEq { get; set; }

    [JsonPropertyName("yearlyMonthlyEqUsd")]
    public decimal? YearlyMonthlyEqUsd { get; set; }

    [JsonPropertyName("priceLabel")]
    public string PriceLabel { get; set; } = string.Empty;

    [JsonPropertyName("pricePeriod")]
    public string PricePeriod { get; set; } = string.Empty;

    [JsonPropertyName("priceStatus")]
    public string PriceStatus { get; set; } = "listed";

    [JsonPropertyName("buttonText")]
    public string ButtonText { get; set; } = "Order Now";
}
