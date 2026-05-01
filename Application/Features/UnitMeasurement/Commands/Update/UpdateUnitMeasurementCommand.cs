using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Commands.Update;

public sealed record UpdateUnitMeasurementCommand(int Id, string name, string code, string description) : ICommand;
public sealed record UpdateUnitMeasurementRequest(string name, string code, string description);
