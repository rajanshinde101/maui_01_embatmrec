using System.Text;
using System.Text.Json;
using EmberATMReconMobile.Models;
using System.Diagnostics;
namespace EmberATMReconMobile.Services;
using Log =Serilog.Log;

#if ANDROID
using Android.Util;
#endif

public class AuthenticationService
{
    private readonly HttpClient _httpClient;
    private readonly EncryptionService _encryption;

    public AuthenticationService(
        HttpClient httpClient,
        EncryptionService encryption)
    {
        _httpClient = httpClient;
        _encryption = encryption;
    }

    public async Task<JsonElement> LoginAsync(
        string userId,
        string password)
    {
        var request = new LoginRequest
        {
            UserID = userId,
            Password = password,
            Token = Guid.NewGuid().ToString("N"),
            multilogin = "",
            UserGroup = null
        };

        string json = JsonSerializer.Serialize(request);

        // Match Angular interceptor's non-ASCII replacement.
        json = new string(json.Select(
            c => c <= 127 ? c : ' ').ToArray());

        string encryptedPayload =
            _encryption.Encrypt(json);

        using var content = new StringContent(
            encryptedPayload,
            Encoding.UTF8,
            "application/json");
        
        using var requestMessage = new HttpRequestMessage(
            HttpMethod.Post,
            ApiConfiguration.LoginEndpoint);

        requestMessage.Content = content;

        requestMessage.Headers.UserAgent.ParseAdd(
            "EmberATMReconMobile/1.0");

        
        
        string requestUrl = new Uri(
                _httpClient.BaseAddress!,
                ApiConfiguration.LoginEndpoint
            ).ToString();

        System.Diagnostics.Debug.WriteLine(
            "Calling API: " + requestUrl);

        
        
        using var response =
        await _httpClient.SendAsync(requestMessage);

        string responseBody =
            await response.Content.ReadAsStringAsync();



        if (!response.IsSuccessStatusCode)
        {
            string decryptedError;

            try
            {
                decryptedError = _encryption.Decrypt(
                    responseBody.Trim().Trim('"'));
            }
            catch (Exception ex)
            {
                decryptedError =
                    "Unable to decrypt response: " +
                    ex.Message;
            }

            throw new Exception(
                $"HTTP Status: {(int)response.StatusCode}\n" +
                $"Reason: {response.ReasonPhrase}\n" +
                $"Decrypted Response: {decryptedError}"
            );
        }

        string decryptedResponse =
            _encryption.Decrypt(responseBody);

       Log.Information("Writing Decrypted Response");
       Log.Information(decryptedResponse);

        Debug.WriteLine("TEST DEBUG MESSAGE");

        Console.WriteLine("TEST CONSOLE MESSAGE");

        #if ANDROID
        Log.Debug("ProductDemo", "TEST ANDROID MESSAGE");
        #endif
        Debug.WriteLine("========== LOGIN API RESPONSE ==========");
        Debug.WriteLine(decryptedResponse);
        Debug.WriteLine("========================================");


        response.EnsureSuccessStatusCode();


        using var document =
            JsonDocument.Parse(decryptedResponse);

        return document.RootElement.Clone();
    }
}