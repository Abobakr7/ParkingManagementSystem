namespace ParkingManagementSystem.Exceptions
{
    internal class NonExtendableTicketException : Exception
    {
        public NonExtendableTicketException() {}

        public NonExtendableTicketException(string message) : base(message) {}
    }
}
