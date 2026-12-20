using System.Text.Json.Serialization;

namespace EmberATMReconMobile.Models;

public class Chart2PieChart
{
    [JsonPropertyName("STATUS")]
    public string STATUS { get; set; } = "";
    
    [JsonPropertyName("COUNT")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal COUNT { get; set; }

}