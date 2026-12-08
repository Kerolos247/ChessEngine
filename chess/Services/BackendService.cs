using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.AspNetCore.SignalR.Client;
using chess.Models;

namespace chess.Services;

public class BackendService
{
    public static BackendService Instance { get; } = new BackendService();

    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private HubConnection? _sessionHubConnection;
    private bool _isHandlingForceLogout;

    public const string DefaultBaseUrl = "http://localhost:5000";

    public string? JwtToken { get; private set; }
    public Guid? CurrentUserId { get; private set; }
    public string? CurrentUsername { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(JwtToken);

    public BackendService(string baseUrl = DefaultBaseUrl)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public void SetAuthSession(string token, Guid? userId, string? username)
    {
        JwtToken = token;
        CurrentUserId = userId;
        CurrentUsername = username;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public void ClearSession()
    {
        JwtToken = null;
        CurrentUserId = null;
        CurrentUsername = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task DisconnectSessionHubAsync()
    {
        if (_sessionHubConnection != null)
        {
            var connectionToClose = _sessionHubConnection;
            _sessionHubConnection = null;

            try
            {
                await connectionToClose.StopAsync();
                await connectionToClose.DisposeAsync();
            }
            catch
            {
            }
        }
    }

    public async Task ConnectSessionHubAsync()
    {
        if (string.IsNullOrEmpty(JwtToken))
        {
            return;
        }

        await DisconnectSessionHubAsync();

        _sessionHubConnection = new HubConnectionBuilder()
            .WithUrl($"{DefaultBaseUrl}/gameHub", options =>
            {
                options.AccessTokenProvider = () => Task.FromResult<string?>(JwtToken);
            })
            .WithAutomaticReconnect()
            .Build();

        RegisterForceLogoutHandler(_sessionHubConnection);

        try
        {
            await _sessionHubConnection.StartAsync();
        }
        catch
        {
        }
    }

    public void RegisterForceLogoutHandler(HubConnection hubConnection)
    {
        hubConnection.On<string>("ForceLogout", (message) =>
        {
            Application.Current.Dispatcher.Invoke(async () =>
            {
                if (_isHandlingForceLogout)
                    return;

                _isHandlingForceLogout = true;

                try
                {
                    MessageBox.Show(message, "Session Terminated", MessageBoxButton.OK, MessageBoxImage.Warning);

                    ClearSession();

                    try
                    {
                        await hubConnection.StopAsync();
                        await hubConnection.DisposeAsync();
                    }
                    catch
                    {
                    }

                    if (_sessionHubConnection != null && !ReferenceEquals(_sessionHubConnection, hubConnection))
                    {
                        try
                        {
                            await _sessionHubConnection.StopAsync();
                            await _sessionHubConnection.DisposeAsync();
                        }
                        catch
                        {
                        }
                    }
                    _sessionHubConnection = null;

                    NavigateMainWindowToLoginPage();
                }
                finally
                {
                    _isHandlingForceLogout = false;
                }
            });
        });
    }

    private static void NavigateMainWindowToLoginPage()
    {
        var mainWindow = Application.Current.MainWindow;
        if (mainWindow is NavigationWindow navWin)
        {
            navWin.Navigate(new LoginPage());
            return;
        }

        if (mainWindow?.Content is Frame rootFrame)
        {
            rootFrame.Navigate(new LoginPage());
            return;
        }

        if (mainWindow?.Content is Page currentPage && currentPage.NavigationService != null)
        {
            currentPage.NavigationService.Navigate(new LoginPage());
            return;
        }

        if (mainWindow != null)
        {
            mainWindow.Content = new LoginPage();
        }
    }

    public async Task<AuthResponseDto> SignupAsync(string username, string email, string password)
    {
        try
        {
            var payload = new SignupRequestDto(username, email, password);
            var response = await _httpClient.PostAsJsonAsync("/api/auth/signup", payload);
            var authResult = await response.Content.ReadFromJsonAsync<AuthResponseDto>(_jsonOptions);

            if (authResult != null && authResult.Succeeded && !string.IsNullOrEmpty(authResult.Token))
            {
                SetAuthSession(authResult.Token, authResult.UserId, authResult.Username ?? username);
                await ConnectSessionHubAsync();
                return authResult;
            }

            return authResult ?? new AuthResponseDto(false, ErrorMessage: $"Signup failed ({(int)response.StatusCode}).");
        }
        catch (Exception ex)
        {
            return new AuthResponseDto(false, ErrorMessage: $"Cannot connect to server: {ex.Message}");
        }
    }

    public async Task<AuthResponseDto> LoginAsync(string usernameOrEmail, string password)
    {
        try
        {
            var payload = new LoginRequestDto(usernameOrEmail, password);
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", payload);
            var authResult = await response.Content.ReadFromJsonAsync<AuthResponseDto>(_jsonOptions);

            if (authResult != null && authResult.Succeeded && !string.IsNullOrEmpty(authResult.Token))
            {
                SetAuthSession(authResult.Token, authResult.UserId, authResult.Username ?? usernameOrEmail);
                await ConnectSessionHubAsync();
                return authResult;
            }

            return authResult ?? new AuthResponseDto(false, ErrorMessage: "Invalid username or password.");
        }
        catch (Exception ex)
        {
            return new AuthResponseDto(false, ErrorMessage: $"Cannot connect to server: {ex.Message}");
        }
    }

    public async Task<PagedMatchesResponseDto> GetUserMatchesPagedAsync(int pageNumber = 1, int pageSize = 20)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/matches/history?pageNumber={pageNumber}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
                response = await _httpClient.GetAsync($"/api/matches/my-history?pageNumber={pageNumber}&pageSize={pageSize}");

            if (!response.IsSuccessStatusCode)
                return new PagedMatchesResponseDto(new List<MatchResponseDto>(), pageNumber, pageSize, 0, 1, false, false);

            var pagedMatches = await response.Content.ReadFromJsonAsync<PagedMatchesResponseDto>(_jsonOptions);
            if (pagedMatches != null && pagedMatches.Items != null)
                return pagedMatches;

            return new PagedMatchesResponseDto(new List<MatchResponseDto>(), pageNumber, pageSize, 0, 1, false, false);
        }
        catch
        {
            return new PagedMatchesResponseDto(new List<MatchResponseDto>(), pageNumber, pageSize, 0, 1, false, false);
        }
    }

    public async Task<List<MatchResponseDto>> GetUserMatchesAsync()
    {
        var paged = await GetUserMatchesPagedAsync(1, 20);
        return paged.Items;
    }

    public async Task<List<SolvedPuzzleItemDto>> GetSolvedPuzzlesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/puzzles/solved");
            if (!response.IsSuccessStatusCode)
                return new List<SolvedPuzzleItemDto>();

            var puzzles = await response.Content.ReadFromJsonAsync<List<SolvedPuzzleItemDto>>(_jsonOptions);
            return puzzles ?? new List<SolvedPuzzleItemDto>();
        }
        catch
        {
            return new List<SolvedPuzzleItemDto>();
        }
    }

    public async Task<UnsolvedPuzzleResponseDto?> GetRandomUnsolvedPuzzleAsync()
    {
        var response = await _httpClient.GetAsync("/api/puzzles/random-unsolved");
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<UnsolvedPuzzleResponseDto>(_jsonOptions);
    }

    public async Task<bool> MarkPuzzleAsSolvedAsync(Guid puzzleId)
    {
        var response = await _httpClient.PostAsync($"/api/puzzles/{puzzleId}/solve", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RecordMatchAsync(string result, string mode)
    {
        try
        {
            var payload = new CreateMatchRequestDto(result, mode);
            var response = await _httpClient.PostAsJsonAsync("/api/matches", payload);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
