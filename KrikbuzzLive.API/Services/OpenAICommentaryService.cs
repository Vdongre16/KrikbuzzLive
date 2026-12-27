
using System.Text;
using System.Text.Json;
using KrikbuzzLive.API.Model;

namespace KrikbuzzLive.API.Services
{
    public class OpenAICommentaryService
    {
        private readonly HttpClient _httpClient;

        public OpenAICommentaryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateCommentary(Ball ball)
        {
            var requestBody = new
            {
                model = "qwen2.5-coder-3b-instruct",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = """
                        You are a professional live cricket commentator.
                        Generate exactly one short and exciting commentary sentence.
                        Follow the supplied ball details exactly.
                        Never change the number of runs.
                        If Runs is 4, describe a boundary.
                        If Runs is 6, describe a six.
                        If IsWicket is true, describe a wicket.
                        Do not invent match facts.
                        """
                    },
                    new
                    {
                        role = "user",
                        content = $"""
                        Batsman: {ball.Batsman}
                        Bowler: {ball.Bowler}
                        Runs: {ball.Runs}
                        Extras: {ball.Extras}
                        IsWicket: {ball.IsWicket}
                        ExtraType: {ball.ExtraType}
                        """
                    }
                },
                temperature = 0.3,
                max_tokens = 100
            };

            var json = JsonSerializer.Serialize(requestBody);

            using var content = new StringContent(
                json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                "http://localhost:1234/v1/chat/completions",
                content);

            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(responseJson);

            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()?.Trim() ?? "Ball delivered!";
        }
    }
}
