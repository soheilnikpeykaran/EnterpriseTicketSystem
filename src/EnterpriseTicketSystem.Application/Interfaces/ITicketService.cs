using EnterpriseTicketSystem.Domain.Entities;
using EnterpriseTicketSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnterpriseTicketSystem.Application.Interfaces
{
    public interface ITicketService
    {
        Task<Ticket> CreateTicketAsync(int userId, string title, string description);
        Task<List<Ticket>> GetTicketsAsync(int page = 1, int pageSize = 10);
        Task<Ticket?> GetTicketByIdAsync(int id);
        Task UpdateTicketStatusAsync(int ticketId, TicketStatus status);
    }
}
