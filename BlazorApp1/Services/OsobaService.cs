using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services
{
    public class OsobaService
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _auditService;

        public OsobaService(ApplicationDbContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // Pobierz wszystkie osoby
        public async Task<List<Osoba>> GetAllAsync()
        {
            return await _context.Osoby.Include(o => o.Plec).ToListAsync();
        }

        // Dodaj osobę (z logowaniem)
        public async Task<(bool Success, string Message)> AddAsync(Osoba osoba, string userEmail)
        {
            try
            {
                _context.Osoby.Add(osoba);
                await _context.SaveChangesAsync();

                // LOGOWANIE DODANIA
                await _auditService.LogDataChangeAsync(
                    userEmail: userEmail,
                    operation: "INSERT",
                    tableName: "Osoba",
                    recordId: osoba.Id.ToString(),
                    oldValue: (Osoba?)null,
                    newValue: osoba
                );

                return (true, "Osoba została dodana");
            }
            catch (Exception ex)
            {
                return (false, $"Błąd: {ex.Message}");
            }
        }

        // Edytuj osobę (z logowaniem)
        public async Task<(bool Success, string Message)> UpdateAsync(Osoba osoba, string userEmail)
        {
            try
            {
                var oldOsoba = await _context.Osoby.AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == osoba.Id);

                if (oldOsoba == null)
                    return (false, "Osoba nie istnieje");

                _context.Osoby.Update(osoba);
                await _context.SaveChangesAsync();

                // LOGOWANIE EDYCJI
                await _auditService.LogDataChangeAsync(
                    userEmail: userEmail,
                    operation: "UPDATE",
                    tableName: "Osoba",
                    recordId: osoba.Id.ToString(),
                    oldValue: oldOsoba,
                    newValue: osoba
                );

                return (true, "Osoba została zaktualizowana");
            }
            catch (Exception ex)
            {
                return (false, $"Błąd: {ex.Message}");
            }
        }

        // Usuń osobę (z logowaniem)
        public async Task<(bool Success, string Message)> DeleteAsync(int id, string userEmail)
        {
            try
            {
                var osoba = await _context.Osoby.FindAsync(id);
                if (osoba == null)
                    return (false, "Osoba nie istnieje");

                _context.Osoby.Remove(osoba);
                await _context.SaveChangesAsync();

                // LOGOWANIE USUNIĘCIA
                await _auditService.LogDataChangeAsync(
                    userEmail: userEmail,
                    operation: "DELETE",
                    tableName: "Osoba",
                    recordId: id.ToString(),
                    oldValue: osoba,
                    newValue: (Osoba?)null
                );

                return (true, "Osoba została usunięta");
            }
            catch (Exception ex)
            {
                return (false, $"Błąd: {ex.Message}");
            }
        }
    }
}