namespace ParkingManagementSystem.Exceptions
{
    internal class InvalidPlateNumberException : Exception
    {
        public InvalidPlateNumberException() { }

        public InvalidPlateNumberException(string message) : base(message) {}
    }
}
