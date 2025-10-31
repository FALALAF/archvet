using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BlazorApp1.Services
{
    public class AuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Istniejąca metoda - logowanie akcji użytkownika
        public async Task LogActionAsync(string userId, string userEmail, string action, string? pageUrl = null)
        {
            var log = new UserLog
            {
                UserId = userId,
                UserEmail = userEmail,
                Action = action,
                PageUrl = pageUrl,
                Timestamp = DateTime.Now
            };

            _context.UserLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        // NOWA METODA - logowanie zmian w danych
        public async Task LogDataChangeAsync<T>(
            string userEmail,
            string operation,
            string tableName,
            string recordId,
            T? oldValue = null,
            T? newValue = null) where T : class
        {
            var log = new UserLog
            {
                UserId = userEmail,
                UserEmail = userEmail,
                Action = "DataChange",
                Operation = operation,
                TableName = tableName,
                RecordId = recordId,
                OldValue = oldValue != null ? JsonSerializer.Serialize(oldValue) : null,
                NewValue = newValue != null ? JsonSerializer.Serialize(newValue) : null,
                Timestamp = DateTime.Now
            };

            _context.UserLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        // Pobieranie logów z filtrami
        public async Task<List<UserLog>> GetLogsAsync(
            string? userId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? action = null,
            string? operation = null)
        {
            var query = _context.UserLogs.AsQueryable();

            if (!string.IsNullOrEmpty(userId))
                query = query.Where(l => l.UserId == userId);

            if (fromDate.HasValue)
                query = query.Where(l => l.Timestamp >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(l => l.Timestamp <= toDate.Value);

            if (!string.IsNullOrEmpty(action))
                query = query.Where(l => l.Action == action);

            if (!string.IsNullOrEmpty(operation))
                query = query.Where(l => l.Operation == operation);

            return await query.OrderByDescending(l => l.Timestamp).Take(1000).ToListAsync();
        }

        public async Task<List<UserLog>> GetUserLogsAsync(string userId)
        {
            return await _context.UserLogs
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task DeleteOldLogsAsync(int daysToKeep = 90)
        {
            var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
            var oldLogs = await _context.UserLogs
                .Where(l => l.Timestamp < cutoffDate)
                .ToListAsync();

            _context.UserLogs.RemoveRange(oldLogs);
            await _context.SaveChangesAsync();
        }
    }
}