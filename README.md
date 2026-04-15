# 🏆 GitHub Roast Machine - ASP.NET Core API

A humorous REST API that fetches GitHub user repositories and generates funny roasts based on their coding habits.

## Project Structure

```
MyApp/
├── Controllers/
│   └── RoastController.cs      # REST API endpoints
├── Models/
│   ├── Repository.cs           # GitHub repo data model
│   └── RoastResponse.cs         # API response model
├── Services/
│   └── GitHubService.cs         # GitHub API integration
├── Program.cs                   # ASP.NET Core setup
└── MyApp.csproj                 # Project configuration
```

## Features

✅ **Controllers** - REST API endpoints for roasting GitHub users  
✅ **Models** - Repository and RoastResponse data classes  
✅ **Services** - Dependency-injected GitHubService for API calls  
✅ **REST API** - Call endpoints to fetch GitHub data and generate roasts  
✅ **JSON Parsing** - Uses System.Text.Json for GitHub API responses  
✅ **Error Handling** - Graceful error responses for invalid users  

## API Endpoints

### Health Check
```
GET /api/roast/health
```
Response: `{"status":"API is running! 🚀"}`

### Get Roast
```
GET /api/roast/{username}
```
Response:
```json
{
  "username": "torvalds",
  "totalRepos": 11,
  "totalStars": 228938,
  "averageStarsPerRepo": 21885.5,
  "roasts": [
    "😂 torvalds maintains 11 public repos. That's... ambitious!",
    "😂 Found 1 project(s) with suspicious names: 'test-tlb'. Looks like the cleanup folder!",
    "😂 'linux' has 228938 stars. I guess torvalds's fans have low standards!",
    "😂 Average 21885.5 stars per repo. torvalds's coding journey is... humble!",
    "✨ That's all for now, torvalds! Keep coding! ✨"
  ]
}
```

## Running the Application

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

The API will start at `http://localhost:5000`

### Test with curl
```bash
# Health check
curl http://localhost:5000/api/roast/health

# Roast a GitHub user
curl http://localhost:5000/api/roast/torvalds
curl http://localhost:5000/api/roast/gvanrossum
curl http://localhost:5000/api/roast/octocat
```

## Roast Types

The API generates roasts in these categories:

1. **Repository Count** - Comments on total number of public repos
2. **Suspicious Names** - Flags projects named "test", "demo", "temp", etc.
3. **Top Projects** - Roasts the most-starred project
4. **Average Stats** - Calculates average stars per repo
5. **Naming Patterns** - Mocks oddly named projects

## Technology Stack

- **Framework**: ASP.NET Core 9.0 (Web API)
- **Language**: C# with nullable reference types
- **HTTP**: HttpClient for GitHub REST API
- **Serialization**: System.Text.Json
- **Dependency Injection**: Built-in ASP.NET Core DI
