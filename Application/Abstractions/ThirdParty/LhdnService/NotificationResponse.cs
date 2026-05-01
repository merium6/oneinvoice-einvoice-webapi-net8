using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;

public class NotificationResponse
{
    public List<Notification> Result { get; set; } = new();
    public Metadata Metadata { get; set; } = new();
}

public class Notification
{
    public string NotificationId { get; set; }
    public string ReceiverName { get; set; }
    public string NotificationDeliveryId { get; set; }
    public DateTime CreationDateTime { get; set; }
    public DateTime? ReceivedDateTime { get; set; }
    public string NotificationSubject { get; set; }
    public DateTime? DeliveredDateTime { get; set; }
    public string TypeId { get; set; }
    public string TypeName { get; set; }
    public string? FinalMessage { get; set; }
    public string Address { get; set; }
    public string Language { get; set; }
    public string Status { get; set; }
    public List<DeliveryAttempt> DeliveryAttempts { get; set; } = new();
}

public class DeliveryAttempt
{
    public DateTime AttemptDateTime { get; set; }
    public string Status { get; set; }
    public string? StatusDetails { get; set; }
}

public class Metadata
{
    public bool HasNext { get; set; }
}