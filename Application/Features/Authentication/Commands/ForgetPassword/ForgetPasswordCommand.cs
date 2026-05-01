using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Authentication.Commands.ForgetPassword;
    public sealed record ForgetPasswordCommand(string Email) : ICommand;
