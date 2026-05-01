using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.Get;
public sealed record ValidateTINQuery(string Tin, string IdType, string IdValue , int SupplierId) : IQuery<TaxpayerValidationResponse>;