using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using EmberATMReconMobile.Models;
using EmberATMReconMobile.Services;

using Log = Serilog.Log;

namespace EmberATMReconMobile.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly EncryptionService _encryptionService;
    private readonly TokenService _tokenService;
    private readonly UserSessionService _sessionService;

    public ApiService(
        HttpClient httpClient,
        EncryptionService encryptionService,
        TokenService tokenService,
        UserSessionService sessionService)
    {
        _httpClient = httpClient;
        _encryptionService = encryptionService;
        _tokenService = tokenService;
        _sessionService = sessionService;
    }

    // =====================================================
    // GET REQUEST
    // =====================================================

    public async Task<string> GetAsync(string endpoint)
    {
        return await SendAsync(
            HttpMethod.Get,
            endpoint);
    }

    // =====================================================
    // POST REQUEST
    // =====================================================

    public async Task<string> PostAsync<T>(
        string endpoint,
        T requestData)
    {
        return await SendAsync(
            HttpMethod.Post,
            endpoint,
            requestData);
    }

    // =====================================================
    // PUT REQUEST
    // =====================================================

    public async Task<string> PutAsync<T>(
        string endpoint,
        T requestData)
    {
        return await SendAsync(
            HttpMethod.Put,
            endpoint,
            requestData);
    }

    // =====================================================
    // DELETE REQUEST
    // =====================================================

    public async Task<string> DeleteAsync(string endpoint)
    {
        return await SendAsync(
            HttpMethod.Delete,
            endpoint);
    }

    // =====================================================
    // COMMON API REQUEST METHOD
    // =====================================================

    private async Task<string> SendAsync(
        HttpMethod method,
        string endpoint,
        object? requestData = null)
    {
        // Retrieve saved Access Token
        string? accessToken =
            await _tokenService.GetAccessTokenAsync();

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new AuthenticationException(
            "Your session is not available. Please login again.");
        }

        // Construct HTTP request
        using var request = new HttpRequestMessage(
            method,
            endpoint);

        // Attach Bearer Token
        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                accessToken);

        // Add User-Agent
        request.Headers.UserAgent.ParseAdd(
            "EmberATMReconMobile/1.0");

        // =================================================
        // ENCRYPT REQUEST BODY
        // =================================================

        if (requestData != null)
        {
            // Convert object to JSON
            string json =
                JsonSerializer.Serialize(requestData);

            // Match existing Angular interceptor
            json = new string(
                json.Select(
                    c => c <= 127 ? c : ' ')
                .ToArray());

            // Encrypt JSON
            string encryptedRequest =
                _encryptionService.Encrypt(json);

            // Attach encrypted content
            request.Content = new StringContent(
                encryptedRequest,
                Encoding.UTF8,
                "application/json");
        }

        Log.Information(
            "API Request: {Method} {Endpoint}",
            method.Method,
            endpoint);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            // =============================================
            // SEND REQUEST
            // =============================================

            using var response =
                await _httpClient.SendAsync(request);

            stopwatch.Stop();

            Log.Information(
                "API Response: {Method} {Endpoint}, " +
                "HTTP Status: {StatusCode}, Duration: {Duration}ms",
                method.Method,
                endpoint,
                (int)response.StatusCode,
                stopwatch.ElapsedMilliseconds);

            // Read response
            string responseBody =
                await response.Content.ReadAsStringAsync();

            // =============================================
            // DECRYPT RESPONSE
            // =============================================

            string decryptedResponse;

            if (string.IsNullOrWhiteSpace(responseBody))
            {
                decryptedResponse = "";
            }
            else
            {
                try
                {
                    // Remove optional JSON string quotes
                    string encryptedText =
                        responseBody.Trim();

                    if (encryptedText.StartsWith("\""))
                    {
                        encryptedText =
                            JsonSerializer.Deserialize<string>(
                                encryptedText) ?? "";
                    }

                    decryptedResponse =
                        _encryptionService.Decrypt(
                            encryptedText);
                    try
                    {
                        using var document =
                            System.Text.Json.JsonDocument.Parse(decryptedResponse);

                        var root = document.RootElement;

                        if (root.ValueKind ==
                            System.Text.Json.JsonValueKind.Object &&
                            root.TryGetProperty("statusCode", out var status))
                        {
                            if (status.ValueKind ==
                                    System.Text.Json.JsonValueKind.Number &&
                                status.TryGetInt32(out int apiStatus) &&
                                apiStatus == 100)
                            {
                                throw new AuthenticationException(
                                    "Your session has expired. Please login again.");
                            }
                        }

                        /*
                        if (root.ValueKind == JsonValueKind.Object && 
                            root.TryGetProperty("statusCode", out var status) &&
                            status.TryGetInt32(out int apiStatus))
                        {
                            if (apiStatus == 100)
                            {
                                string errorMessage =
                                    root.TryGetProperty("error", out var error)
                                        ? error.GetString() ?? "Operation failed."
                                        : "Operation failed.";

                                throw new ApiBusinessException(errorMessage);
                            }
                        }
                        */
                    }
                    catch (System.Text.Json.JsonException)
                    {
                        // Some API responses may not be JSON.
                        // Leave normal response handling unchanged.
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(
                        ex,
                        "Response decryption failed for {Endpoint}",
                        endpoint);

                    throw new InvalidOperationException(
                        "Unable to decrypt API response.",
                        ex);
                }
            }

            // =============================================
            // HANDLE HTTP ERRORS
            // =============================================

            if (!response.IsSuccessStatusCode)
            {
                Log.Warning(
                    "API failed: {Endpoint}, HTTP {StatusCode}",
                    endpoint,
                    (int)response.StatusCode);

                if (response.StatusCode ==
                    HttpStatusCode.Unauthorized)
                {
                    throw new AuthenticationException(
                    "Your session has expired. Please login again.");
                }

                throw new HttpRequestException(
                    $"API failed with HTTP " +
                    $"{(int)response.StatusCode}: " +
                    $"{response.ReasonPhrase}",
                    null,
                    response.StatusCode);
            }

            Log.Debug(
                "API response decrypted successfully: {Endpoint}",
                endpoint);

            return decryptedResponse;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            Log.Error(
                ex,
                "API request failed: {Method} {Endpoint}",
                method.Method,
                endpoint);

            throw;
        }
    }

    // =====================================================
    // GET ATM LIST USING SAVED USERID
    // =====================================================

    public async Task<string> GetCbrentryAtmListAsync()
    {
        // Retrieve saved UserID
        string? userId =
            await _sessionService.GetUserIdAsync();

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException(
                "User session not found. Please login again.");
        }

        // Construct API endpoint
        string endpoint =
            $"GetCbrentryAtmListByUser/" +
            $"{Uri.EscapeDataString(userId)}";

        // Call common GET method
        string response =
            await GetAsync(endpoint);

