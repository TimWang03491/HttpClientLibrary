# HttpClientLibrary 快速入門指南

## 1. 安裝與設定

### 在 Program.cs 中註冊服務

```csharp
var builder = WebApplication.CreateBuilder(args);

// 註冊 HttpService 
builder.Services.AddHttpClient<IHttpService, HttpService>();

var app = builder.Build();
```

## 2. 基本使用

### 簡單的 GET 請求

```csharp
public class UserService 
{ 
    private readonly IHttpService _httpService;

    public UserService(IHttpService httpService)
    {
        _httpService = httpService;
    }

    public async Task<User?> GetUserAsync(int id)
    {
        var response = await _httpService.GetAsync<User>(\$"https://api.example.com/users/{id}");
        return response.Success ? response.Data : null;
    }
}
```

### POST 請求建立資源

```csharp
public async Task<User?> CreateUserAsync(string name, string email) 
{ 
    var newUser = new { Name = name, Email = email };
    var response = await _httpService.PostAsync<object, User>("https://api.example.com/users", newUser);

    return response.Success ? response.Data : null;
}
```

## 3. 身份驗證

### Bearer Token

```csharp
var auth = AuthenticationOptions.CreateBearer("your-jwt-token");
var response = await _httpService.GetAsync<User>("https://api.example.com/me", authentication: auth);
```

### API Key

```csharp
var auth = AuthenticationOptions.CreateApiKey("your-api-key");
var response = await _httpService.GetAsync<Product[]>("https://api.example.com/products", authentication: auth);
```

### Basic Authentication

```csharp
var auth = AuthenticationOptions.CreateBasic("username", "password");
var response = await _httpService.PostAsync<object, LoginResponse>("https://api.example.com/login", new { Email = "user@example.com" }, authentication: auth);
```

## 4. 進階功能

### 自訂 Headers

```csharp
var headers = new Dictionary<string, string> 
{ 
    { "X-Custom-Header", "value" },
    { "Accept-Language", "zh-TW" }
};
var response = await _httpService.GetAsync<User>("https://api.example.com/users/1", headers: headers);
```

### 使用 CancellationToken

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var response = await _httpService.GetAsync<User[]>("https://api.example.com/users", cancellationToken: cts.Token);
```

## 5. 錯誤處理

```csharp
var response = await _httpService.GetAsync<User>("https://api.example.com/users/1");

if (response.Success)
{
    Console.WriteLine(\$"使用者: {response.Data?.Name}");
}
else 
{ 
    Console.WriteLine(\$"錯誤 ({response.StatusCode}): {response.Message}");
    Console.WriteLine(\$"原始回應: {response.RawContent}");
}
```

## 6. 完整範例

查看 `src/Examples/HttpServiceExamples.cs` 檔案以獲取更多詳細範例。
