using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Domain.DTO.EmailDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces
{
    public interface IPdfTemplate
    {
         byte[] GeneratePdf2(string htmlContent, Dictionary<string, string> placeholderValues);
         Task<EmailTemplateDTO> GeneratePdfTemplate(EmailPdfDto emailPdfDto,string QrCode);
    }
}
