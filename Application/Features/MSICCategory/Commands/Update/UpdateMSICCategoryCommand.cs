using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Commands.Update;
public sealed record UpdateMSICCategoryCommand(
    int Id,
    string Code,
    string Description
) : ICommand;

public record UpdateMSICCategoryRequest(
    string Code,
    string Description
);