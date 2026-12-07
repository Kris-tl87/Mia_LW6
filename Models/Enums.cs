namespace завдання2.Models
{
    public enum EventStatus
    {
        Published,
        Cancelled,
        Postponed,
        Completed
    }

    public enum OrderStatus
    {
        Pending,
        Paid,
        Refunded,
        Cancelled
    }

    public enum TicketStatus
    {
        Pending,
        Valid,
        Refunded
    }

    public enum TicketTierType
    {
        Standard,
        VIP,
        FanZone
    }

    public enum UserRole
    {
        User,
        Admin
    }
}
