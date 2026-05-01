using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.SearchTaxTin;

internal sealed record SearchTaxPayerTinCommand(SearchTaxpayerTinRequest SearchTaxpayerTinRequest) : ICommand;
