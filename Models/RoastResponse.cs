namespace MyApp.Models
{
    /// <summary>
    /// Response model containing roasts and statistics about a GitHub user
    /// </summary>
    public class RoastResponse
    {
        /// <summary>
        /// The GitHub username that was roasted
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Total number of public repositories
        /// </summary>
        public int TotalRepos { get; set; }

        /// <summary>
        /// Total number of stars across all repositories
        /// </summary>
        public int TotalStars { get; set; }

        /// <summary>
        /// Average number of stars per repository
        /// </summary>
        public double AverageStarsPerRepo { get; set; }

        /// <summary>
        /// List of humorous roasts based on the user's coding habits
        /// </summary>
        public List<string> Roasts { get; set; } = new();
    }
}
