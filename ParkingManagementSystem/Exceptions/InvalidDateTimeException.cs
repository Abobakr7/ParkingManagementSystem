namespace ParkingManagementSystem.Exceptions
{
    internal class InvalidDateTimeException : Exception
    {
        public InvalidDateTimeException() { }

        public InvalidDateTimeException(string message) : base(message) {}
    }
}
