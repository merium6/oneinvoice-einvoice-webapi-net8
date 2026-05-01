using Application.Abstractions.Messaging;
using Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Commands.Create;

public sealed record CreateMenuCommand(string Name, string Path , string Icon) : ICommand;