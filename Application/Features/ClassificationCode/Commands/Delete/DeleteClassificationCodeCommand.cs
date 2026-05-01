using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Commands.Delete;

public sealed record DeleteClassificationCodeCommand(int Id) : ICommand;
