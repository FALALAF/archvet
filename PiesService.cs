using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace BlazorApp1.Services
{
    public class PiesService
    {
        private readonly AppDbContext _context;

        public PiesService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pies>> GetAllAsync()
        {
            return await _context.Psy.ToListAsync();
        }

        public async Task<Pies?> GetByIdAsync(int id)
        {
            return await _context.Psy.FindAsync(id);
        }

        public async Task AddAsync(Pies pies)
        {
            _context.Psy.Add(pies);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pies pies)
        {
            _context.Entry(pies).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var pies = await _context.Psy.FindAsync(id);
            if (pies != null)
            {
                _context.Psy.Remove(pies);
                await _context.SaveChangesAsync();
            }
        }
    }
}
