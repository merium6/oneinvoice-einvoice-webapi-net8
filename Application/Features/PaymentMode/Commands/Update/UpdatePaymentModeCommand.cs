using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Update;

public sealed record UpdatePaymentModeCommand(int Id, string name, string description) : ICommand;
public sealed record UpdatePaymentModeRequest(string name, string description) : ICommand;
