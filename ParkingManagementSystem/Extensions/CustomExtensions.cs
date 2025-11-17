namespace ParkingManagementSystem.Extensions
{
    internal static class CustomExtensions
    {
        public static DateTime NormalizeToUTC(this DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Unspecified)
                dt = DateTime.SpecifyKind(dt, DateTimeKind.Local);

            return dt.ToUniversalTime();
        }
    }
}
