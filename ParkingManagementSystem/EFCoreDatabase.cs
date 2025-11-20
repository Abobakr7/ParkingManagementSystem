using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem
{
    internal class EFCoreDatabase : IDataBase
    {
        private readonly AppDbContext _database;

        public EFCoreDatabase(AppDbContext database)
        {
            _database = database;
        }

        public IEnumerable<Site> GetSites(Func<Site, bool>? filter)
        {
            return filter == null ? _database.Sites.ToList() : _database.Sites.Where(filter).ToList();
        }

        public IEnumerable<Tariff> GetTariffs(Func<Tariff, bool>? filter)
        {
            return filter == null ?
                _database.Tariffs.Include(t => t.Site).ToList() :
                _database.Tariffs.Include(t => t.Site).Where(filter).ToList();
        }

        public IEnumerable<Ticket> GetTickets(Func<Ticket, bool>? filter)
        {
            return filter == null ?
                _database.Tickets.Include(t => t.Site).Include(t => t.Tariff).ToList() :
                _database.Tickets.Include(t => t.Site).Include(t => t.Tariff).Where(filter).ToList();
        }

        public async Task SaveTicket(Ticket ticket)
        {
            _database.Tickets.Add(ticket);
            await _database.SaveChangesAsync();
        }
    }
}
