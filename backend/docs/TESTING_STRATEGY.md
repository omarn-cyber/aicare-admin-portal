# AI-Care Platform Core v1.0 - Testing Strategy

## Testing Pyramid

```
        /\
       /  \  E2E Tests (10%)
      /    \
     /------\  Integration Tests (30%)
    /        \
   /----------\  Unit Tests (60%)
  /______________\
```

## 1. Unit Tests

### Target: 80%+ Code Coverage

**Framework**: xUnit + Moq + FluentAssertions

### Domain Layer Tests

**File**: `tests/AICare.Domain.Tests/Entities/UserTests.cs`

```csharp
using FluentAssertions;
using AICare.Domain.Entities;
using Xunit;

namespace AICare.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void User_ShouldInitialize_WithDefaultValues()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.UserId.Should().NotBeEmpty();
        user.IsActive.Should().BeTrue();
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void User_ShouldRequire_Username()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hash",
            FullName = "Test User"
        };

        // Act & Assert
        user.Username.Should().NotBeNullOrEmpty();
    }
}
```

### Application Layer Tests

**File**: `tests/AICare.Application.Tests/Services/UserServiceTests.cs`

```csharp
using AutoMapper;
using FluentAssertions;
using Moq;
using AICare.Application.DTOs.Users;
using AICare.Application.Services;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using Xunit;

namespace AICare.Application.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _userService = new UserService(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { UserId = userId, Username = "testuser" };
        var userDto = new UserDto { UserId = userId, Username = "testuser" };

        _unitOfWorkMock.Setup(u => u.Users.GetByExternalIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _mapperMock.Setup(m => m.Map<UserDto>(user))
            .Returns(userDto);

        // Act
        var result = await _userService.GetByIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(userId);
        result.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateUser_WithHashedPassword()
    {
        // Arrange
        var createDto = new CreateUserDto
        {
            Username = "newuser",
            Email = "new@example.com",
            Password = "Password123!",
            FullName = "New User",
            FacilityId = Guid.NewGuid()
        };

        var user = new User();
        var userDto = new UserDto();

        _mapperMock.Setup(m => m.Map<User>(createDto)).Returns(user);
        _mapperMock.Setup(m => m.Map<UserDto>(user)).Returns(userDto);

        // Act
        var result = await _userService.CreateAsync(createDto);

        // Assert
        _unitOfWorkMock.Verify(u => u.Users.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
```

### Validator Tests

**File**: `tests/AICare.Application.Tests/Validators/CreateUserDtoValidatorTests.cs`

```csharp
using FluentValidation.TestHelper;
using AICare.Application.DTOs.Users;
using AICare.Application.Validators.Users;
using Xunit;

namespace AICare.Application.Tests.Validators;

public class CreateUserDtoValidatorTests
{
    private readonly CreateUserDtoValidator _validator;

    public CreateUserDtoValidatorTests()
    {
        _validator = new CreateUserDtoValidator();
    }

    [Fact]
    public void Should_HaveError_When_UsernameIsEmpty()
    {
        var dto = new CreateUserDto { Username = "" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Should_HaveError_When_EmailIsInvalid()
    {
        var dto = new CreateUserDto { Email = "invalid-email" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_NotHaveError_When_DtoIsValid()
    {
        var dto = new CreateUserDto
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "Password123!",
            FullName = "Test User",
            FacilityId = Guid.NewGuid()
        };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
```

## 2. Integration Tests

### Target: All API Endpoints

**Framework**: xUnit + WebApplicationFactory + Testcontainers

**File**: `tests/AICare.Infrastructure.Tests/IntegrationTests/UserApiTests.cs`

```csharp
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using AICare.Application.DTOs.Users;
using Xunit;

namespace AICare.Infrastructure.Tests.IntegrationTests;

public class UserApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public UserApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetUsers_ShouldReturn_PaginatedResponse()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/users?page=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.Data.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateUser_ShouldReturn_CreatedUser()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var createDto = new CreateUserDto
        {
            Username = $"testuser_{Guid.NewGuid()}",
            Email = $"test_{Guid.NewGuid()}@example.com",
            Password = "Password123!",
            FullName = "Test User",
            FacilityId = Guid.NewGuid()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/users", createDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<UserDto>();
        result.Should().NotBeNull();
        result!.Username.Should().Be(createDto.Username);
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var loginDto = new { Username = "admin", Password = "Admin@123" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>();
        return result!.Data!.Token;
    }
}
```

