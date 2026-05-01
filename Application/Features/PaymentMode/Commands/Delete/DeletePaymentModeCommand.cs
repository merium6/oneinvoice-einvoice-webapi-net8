using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Delete;

public sealed record DeletePaymentModeCommand(int Id) : ICommand;
