using ParkingManagementSystem.Exceptions;
using ParkingManagementSystem.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagementSystem.Models
{
    public class Ticket
    {
        private readonly static TimeSpan GRACE_PERIOD = TimeSpan.FromMinutes(10);
        public Ticket(Guid id, string plateNumber, Guid siteId, DateTime from, DateTime to, decimal price, bool isExtend, Guid? tariffId)
        {
            Id = id;
            PlateNumber = plateNumber;
            SiteId = siteId;
            From = from.NormalizeToUTC();
            To = to.NormalizeToUTC();
            Price = price;
            IsExtend = isExtend;
            TariffId = tariffId;
        }

        public Guid Id { get;private set; }
        public string PlateNumber { get; private set; }
        public DateTime From { get; private set; }
        public DateTime To { get; private set; }
        public decimal Price { get; private set; }
        public bool IsExtend { get;private set; }

        // foriegn keys
        public Guid SiteId { get; private set; }
        public Guid? TariffId { get; private set; }
        
        // navigation properties
        public Site Site { get; private set; }
        public Tariff? Tariff { get; private set; }

        public static Ticket Create(string plateNumber, Guid siteId, DateTime from, DateTime to, decimal price, Guid? tariffId)
        {
            return new Ticket(Guid.NewGuid(), plateNumber, siteId, from, to, price, false, tariffId);
        }
        public Ticket Extend(DateTime newTo, decimal additionalPrice)
        {
            if (!IsExtendable(newTo))
                throw new NonExtendableTicketException("Cannot extend. Old ticket expired.");

            return new Ticket(this.Id, this.PlateNumber, this.SiteId, this.To, newTo, additionalPrice, true, this.TariffId);
        }

        /// <summary>
        /// TODO: Implement method to check if the ticket is extendable
        /// </summary>
        /// <returns></returns>
        public bool IsExtendable(DateTime newTo)
        {
            if (newTo.NormalizeToUTC() <= To)
                return false;

            DateTime currentTime = DateTime.UtcNow;
            if (currentTime < From || currentTime > To.Add(GRACE_PERIOD)) // 10 mintues grace period
                return false;

            return true;
        }
    }
}
