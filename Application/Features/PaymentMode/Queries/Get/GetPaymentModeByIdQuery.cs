using Application.Abstractions.Messaging;
using Domain.DTO.PaymentMode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Queries.Get;

public sealed record GetPaymentModeByIdQuery(int Id) : IQuery<PaymentModeDto>;
