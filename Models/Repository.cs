using System.Text.Json.Serialization;

namespace MyApp.Models
{
    /// <summary>
    /// GitHub repository data model
    /// </summary>
    public class Repository
    {
        /// <summary>
        /// Repository name
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Number of stars (watchers count)
        /// </summary>
        [JsonPropertyName("watchers_count")]
        public int Stars { get; set; }

        /// <summary>
        /// Number of repository forks
        /// </summary>
        [JsonPropertyName("forks_count")]
        public int Forks { get; set; }

        /// <summary>
        /// Repository description
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Primary programming language used
        /// </summary>
        [JsonPropertyName("language")]
        public string Language { get; set; }
    }
}
