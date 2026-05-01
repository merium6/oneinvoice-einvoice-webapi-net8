using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Commands.Create;

public sealed record CreateUnitMeasurementCommand(string name, string code, string description) : ICommand;
