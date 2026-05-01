using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Update;

public sealed record UpdateSubMenuCommand(int Id, int MenuId, string Name, string Path, string DotColor, string DotShadow) : ICommand;

public record UpdateSubMenuRequest(int MenuId , string Name, string Path, string DotColor, string DotShadow);
