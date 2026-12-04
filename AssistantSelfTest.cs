using System;
using System.Collections.Generic;
using System.IO;

namespace NovaRobloxLauncher;

internal static class AssistantSelfTest
{
    public static int Run()
    {
        var passed = new List<string>();
        var failed = new List<string>();
        string request = OpenAiAssistantClient.BuildRequestJson(new[]
        {
            new AssistantChatMessage("user", "Hello NOVA"),
            new AssistantChatMessage("assistant", "Hi!"),
            new AssistantChatMessage("user", "Help with settings")
        });
        Check(request.Contains("\"model\":\"gpt-6-luna\"", StringComparison.Ordinal),
            "Responses request uses the configured Luna model", passed, failed);
        Check(request.Contains("\"role\":\"user\"", StringComparison.Ordinal),
            "Chat history is serialized with explicit roles", passed, failed);
        Check(!request.Contains("screenshot", StringComparison.OrdinalIgnoreCase),
            "Assistant request contains no screen capture payload", passed, failed);

        string response = """
        {
          "output": [
            {
              "type": "message",
              "content": [
                { "type": "output_text", "text": "First line" },
                { "type": "output_text", "text": "Second line" }
              ]
            }
          ]
        }
        """;
        string text = OpenAiAssistantClient.ExtractOutputText(response);
        Check(text.Contains("First line", StringComparison.Ordinal) && text.Contains("Second line", StringComparison.Ordinal),
            "Responses API output text is extracted", passed, failed);

        string path = Path.Combine(Path.GetTempPath(), "NOVA-Assistant-Test.txt");
        var report = new List<string>
        {
            "NOVA AI overlay self-test",
            $"Passed: {passed.Count}",
            $"Failures: {failed.Count}",
            "No API key or network request was used during this test.",
            ""
        };
        report.AddRange(passed.ConvertAll(x => "PASS  " + x));
        report.AddRange(failed.ConvertAll(x => "FAIL  " + x));
        File.WriteAllLines(path, report);
        return failed.Count == 0 ? 0 : 1;
    }

    private static void Check(bool condition, string description, List<string> passed, List<string> failed)
    {
        if (condition) passed.Add(description);
        else failed.Add(description);
    }
}