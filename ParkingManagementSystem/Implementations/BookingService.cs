using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingManagementSystem.Abstractions;
using ParkingManagementSystem.Exceptions;
using ParkingManagementSystem.Extensions;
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
            from = from.NormalizeToUTC();
            to = to.NormalizeToUTC();

            ValidateBooking(plateNumber, siteId, from, to);

            Tariff? tariff = GetTariff(siteId);
            decimal amount = tariff?.Calculate(TimeOnly.FromDateTime(from), TimeOnly.FromDateTime(to)) ?? 0m;
            Site site = tariff?.Site ?? _database.GetSites(s => s.Id == siteId).First();

            if(amount > 0)
            {
                var paymentResult = await _paymentService.ProcessPaymentAsync(cardNumber, amount);
                if (!paymentResult.IsSuccessful)
                {
                    throw new Exception("Payment failed. Booking cannot be completed.");
                }
            }
            
            var ticket=Ticket.Create(plateNumber, site.Id, from, to, amount, tariff?.Id);

            await _database.SaveTicket(ticket);

            return ticket.Id.ToString();
        }

        /*
        * this method is used to extend booking
        * when user tries to extend their parking, they provide
        * their current ticket ID to extend parking by creating a new ticket
        * if wrong ticket ID provided, throw exception
        */
        public async Task<string> ExtendBookingAsync(Guid ticketId, DateTime newTo, decimal additionalPrice, string cardNumber)
        {
            Ticket ticket = _database.GetTickets(t => t.Id == ticketId).FirstOrDefault() ??
                throw new Exception("Wrong ticket Id. Cannot extend parking booking.");

            if (additionalPrice > 0)
            {
                var paymentResult = await _paymentService.ProcessPaymentAsync(cardNumber, additionalPrice);
                if (!paymentResult.IsSuccessful)
                    throw new Exception("Payment failed. Booking cannot be completed");
            }

            Ticket newExtendedTicket = ticket.Extend(newTo.NormalizeToUTC(), additionalPrice);
            await _database.SaveTicket(newExtendedTicket);
            return newExtendedTicket.Id.ToString();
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
            ValidateDateTimeConstraint(from, to);
            ValidateSiteConstraint(siteId);
            ValidatePlateNumberConstraint(plateNumber);
            ValidateTicketConflictConstraint(plateNumber, siteId, from, to);
        }

        private Tariff? GetTariff(Guid siteId)
        {
            return _database.GetTariffs(null).FirstOrDefault(t => t.Site.Id == siteId);
        }

        private void ValidateDateTimeConstraint(DateTime from, DateTime to)
        {
            if (to <= from)
                throw new InvalidDateTimeException("To cannot be earlier than or equal to From.");

            if (from < DateTime.UtcNow)
                throw new InvalidDateTimeException("Cannot create a booking for a time in the past.");

            TimeSpan duration = to - from;
            if (duration >= TimeSpan.FromHours(24))
                throw new InvalidDateTimeException("Cannot park for 24 hours or more.");
        }

        private void ValidateSiteConstraint(Guid siteId)
        {
            if (_database.GetSites(s => s.Id == siteId).FirstOrDefault() == null)
                throw new InvalidSiteException("Site does not exist.");
        }

        private void ValidatePlateNumberConstraint(string plateNumber)
        {
            if (string.IsNullOrWhiteSpace(plateNumber))
                throw new InvalidPlateNumberException("Plate number cannot be null, empty, or blank."); // blank string contains only whitespaces
        }

        private void ValidateTicketConflictConstraint(string plateNumber, Guid siteId, DateTime from, DateTime to)
        {
            // check if exist a ticket with overlapping times for the same car at the same site
            Func<Ticket, bool> predicate = t => t.PlateNumber.Equals(plateNumber) &&
                                                t.Site.Id == siteId &&
                                                t.From < to && t.To > from;
            if (_database.GetTickets(predicate).Any())
                throw new TicketTimeConflictException("A ticket already exist in an overlapping time at the same site");
        }
    }
}