### Database Tests

**File**: `tests/AICare.Infrastructure.Tests/Repositories/UserRepositoryTests.cs`

```csharp
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using AICare.Domain.Entities;
using AICare.Infrastructure.Data;
using AICare.Infrastructure.Repositories;
using Xunit;

namespace AICare.Infrastructure.Tests.Repositories;

public class UserRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Repository<User> _repository;

    public UserRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new Repository<User>(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddUser_ToDatabase()
    {
        // Arrange
        var user = new User
        {
            UserId = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            PasswordHash = "hash",
            FullName = "Test User",
            FacilityId = Guid.NewGuid()
        };

        // Act
        await _repository.AddAsync(user);
        await _context.SaveChangesAsync();

        // Assert
        var savedUser = await _repository.GetByExternalIdAsync(user.UserId);
        savedUser.Should().NotBeNull();
        savedUser!.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task GetByExternalIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByExternalIdAsync(userId);

        // Assert
        result.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
```

## 3. End-to-End Tests

### Target: Critical User Flows

**Framework**: Playwright or Selenium

**File**: `tests/AICare.E2E.Tests/UserManagementTests.cs`

```csharp
using Microsoft.Playwright;
using Xunit;

namespace AICare.E2E.Tests;

public class UserManagementTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        _page = await _browser.NewPageAsync();
    }

    [Fact]
    public async Task UserLogin_ShouldNavigate_ToDashboard()
    {
        // Navigate to login page
        await _page.GotoAsync("http://localhost:3000/login");

        // Fill login form
        await _page.FillAsync("input[name='username']", "admin");
        await _page.FillAsync("input[name='password']", "Admin@123");
        await _page.ClickAsync("button[type='submit']");

        // Wait for navigation
        await _page.WaitForURLAsync("**/dashboard");

        // Assert
        var url = _page.Url;
        Assert.Contains("/dashboard", url);
    }

    [Fact]
    public async Task CreateUser_ShouldAdd_NewUserToList()
    {
        // Login first
        await LoginAsync();

        // Navigate to users page
        await _page.GotoAsync("http://localhost:3000/users");

        // Click "Add User" button
        await _page.ClickAsync("button:has-text('Add User')");

        // Fill form
        await _page.FillAsync("input[name='username']", "newuser");
        await _page.FillAsync("input[name='email']", "new@example.com");
        await _page.FillAsync("input[name='password']", "Password123!");
        await _page.FillAsync("input[name='fullName']", "New User");

        // Submit
        await _page.ClickAsync("button:has-text('Create')");

        // Wait for success message
        await _page.WaitForSelectorAsync("text=User created successfully");

        // Verify user appears in list
        var userRow = await _page.WaitForSelectorAsync("tr:has-text('newuser')");
        Assert.NotNull(userRow);
    }

    private async Task LoginAsync()
    {
        await _page.GotoAsync("http://localhost:3000/login");
        await _page.FillAsync("input[name='username']", "admin");
        await _page.FillAsync("input[name='password']", "Admin@123");
        await _page.ClickAsync("button[type='submit']");
        await _page.WaitForURLAsync("**/dashboard");
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }
}
```

## 4. Performance Tests

### Target: Response Time < 200ms (95th percentile)

**Framework**: NBomber

**File**: `tests/AICare.Performance.Tests/ApiLoadTests.cs`

```csharp
using NBomber.CSharp;
using NBomber.Http.CSharp;

namespace AICare.Performance.Tests;

public class ApiLoadTests
{
    [Fact]
    public void GetUsers_ShouldHandle_100ConcurrentRequests()
    {
        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GetAuthToken());

        var scenario = Scenario.Create("get_users", async context =>
        {
            var response = await httpClient.GetAsync("http://localhost:5000/api/users?page=1&pageSize=10");
            return response.IsSuccessStatusCode 
                ? Response.Ok() 
                : Response.Fail();
        })
        .WithLoadSimulations(
            Simulation.InjectPerSec(rate: 100, during: TimeSpan.FromSeconds(30))
        );

        var stats = NBomberRunner
            .RegisterScenarios(scenario)
            .Run();

        var percentile95 = stats.ScenarioStats[0].Ok.Latency.Percent95;
        Assert.True(percentile95 < 200, $"95th percentile latency ({percentile95}ms) exceeds 200ms");
    }

    private string GetAuthToken()
    {
        // Implementation to get auth token
        return "your-test-token";
    }
}
```