#if DEBUG
        Debug.WriteLine(
            "========== ATM LIST RESPONSE ==========");

        Debug.WriteLine(response);

        Debug.WriteLine(
            "=======================================");
#endif

        return response;
    }


    public async Task<List<string>> SearchTerminalIDsAsync(string prefix)
    {
        string endpoint =
            $"SearchTerminalIDs/{Uri.EscapeDataString(prefix)}";

        string response = await GetAsync(endpoint);

        using var document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        int statusCode =
            root.GetProperty("statusCode").GetInt32();

        if (statusCode != 200)
        {
            throw new Exception(
                root.GetProperty("error").GetString());
        }

        JsonElement listOutput =
            root.GetProperty("listOutput");

        var terminalIds = new List<string>();

        if (listOutput.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in listOutput.EnumerateArray())
            {
                // Assumes each item contains ATMID
                if (item.TryGetProperty("ATMID", out var atmId))
                {
                    string? value = atmId.GetString();

                    if (!string.IsNullOrWhiteSpace(value))
                        terminalIds.Add(value);
                }
            }
        }

        return terminalIds;
    }

    public async Task<AtmDetails?> GetCbrentryAtmIDAsync(
    string terminalId)
    {
        string endpoint =
            $"GetCbrentryAtmListByID/{Uri.EscapeDataString(terminalId)}";

        string response = await GetAsync(endpoint);

        using var document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        int statusCode =
            root.GetProperty("statusCode").GetInt32();

        if (statusCode != 200)
        {
            throw new Exception(
                root.GetProperty("error").GetString());
        }

        JsonElement listOutput =
            root.GetProperty("listOutput");

        if (listOutput.ValueKind != JsonValueKind.Array ||
            listOutput.GetArrayLength() == 0)
        {
            return null;
        }

        return JsonSerializer.Deserialize<AtmDetails>(
            listOutput[0].GetRawText(),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }



    public async Task<List<Chart2PieChart>> GetChart2PieChartDataAsync(int ChartNo)
    {
        string endpoint =
            $"GetChart/{Uri.EscapeDataString(ChartNo.ToString())}";

        string response = await GetAsync(endpoint);

        using var document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        int statusCode =
            root.GetProperty("statusCode").GetInt32();

        if (statusCode != 200)
        {
            throw new Exception(
                root.GetProperty("error").GetString());
        }

        JsonElement listOutput =
            root.GetProperty("listOutput");

        var chartData = new List<Chart2PieChart>();

        if (listOutput.ValueKind != JsonValueKind.Array ||
            listOutput.GetArrayLength() == 0)
        {
            return chartData;
        }

        return JsonSerializer.Deserialize<List<Chart2PieChart>>(
            listOutput.GetRawText(),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
            }) ?? chartData;
    }

    public async Task<List<Chart3LineChart>> GetChart3LineChartDataAsync(int ChartNo)
    {
        string endpoint =
            $"GetChart/{Uri.EscapeDataString(ChartNo.ToString())}";

        string response = await GetAsync(endpoint);

        using var document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        int statusCode =
            root.GetProperty("statusCode").GetInt32();

        if (statusCode != 200)
        {
            throw new Exception(
                root.GetProperty("error").GetString());
        }

        JsonElement listOutput =
            root.GetProperty("listOutput");

        var chartData = new List<Chart3LineChart>();

        if (listOutput.ValueKind != JsonValueKind.Array ||
            listOutput.GetArrayLength() == 0)
        {
            return chartData;
        }

        return JsonSerializer.Deserialize<List<Chart3LineChart>>(
            listOutput.GetRawText(),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
            }) ?? chartData;
    }

    public async Task<List<Chart1BarChart>> GetChart1BarChartDataAsync(int ChartNo)
    {
        string endpoint =
            $"GetChart/{Uri.EscapeDataString(ChartNo.ToString())}";

        string response = await GetAsync(endpoint);

        using var document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        int statusCode =
            root.GetProperty("statusCode").GetInt32();

        if (statusCode != 200)
        {
            throw new Exception(
                root.GetProperty("error").GetString());
        }

        JsonElement listOutput =
            root.GetProperty("listOutput");

        var chartData = new List<Chart1BarChart>();

        if (listOutput.ValueKind != JsonValueKind.Array ||
            listOutput.GetArrayLength() == 0)
        {
            return chartData;
        }

        return JsonSerializer.Deserialize<List<Chart1BarChart>>(
            listOutput.GetRawText(),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
            }) ?? chartData;
    }



}