using System.Text.Json.Serialization;

namespace EmberATMReconMobile.Models;

public class Chart3LineChart
{
    [JsonPropertyName("STATUS")]
    public string MONTH { get; set; } = "";
    
    [JsonPropertyName("TOTALTXNS")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal TOTALTXNS { get; set; }

}