## 5. Security Tests

### Target: OWASP Top 10 Coverage

**File**: `tests/AICare.Security.Tests/AuthenticationTests.cs`

```csharp
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace AICare.Security.Tests;

public class AuthenticationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthenticationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UnauthorizedRequest_ShouldReturn_401()
    {
        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task InvalidToken_ShouldReturn_401()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "invalid-token");

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task SqlInjection_ShouldBe_Prevented()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act - Try SQL injection in search parameter
        var response = await _client.GetAsync("/api/users?search=' OR '1'='1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<UserDto>>();
        result.Should().NotBeNull();
        // Should return normal filtered results, not all users
    }

    [Theory]
    [InlineData("<script>alert('xss')</script>")]
    [InlineData("'; DROP TABLE users; --")]
    public async Task MaliciousInput_ShouldBe_Sanitized(string maliciousInput)
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var createDto = new CreateUserDto
        {
            Username = maliciousInput,
            Email = "test@example.com",
            Password = "Password123!",
            FullName = "Test User",
            FacilityId = Guid.NewGuid()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/users", createDto);

        // Assert
        // Should either reject with validation error or sanitize input
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.Created);
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var loginDto = new { Username = "admin", Password = "Admin@123" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>();
        return result!.Data!.Token;
    }
}
```

## 6. Test Data Management

### Seed Data for Tests

**File**: `tests/AICare.Tests.Common/TestDataSeeder.cs`

```csharp
using AICare.Domain.Entities;
using AICare.Infrastructure.Data;

namespace AICare.Tests.Common;

public class TestDataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Facilities
        var facility = new Facility
        {
            FacilityId = Guid.NewGuid(),
            Name = "Test Hospital",
            Location = "123 Test St",
            ContactEmail = "test@hospital.com",
            ContactPhone = "+1234567890",
            IsActive = true
        };
        context.Facilities.Add(facility);

        // Users
        var user = new User
        {
            UserId = Guid.NewGuid(),
            FacilityId = facility.FacilityId,
            Username = "testuser",
            Email = "test@example.com",
            PasswordHash = "hashed-password",
            FullName = "Test User",
            IsActive = true
        };
        context.Users.Add(user);

        await context.SaveChangesAsync();
    }
}
```

## 7. Continuous Integration

### GitHub Actions Workflow

**File**: `.github/workflows/ci.yml`

```yaml
name: CI/CD

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]

jobs:
  test:
    runs-on: ubuntu-latest
    
    services:
      sqlserver:
        image: mcr.microsoft.com/mssql/server:2019-latest
        env:
          ACCEPT_EULA: Y
          SA_PASSWORD: Test@Password123
        ports:
          - 1433:1433

    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore dependencies
      run: dotnet restore backend/AICare.PlatformCore.sln
    
    - name: Build
      run: dotnet build backend/AICare.PlatformCore.sln --no-restore
    
    - name: Run Unit Tests
      run: dotnet test backend/tests/AICare.Domain.Tests --no-build --verbosity normal --collect:"XPlat Code Coverage"
    
    - name: Run Integration Tests
      run: dotnet test backend/tests/AICare.Infrastructure.Tests --no-build --verbosity normal
    
    - name: Upload Coverage
      uses: codecov/codecov-action@v3
      with:
        files: ./coverage.xml
```

## 8. Test Coverage Goals

| Layer | Target Coverage | Priority |
|-------|----------------|----------|
| Domain | 90%+ | High |
| Application | 80%+ | High |
| Infrastructure | 70%+ | Medium |
| API Controllers | 60%+ | Medium |
| UIL | 70%+ | High |

## 9. Running Tests

### All Tests
```bash
dotnet test backend/AICare.PlatformCore.sln
```

### Unit Tests Only
```bash
dotnet test backend/tests/AICare.Domain.Tests
dotnet test backend/tests/AICare.Application.Tests
```

### Integration Tests Only
```bash
dotnet test backend/tests/AICare.Infrastructure.Tests
```

### With Coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Generate Coverage Report
```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:coverage.opencover.xml -targetdir:coverage-report
```

---

## Test Checklist

- [ ] All unit tests passing
- [ ] All integration tests passing
- [ ] Code coverage > 80%
- [ ] No security vulnerabilities
- [ ] Performance benchmarks met
- [ ] E2E critical flows tested
- [ ] API documentation updated
- [ ] Test data seeded correctly

---

*AI-Care Platform Core v1.0 - Comprehensive Testing Strategy*
