namespace ParkingManagementSystem.Exceptions
{
    internal class InvalidSiteException : Exception
    {
        public InvalidSiteException() { }

        public InvalidSiteException(string message) : base(message) {}
    }
}
