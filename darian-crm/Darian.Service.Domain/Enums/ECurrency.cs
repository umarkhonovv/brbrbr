using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Darian.Service.Domain.Enums;

[JsonConverter(typeof(StringEnumConverter))]
public enum ECurrency
{
    UZS,
    USD
}