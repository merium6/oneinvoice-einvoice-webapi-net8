using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RequestUser.Command;
public sealed record RequestDemoCommand(

      string FullName,
      string PhoneNo,
      string CompanyName,
      string CountryName,
      string OfficalEmail,
      string UserRole,
      string Help,
      DateTime? DemoDateTime
) : ICommand;