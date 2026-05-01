using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Commands.Update;

public sealed record UpdateMenuCommand(int Id, string Name, string Path , string Icon) : ICommand;

public record UpdateMenuRequest(string Name, string Path, string Icon);