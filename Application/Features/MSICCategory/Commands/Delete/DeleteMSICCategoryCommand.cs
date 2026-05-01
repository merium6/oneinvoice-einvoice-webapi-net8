using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Commands.Delete;
public sealed record DeleteMSICCategoryCommand(int Id) : ICommand;