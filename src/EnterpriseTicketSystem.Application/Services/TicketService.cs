using EnterpriseTicketSystem.Application.Interfaces;
using EnterpriseTicketSystem.Domain.Entities;
using EnterpriseTicketSystem.Domain.Enums;
using EnterpriseTicketSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq; // ← این برای OrderBy, OrderByDescending و LINQ لازمه


namespace EnterpriseTicketSystem.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TicketService> _logger;

        public TicketService(AppDbContext context, ILogger<TicketService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Ticket> CreateTicketAsync(int userId, string title, string description)
        {
            try
            {
                var ticket = new Ticket { Title = title, Description = description, UserId = userId };
                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Ticket created by UserId: {userId}");
                return ticket;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ticket");
                throw;
            }
        }

        public async Task<List<Ticket>> GetTicketsAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Tickets
                .Include(t => t.User)
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            return await _context.Tickets
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task UpdateTicketStatusAsync(int ticketId, TicketStatus status)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) throw new Exception("Ticket not found");
            ticket.Status = status;
            await _context.SaveChangesAsync();
        }
    }
}
