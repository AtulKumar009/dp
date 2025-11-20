//using HIT.Common.DTOs.Auth;
//using HIT.Common.Interfaces;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace HIT.Common.Helpers
//{
//    public class RecaptchaService : IRecaptchaService
//    {
//        private readonly IConfiguration _config;
//        private readonly HttpClient _httpClient;

//        public RecaptchaService(IConfiguration config)
//        {
//            _config = config;
//            _httpClient = new HttpClient();
//        }

//        public async Task<bool> VerifyAsync(string token)
//        {
//            var secret = _config["Recaptcha:SecretKey"];
//            var response = await _httpClient.PostAsync(
//                $"https://www.google.com/recaptcha/api/siteverify?secret={secret}&response={token}",
//                null);

//            var json = await response.Content.ReadAsStringAsync();
//            var result = JsonSerializer.Deserialize<RecaptchaResponse>(json, new JsonSerializerOptions
//            {
//                PropertyNameCaseInsensitive = true
//            });

//            return result != null && result.Success;
//        }


//    }
//}
