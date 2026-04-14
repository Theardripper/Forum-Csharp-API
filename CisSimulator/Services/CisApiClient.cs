using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CisSimulator.Models;

namespace CisSimulator.Services
{
    public class CisApiClient
    {
        private readonly HttpClient _httpClient;
        private string? _authToken;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public CisApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public void SetAuthToken(string token)
        {
            _authToken = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public bool IsAuthenticated => !string.IsNullOrEmpty(_authToken);

        // ── Auth ────────────────────────────────────────────
        public async Task<LoginResponse?> LoginAsync(string username, string password)
        {
            var request = new LoginRequest { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
            }

            return null;
        }

        // ── Topics ──────────────────────────────────────────
        public async Task<TopicResponse?> CreateTopicAsync(string title, string description)
        {
            var body = new { Title = title, Description = description };
            var response = await _httpClient.PostAsJsonAsync("/topics", body);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TopicResponse>(JsonOptions);
            }

            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Falha ao criar tópico: {response.StatusCode} - {error}");
        }

        public async Task<List<TopicResponse>> GetTopicsAsync(int page = 0, int size = 50)
        {
            var response = await _httpClient.GetAsync($"/topics?page={page}&size={size}");

            if (response.IsSuccessStatusCode)
            {
                var pageResult = await response.Content
                    .ReadFromJsonAsync<PageResponse<TopicResponse>>(JsonOptions);
                return pageResult?.Content ?? new List<TopicResponse>();
            }

            return new List<TopicResponse>();
        }

        // ── Ideas ───────────────────────────────────────────
        public async Task<IdeaResponse?> CreateIdeaAsync(long topicId, string content)
        {
            var body = new { Content = content };
            var response = await _httpClient.PostAsJsonAsync($"/topics/{topicId}/ideas", body);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<IdeaResponse>(JsonOptions);
            }

            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Falha ao criar ideia: {response.StatusCode} - {error}");
        }

        public async Task<List<IdeaResponse>> GetIdeasAsync(long topicId)
        {
            var response = await _httpClient.GetAsync($"/topics/{topicId}/ideas");

            if (response.IsSuccessStatusCode)
            {
                var ideas = await response.Content
                    .ReadFromJsonAsync<List<IdeaResponse>>(JsonOptions);
                return ideas ?? new List<IdeaResponse>();
            }

            return new List<IdeaResponse>();
        }

        // ── Votes ───────────────────────────────────────────
        public async Task<bool> VoteAsync(long ideaId)
        {
            var response = await _httpClient.PostAsync($"/api/ideas/{ideaId}/votes", null);
            return response.IsSuccessStatusCode;
        }
    }
}
