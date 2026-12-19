
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace LeaveManagement.Services
{
    public class NotificationService
    {
        private bool _initialized = false;

        public NotificationService(IConfiguration cfg)
        {
            var path = cfg["Firebase:CredentialPath"] ?? "firebase-service-account.json";
            try
            {
                if (FirebaseApp.DefaultInstance == null)
                {
                    if (!File.Exists(path) && File.Exists(Path.Combine(System.AppContext.BaseDirectory, path)))
                    {
                        path = Path.Combine(System.AppContext.BaseDirectory, path);
                    }
                    FirebaseApp.Create(new AppOptions
                    {
                        Credential = GoogleCredential.FromFile(path)
                    });
                }
                _initialized = true;
            }
            catch
            {
                // If FirebaseAdmin cannot initialize here, we'll still allow app to run; sending will fail.
            }
        }

        public async Task SendPushAsync(string token, string title, string body)
        {
            if (!_initialized || string.IsNullOrEmpty(token)) return;
            var message = new Message
            {
                Token = token,
                Notification = new Notification { Title = title, Body = body }
            };
            try
            {
                await FirebaseMessaging.DefaultInstance.SendAsync(message);
            }
            catch { }
        }
    }
}
