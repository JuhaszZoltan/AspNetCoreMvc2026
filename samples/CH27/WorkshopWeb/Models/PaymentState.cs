using System.Text.Json.Serialization;

namespace WorkshopWeb.Models;

// 26.2: egy fizetés állapotai.
[JsonConverter(typeof(JsonStringEnumConverter<PaymentState>))]
public enum PaymentState
{
    Pending,
    Succeeded,
    Failed
}
