using System.Text.Json;
using MyApp.Models;

namespace MyApp.Services
{
    public interface IGitHubService
    {
        Task<RoastResponse> RoastUserAsync(string username);
    }

    public class GitHubService : IGitHubService
    {
        private readonly HttpClient _httpClient;
        private const string GitHubApiUrl = "https://api.github.com";

        public GitHubService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "GitHubRoastMachine");
        }

        public async Task<RoastResponse> RoastUserAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty");

            try
            {
                string url = $"{GitHubApiUrl}/users/{username}/repos";
                var response = await _httpClient.GetAsync(url);

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    throw new Exception($"User '{username}' not found on GitHub");

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Failed to fetch repos: {response.StatusCode}");

                string jsonContent = await response.Content.ReadAsStringAsync();
                var repos = JsonSerializer.Deserialize<List<Repository>>(jsonContent, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                if (repos.Count == 0)
                    return new RoastResponse 
                    { 
                        Username = username, 
                        Roasts = new() { $"⚠️  {username} has no public repositories. Wow, staying mysterious!" }
                    };

                return GenerateRoasts(username, repos);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching GitHub data: {ex.Message}");
            }
        }

        private RoastResponse GenerateRoasts(string username, List<Repository> repos)
        {
            var roasts = new List<string>();
            int totalRepos = repos.Count;
            int totalStars = repos.Sum(r => r.Stars);
            double avgStars = totalRepos > 0 ? (double)totalStars / totalRepos : 0;

            // Roast 1: Repository Count
            if (totalRepos == 1)
                roasts.Add($"😂 {username} has {totalRepos} public repo. One shot to impress, huh?");
            else if (totalRepos > 50)
                roasts.Add($"😂 {username} has {totalRepos} public repos. Quantity over quality, I see!");
            else
                roasts.Add($"😂 {username} maintains {totalRepos} public repos. That's... ambitious!");

            // Roast 2: Suspicious Project Names
            var suspiciousNames = repos
                .Where(r => r.Name.ToLower().Contains("test") ||
                           r.Name.ToLower().Contains("demo") ||
                           r.Name.ToLower().Contains("temp") ||
                           r.Name.ToLower().Contains("tmp"))
                .ToList();

            if (suspiciousNames.Count > 0)
            {
                string names = string.Join(", ", suspiciousNames.Select(r => $"'{r.Name}'"));
                roasts.Add($"😂 Found {suspiciousNames.Count} project(s) with suspicious names: {names}. Looks like the cleanup folder!");
            }

            // Roast 3: Most Starred Project
            var topRepo = repos.OrderByDescending(r => r.Stars).FirstOrDefault();
            if (topRepo != null)
            {
                if (topRepo.Stars > 100)
                    roasts.Add($"😂 '{topRepo.Name}' has {topRepo.Stars} stars. I guess {username}'s fans have low standards!");
                else if (topRepo.Stars > 0)
                    roasts.Add($"😂 Best project '{topRepo.Name}' has only {topRepo.Stars} stars. The bar is VERY low!");
                else
                    roasts.Add($"😂 Even the best project '{topRepo.Name}' has 0 stars. That's rough!");
            }

            // Roast 4: Average Stars
            roasts.Add($"😂 Average {avgStars:F1} stars per repo. {username}'s coding journey is... humble!");

            // Roast 5: Odd Naming
            var oddNames = repos
                .Where(r => r.Name.Length > 30 || r.Name.Length < 3)
                .ToList();

            if (oddNames.Count > 0)
                roasts.Add($"😂 {oddNames.Count} project(s) have oddly long or short names. Naming things is hard, isn't it?");

            roasts.Add($"✨ That's all for now, {username}! Keep coding! ✨");

            return new RoastResponse
            {
                Username = username,
                TotalRepos = totalRepos,
                TotalStars = totalStars,
                AverageStarsPerRepo = avgStars,
                Roasts = roasts
            };
        }
    }
}
