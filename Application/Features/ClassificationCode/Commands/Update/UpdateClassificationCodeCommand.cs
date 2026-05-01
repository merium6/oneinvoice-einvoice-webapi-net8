using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Commands.Update;

public sealed record UpdateClassificationCodeCommand(int id, string code, string description) : ICommand;
public sealed record UpdateClassificationCodeRequest(string code, string description);
