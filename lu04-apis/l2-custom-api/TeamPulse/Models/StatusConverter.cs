// using System.Text.Json;
// using System.Text.Json.Serialization;

// namespace TeamPulse.Models;

// public class StatusConverter : JsonConverter<Status>
// {
//     public override Status Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
//     {
//         return Enum.Parse<Status>(reader.GetString() ?? string.Empty, true);
//     }

//     public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
//     {
//         writer.WriteStringValue(value.ToString());
//     }
// }