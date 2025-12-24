using EnterpriseTicketSystem.Application.Interfaces;
using EnterpriseTicketSystem.Domain.Entities;
using EnterpriseTicketSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EnterpriseTicketSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // همه متدها نیازمند JWT هستند
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // ایجاد تیکت
        [HttpPost]
        [Authorize(Roles = "Employee,Manager,Admin")]
        public async Task<IActionResult> CreateTicket([FromBody] Ticket ticket)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            ticket.UserId = userId;

            var created = await _ticketService.CreateTicketAsync(userId, ticket.Title, ticket.Description);
            return Ok(created);
        }

        // گرفتن همه تیکت‌ها با صفحه‌بندی
        [HttpGet]
        [Authorize(Roles = "Manager,Admin")] // Employee فقط تیکت خودش
        public async Task<IActionResult> GetAllTickets([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var tickets = await _ticketService.GetTicketsAsync(page, pageSize);
            return Ok(tickets);
        }

        // گرفتن تیکت خاص
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicket(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
                return NotFound();

            // Employee فقط می‌تواند تیکت خودش را ببیند
            var role = User.FindFirstValue(ClaimTypes.Role);
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (role == "Employee" && ticket.UserId != userId)
                return Forbid();

            return Ok(ticket);
        }

        // تغییر وضعیت تیکت
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] TicketStatus status)
        {
            await _ticketService.UpdateTicketStatusAsync(id, status);
            return NoContent();
        }
    }
}
