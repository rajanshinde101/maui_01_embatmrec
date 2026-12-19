using System.Text.Json.Serialization;

namespace EmberATMReconMobile.Models;

public class Chart1BarChart
{
    [JsonPropertyName("AGE")]
    public string AGE { get; set; } = "";
    
    [JsonPropertyName("BANKMANAGED")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal BANKMANAGED { get; set; }

    [JsonPropertyName("VENDORMANAGED")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal VENDORMANAGED { get; set; }
}