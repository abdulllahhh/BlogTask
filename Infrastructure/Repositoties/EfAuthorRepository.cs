using Application.Dto;
using Domain.Entity;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositoties
{
    public class EfAuthorRepository : IAuthorRepository
    {
        private readonly ApplicationDbContext _context;
        public EfAuthorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<Author> AddAsync(Author author)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteAsync(int id)
        {
            var author = _context.Authors.FirstOrDefault(o=> o.Id == id);
            if(author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors.FirstOrDefaultAsync(o => o.Id == id);

        }

        public async Task UpdateAsync(Author author)
        {
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();    
        }
    }
}
