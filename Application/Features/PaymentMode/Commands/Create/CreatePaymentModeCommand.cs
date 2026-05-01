using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Create;

public sealed record CreatePaymentModeCommand(string name, string description) : ICommand;
