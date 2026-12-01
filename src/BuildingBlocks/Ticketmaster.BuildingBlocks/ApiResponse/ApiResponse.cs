using System.Text.Json;

namespace Ticketmaster.BuildingBlocks.ApiResponse
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string? Code { get; set; } = string.Empty;
        public string? Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    public static class EnvelopeJson
    {
        public static readonly JsonSerializerOptions Options =
            new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public static string Serialize<T>(ApiResponse<T> response) =>
            JsonSerializer.Serialize(response, Options);
    }
}
