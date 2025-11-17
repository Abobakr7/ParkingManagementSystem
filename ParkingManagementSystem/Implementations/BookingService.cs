using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagementSystem.Abstractions;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Implementations
{
    internal class BookingService : IBookingService
    {
        private readonly IPaymentService _paymentService;
        private readonly IDataBase _database;
        public BookingService(IPaymentService paymentService, IDataBase database)
        {
            _paymentService = paymentService;
            _database = database;
        }

        public async Task<string> BookParkingAsync(string plateNumber, Guid siteId, DateTime from, DateTime to, string cardNumber)
        {
            ValidateBooking(plateNumber, siteId, from, to);

            Tariff? tariff = GetTariff(siteId);
            var amount = tariff?.Calculate(TimeOnly.FromDateTime(from), TimeOnly.FromDateTime(to)) ?? 0m;
            Site site = tariff?.Site ?? _database.GetSites(s => s.Id == siteId).First();

            if(amount > 0)
            {
                var paymentResult = await _paymentService.ProcessPaymentAsync(cardNumber, amount);
                if (!paymentResult.IsSuccessful)
                {
                    throw new Exception("Payment failed. Booking cannot be completed.");
                }
            }
            
            var ticket=Ticket.Create(plateNumber, site, from, to, amount, tariff);

            await _database.SaveTicket(ticket);

            return ticket.Id.ToString();
        }

        /// <summary>
        /// Validates the booking details
        /// </summary>
        /// <param name="plateNumber"></param>
        /// <param name="siteId"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        private void ValidateBooking(string plateNumber, Guid siteId, DateTime from, DateTime to)
        {
            if (string.IsNullOrEmpty(plateNumber.Trim()))
                throw new Exception("Plate number cannot be null or empty.");

            if (_database.GetSites(s => s.Id == siteId).FirstOrDefault() == null)
                throw new Exception("Site does not exist.");

            if (to <= from)
                throw new Exception("To cannot be earlier than or equal to From.");

            Func<Ticket, bool> predicate = t => t.PlateNumber.Equals(plateNumber) &&
                                            t.From < to && t.To > from &&
                                            t.Site.Id == siteId;
            if (_database.GetTickets(predicate).Any())
                throw new Exception("A ticket already exist in an overlapping time");
        }

        private Tariff? GetTariff(Guid siteId)
        {
            return _database.GetTariffs(null).FirstOrDefault(t => t.Site.Id == siteId);
        }

    }
}
