using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Verify.V2.Service;
using Twilio.Rest.Api.V2010.Account;
namespace HIT.Common.Helpers
{
    public class TwilioSmsService : ISmsService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _verifySid;
        private string _fromPhone;

        public TwilioSmsService(IConfiguration config)
        {
            _accountSid = config["Twilio:AccountSid"];
            _authToken = config["Twilio:AuthToken"];
            _verifySid = config["Twilio:VerifySid"];

            TwilioClient.Init(_accountSid, _authToken);
        }

        public async Task SendSmsAsync(string phoneNumber)
        {
            var verification = await VerificationResource.CreateAsync(
                to: phoneNumber,
                channel: "sms",
                pathServiceSid: _verifySid
            );

            Console.WriteLine($"OTP Sent: {verification.Sid}");
        }

        public async Task<bool> VerifyOtpAsync(string phoneNumber, string code)
        {
            var verificationCheck = await VerificationCheckResource.CreateAsync(
                to: phoneNumber,
                code: code,
                pathServiceSid: _verifySid
            );

            return verificationCheck.Status == "approved";
        }
        public async Task SendCustomSmsAsync(string phoneNumber, string message)
        {
            var sms = await MessageResource.CreateAsync(
                body: message,
                from: new Twilio.Types.PhoneNumber(_fromPhone),
                to: new Twilio.Types.PhoneNumber(phoneNumber)
            );

            Console.WriteLine($"Custom SMS sent: {sms.Sid}");
        }
    }
}
