namespace FixIt.Api.Helpers;

public static class HubGroups
{
    public static string TicketGroup(int ticketId) => $"ticket_{ticketId}";
}

public static class HubEvents
{
    public const string ReceiveComment = "ReceiveComment";
    public const string ReceiveStatusUpdate = "ReceiveStatusUpdate";
    public const string ReceiveNotification = "ReceiveNotification";
    public const string ReceiveAssignment = "ReceiveAssignment";
    public const string ReceiveSlaEscalation = "ReceiveSlaEscalation";
}

public static class NotificationTypes
{
    public const string NewComment = "NewComment";
    public const string TicketAssigned = "TicketAssigned";
    public const string StatusUpdated = "StatusUpdated";
    public const string TicketResolved = "TicketResolved";
    public const string SlaBreached = "SlaBreached";
}
