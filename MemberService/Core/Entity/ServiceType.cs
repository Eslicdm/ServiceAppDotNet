using System.Text.Json.Serialization;

namespace MemberService.Core.Entity;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ServiceType
{
    [JsonStringEnumMemberName("free")]
    Free,
    [JsonStringEnumMemberName("half-price")]
    HalfPrice,
    [JsonStringEnumMemberName("full-price")]
    FullPrice
}

public static class ServiceTypeExtensions
{
    public static string ToValue(this ServiceType serviceType) => serviceType switch
    {
        ServiceType.Free => "free",
        ServiceType.HalfPrice => "half-price",
        ServiceType.FullPrice => "full-price",
        _ => throw new ArgumentOutOfRangeException(nameof(serviceType), serviceType, null)
    };

    public static ServiceType FromValue(string value) => value.ToLowerInvariant() switch
    {
        "free" => ServiceType.Free,
        "half-price" => ServiceType.HalfPrice,
        "full-price" => ServiceType.FullPrice,
        _ => Enum.TryParse<ServiceType>(value, true, out var result) ? result : 
            throw new ArgumentException($"Unknown enum value: '{value}'")
    };
}