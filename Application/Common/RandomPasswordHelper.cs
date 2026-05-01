using Application.Abstractions.ThirdParty.LhdnService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common
{
    public static class RandomPasswordHelper
    {
        public static RandomPassword RandomPassword()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            var token = new string(Enumerable.Repeat(chars, 6)
            .Select(s => s[random.Next(s.Length)]).ToArray());
            var EncrptCode = EncryptionHelper.Encrypt(token);
            return new RandomPassword
            {
                EncryptCode = EncrptCode,
                OtpCode = token,
            };
        }
    }
}
