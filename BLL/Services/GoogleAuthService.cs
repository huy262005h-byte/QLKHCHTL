using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BLL.Services
{
    public class GoogleAuthService
    {
        // IMPORTANT: Replace these with your actual credentials from Google Cloud Console
        // https://console.cloud.google.com/apis/credentials
        private const string ClientId = "423147625154-3nfeb4hgbjirdm6qc79h97ko3nd77722.apps.googleusercontent.com";
        private const string ClientSecret = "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";
        private const string RedirectUri = "http://localhost:5000/";
        private const string AuthUrl = "https://accounts.google.com/o/oauth2/v2/auth";
        private const string TokenUrl = "https://oauth2.googleapis.com/token";
        private const string UserInfoUrl = "https://www.googleapis.com/oauth2/v3/userinfo";

        public string GetAuthUrl()
        {
            var scopes = "email profile openid";
            return $"{AuthUrl}?client_id={ClientId}&redirect_uri={HttpUtility.UrlEncode(RedirectUri)}&response_type=code&scope={HttpUtility.UrlEncode(scopes)}";
        }

        public async Task<string> InterceptCodeAsync()
        {
            using (var listener = new HttpListener())
            {
                try 
                {
                    listener.Prefixes.Add(RedirectUri);
                    listener.Start();

                    // Open browser
                    Process.Start(GetAuthUrl());

                    var context = await listener.GetContextAsync();
                    var request = context.Request;

                    var code = request.QueryString["code"];

                    // Send a friendly response back to the browser
                    var response = context.Response;
                    string responseString = "<html><body><h1 style='color:#4285F4'>Dang nhap thanh cong!</h1><p>Ban co the dong cua so nay va quay lai ung dung.</p></body></html>";
                    byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                    response.ContentLength64 = buffer.Length;
                    var output = response.OutputStream;
                    output.Write(buffer, 0, buffer.Length);
                    output.Close();

                    listener.Stop();
                    return code;
                }
                catch (Exception ex)
                {
                    if (listener.IsListening) listener.Stop();
                    throw new Exception("Lỗi khi kết nối với trình duyệt: " + ex.Message);
                }
            }
        }

        public async Task<GoogleUserInfo> GetUserInfoAsync(string code)
        {
            using (var client = new HttpClient())
            {
                // 1. Exchange code for token
                var tokenRequest = new Dictionary<string, string>
                {
                    {"code", code},
                    {"client_id", ClientId},
                    {"client_secret", ClientSecret},
                    {"redirect_uri", RedirectUri},
                    {"grant_type", "authorization_code"}
                };

                var response = await client.PostAsync(TokenUrl, new FormUrlEncodedContent(tokenRequest));
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("Lỗi từ Google: " + content);

                var accessToken = ExtractValue(content, "access_token");

                // 2. Get User Info
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                var userResponse = await client.GetAsync(UserInfoUrl);
                var userContent = await userResponse.Content.ReadAsStringAsync();

                if (!userResponse.IsSuccessStatusCode)
                    throw new Exception("Lỗi lấy thông tin: " + userContent);

                return new GoogleUserInfo
                {
                    Email = ExtractValue(userContent, "email"),
                    Name = ExtractValue(userContent, "name"),
                    Picture = ExtractValue(userContent, "picture")
                };
            }
        }

        private string ExtractValue(string json, string key)
        {
            try
            {
                var match = System.Text.RegularExpressions.Regex.Match(json, $"\"{key}\"\\s*:\\s*\"([^\"]+)\"");
                return match.Groups[1].Value;
            }
            catch { return null; }
        }
    }

    public class GoogleUserInfo
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Picture { get; set; }
    }
}
