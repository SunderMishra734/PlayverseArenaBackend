namespace PlayverseArena.Core.Enums
{
    public class PlayverseArenaEnum
    {
        public enum UserRole
        {
            Admin = 1,
            Staff = 2
        }

        public enum TicketStatus
        {
            Created = 1,
            Active = 2,
            Closed = 3,
            Cancelled = 4
        }

        public enum PaymentStatus
        {
            Pending = 1,
            Paid = 2,
            Failed = 3,
            Refunded = 4
        }

        public enum PaymentMethod
        {
            Cash = 1,
            Online = 2
        }
    }
}
