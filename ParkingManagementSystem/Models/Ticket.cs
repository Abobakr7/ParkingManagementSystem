using ParkingManagementSystem.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagementSystem.Models
{
    internal class Ticket
    {
        public Ticket(Guid id, string plateNumber, Site site, DateTime from, DateTime to, decimal price, bool isExtend, Tariff? tariff)
        {
            Id = id;
            PlateNumber = plateNumber;
            Site = site;
            From = from;
            To = to;
            Price = price;
            IsExtend = isExtend;
            Tariff = tariff;
        }

        public Guid Id { get;private set; }
        public string PlateNumber { get; private set; }
        public DateTime From { get; private set; }
        public DateTime To { get; private set; }
        public decimal Price { get; private set; }
        public bool IsExtend { get;private set; }
        public Site Site { get; private set; }
        public Tariff? Tariff { get; private set; }

        public static Ticket Create(string plateNumber, Site site, DateTime from, DateTime to, decimal price, Tariff? tariff)
        {
            return new Ticket(Guid.NewGuid(), plateNumber, site, from, to, price, false, tariff);
        }
        public Ticket Extend(DateTime newTo, decimal additionalPrice)
        {
            if (!IsExtendable(newTo))
                throw new NonExtendableTicketException("Cannot extend for another period of time.");

            return new Ticket(this.Id, this.PlateNumber, this.Site, this.To, newTo, additionalPrice, true, Tariff);
        }

        /// <summary>
        /// TODO: Implement method to check if the ticket is extendable
        /// </summary>
        /// <returns></returns>
        public bool IsExtendable(DateTime newTo)
        {
            if (newTo <= To)
                return false;

            DateTime currentTime = DateTime.UtcNow;
            if (currentTime < From || currentTime > To.AddMinutes(10)) // 10 mintues grace period
                return false;

            return true;
        }
    }
}
