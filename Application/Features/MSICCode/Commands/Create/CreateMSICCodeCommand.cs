using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Commands.Create;
public sealed record CreateMSICCodeCommand(
    int CategoryId,
    string Code,
    string Description
) : ICommand;