using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Commands.Update;
public sealed record UpdateMSICCodeCommand(
    int Id,
    int CategoryId,
    string Code,
    string Description
) : ICommand;

public record UpdateMSICCodeRequest(
    int CategoryId,
    string Code,
    string Description
);