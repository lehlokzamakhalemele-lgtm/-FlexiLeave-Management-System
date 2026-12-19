
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using LeaveManagement.Models;
using Microsoft.Extensions.Configuration;

namespace LeaveManagement.Services
{
    public class FirebaseAuthService
    {
        private readonly string _apiKey;
        private readonly HttpClient _http;

        public FirebaseAuthService(IConfiguration cfg)
        {
            _apiKey = cfg["Firebase:ApiKey"] ?? throw new System.ArgumentNullException("Firebase:ApiKey missing");
            _http = new HttpClient();
        }

        public async Task<FirebaseAuthResponse?> SignInAsync(string email, string password)
        {
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={_apiKey}";
            var body = JsonConvert.SerializeObject(new { email, password, returnSecureToken = true });
            var res = await _http.PostAsync(url, new StringContent(body, Encoding.UTF8, "application/json"));
            if (!res.IsSuccessStatusCode) return null;
            var text = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<FirebaseAuthResponse>(text);
        }

        public async Task<bool> SendPasswordResetEmailAsync(string email)
        {
            try
            {
                var url = $"https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode?key={_apiKey}";
                var body = JsonConvert.SerializeObject(new
                {
                    requestType = "PASSWORD_RESET",
                    email = email
                });

                var res = await _http.PostAsync(url, new StringContent(body, Encoding.UTF8, "application/json"));
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
