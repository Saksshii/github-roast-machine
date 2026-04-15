using Microsoft.AspNetCore.Mvc;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RoastController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public RoastController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        /// <summary>
        /// Get a hilarious roast of a GitHub user based on their public repositories
        /// </summary>
        /// <param name="username">The GitHub username to roast</param>
        /// <returns>A RoastResponse containing roasts and statistics about the user's repos</returns>
        /// <response code="200">Successfully generated roasts for the user</response>
        /// <response code="400">Invalid username or user not found on GitHub</response>
        [HttpGet("{username}")]
        public async Task<ActionResult<RoastResponse>> GetRoast(string username)
        {
            try
            {
                var roast = await _gitHubService.RoastUserAsync(username);
                return Ok(roast);
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse { Error = ex.Message });
            }
        }

        /// <summary>
        /// Health check endpoint to verify the API is running
        /// </summary>
        /// <returns>API status message</returns>
        /// <response code="200">API is running successfully</response>
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new HealthResponse { Status = "API is running! 🚀" });
        }
    }

    /// <summary>
    /// Error response model
    /// </summary>
    public class ErrorResponse
    {
        public string Error { get; set; }
    }

    /// <summary>
    /// Health check response model
    /// </summary>
    public class HealthResponse
    {
        public string Status { get; set; }
    }
}
