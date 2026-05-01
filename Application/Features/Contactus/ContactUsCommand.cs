using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions.Messaging;


namespace Application.Features.Contactus;

public sealed record ContactUsCommand
    (string FirstName,
    string LastName,
    string? PhoneNumber,
    string Email,
    string Message) : ICommand;
