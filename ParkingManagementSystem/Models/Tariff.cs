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

            // check for edge case: from=23:00 today --- to=01:00 tomorrow (after midnight)
            //  to   - from  = duration
            // 01:00 - 23:00 = -22:00 (wrong)
            // add 24 hours to correct duration -22:00 + 24:00 = 02:00 (correct)
            if (duration < TimeSpan.Zero)
                duration += TimeSpan.FromHours(24);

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
