namespace ParkingManagementSystem.Exceptions
{
    internal class TicketTimeConflictException : Exception
    {
        public TicketTimeConflictException() { }

        public TicketTimeConflictException(string message) : base(message) {}
    }
}
