using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService.DTO
{
    public class RandomPassword
    {
        public string OtpCode { get; set; }
        public string EncryptCode { get; set; }
    }
}
