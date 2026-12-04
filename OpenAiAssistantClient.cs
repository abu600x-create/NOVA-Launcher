using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace NovaRobloxLauncher;

internal sealed record AssistantChatMessage(string Role, string Content);

internal static class OpenAiAssistantClient
{
    public const string Model = "gpt-6-luna";
    private static readonly Uri ResponsesEndpoint = new("https://api.openai.com/v1/responses");
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };

    private const string Instructions =
        "You are NOVA AI, a friendly and direct gaming companion inside the NOVA Launcher. " +
        "Help with Roblox settings, game strategies, troubleshooting, accessibility and creative ideas. " +
        "You are a separate assistant window, not part of Roblox. You cannot see the game screen, inspect the Roblox process, " +
        "read private account data or know the live game state. Never claim that you can. Only use information the player types. " +
        "Never ask for Roblox passwords, session cookies, authentication codes or API secrets. " +
        "Do not give exploit, cheat, client-tampering, DLL injection or anti-cheat bypass instructions. " +
        "Answer in the language used by the player. Keep answers useful and concise.";

    public static string BuildRequestJson(IEnumerable<AssistantChatMessage> messages)
    {
        var trimmed = messages
            .Where(m => !string.IsNullOrWhiteSpace(m.Content))
            .TakeLast(16)
            .Select(m => new { role = m.Role, content = m.Content })
            .ToArray();

        return JsonSerializer.Serialize(new
        {
            model = Model,
            instructions = Instructions,
            input = trimmed
        });
    }

    public static async Task<string> SendAsync(
        string apiKey,
        IReadOnlyList<AssistantChatMessage> messages,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Сначала добавь OpenAI API key в настройках NOVA AI.");
        if (messages.Count == 0)
            throw new ArgumentException("At least one message is required.", nameof(messages));

        using var request = new HttpRequestMessage(HttpMethod.Post, ResponsesEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = new StringContent(BuildRequestJson(messages), Encoding.UTF8, "application/json");

        using HttpResponseMessage response = await Http.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        string body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            string detail = TryReadError(body);
            throw new HttpRequestException(
                $"OpenAI API вернул {(int)response.StatusCode} ({response.ReasonPhrase}). {detail}");
        }

        string answer = ExtractOutputText(body);
        if (string.IsNullOrWhiteSpace(answer))
            throw new InvalidOperationException("OpenAI API вернул ответ без текстового содержимого.");
        return answer.Trim();
    }

    public static string ExtractOutputText(string json)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;

        if (root.TryGetProperty("output_text", out JsonElement direct)
            && direct.ValueKind == JsonValueKind.String
            && !string.IsNullOrWhiteSpace(direct.GetString()))
            return direct.GetString()!;

        var text = new StringBuilder();
        if (!root.TryGetProperty("output", out JsonElement output)
            || output.ValueKind != JsonValueKind.Array)
            return string.Empty;

        foreach (JsonElement item in output.EnumerateArray())
        {
            if (!item.TryGetProperty("type", out JsonElement itemType)
                || itemType.GetString() != "message"
                || !item.TryGetProperty("content", out JsonElement content)
                || content.ValueKind != JsonValueKind.Array)
                continue;

            foreach (JsonElement part in content.EnumerateArray())
            {
                if (part.TryGetProperty("type", out JsonElement partType)
                    && partType.GetString() == "output_text"
                    && part.TryGetProperty("text", out JsonElement partText)
                    && partText.ValueKind == JsonValueKind.String)
                {
                    if (text.Length > 0) text.AppendLine();
                    text.Append(partText.GetString());
                }
            }
        }
        return text.ToString();
    }

    private static string TryReadError(string json)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            if (document.RootElement.TryGetProperty("error", out JsonElement error)
                && error.TryGetProperty("message", out JsonElement message))
                return message.GetString() ?? string.Empty;
        }
        catch (JsonException) { }
        return string.Empty;
    }
}