using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Create;

public sealed record CreateSubMenuCommand(int MenuId, string Name, string Path, string DotColor, string DotShadow) : ICommand;
