using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagementSystem.Models
{
    internal class Tariff
    {
        public Tariff(Guid id, Site site, decimal firstHour, decimal additionalHour)
        {
            Id = id;
            Site = site;
            FirstHour = firstHour;
            AdditionalHour = additionalHour;
        }

        public Guid Id { get; private set; }
        public Site Site { get; private set; }
        public decimal FirstHour { get; private set; }
        public decimal AdditionalHour { get; private set; }

        public decimal Calculate(TimeOnly from, TimeOnly to)
        {
            TimeSpan duration = to - from;

            if (duration < TimeSpan.Zero)   // check for edge case: from=23:00 today --- to=01:00 tomorrow (after midnight)
                duration += TimeSpan.FromHours(24);

            if (duration >= TimeSpan.FromHours(24))
                throw new Exception("Cannot park for 24 hours or more.");

            // charge for first hour
            decimal tariff = FirstHour;
            duration -= TimeSpan.FromHours(1);

            if (duration <= TimeSpan.Zero)
                return tariff;

            // charge for additional hours (minimum time unit for parking is an hour)
            int additionalHours = (int)Math.Ceiling(duration.TotalHours);
            tariff += additionalHours * AdditionalHour;

            return tariff;
        }

            
    }
}
