using System.Text.Json.Serialization;

namespace GOCEBEUIWEB.DTOs.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TransactionType
{
    Payment = 1,
    Refund = 2,
    Chargeback = 3
}
