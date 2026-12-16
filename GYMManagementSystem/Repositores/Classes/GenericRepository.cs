using AutoMapper.Execution;
using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly GYM_DbContext _context;
        protected readonly DbSet<T> _Set;
        public GenericRepository(GYM_DbContext context)
        {
            _context = context;
            _Set = _context.Set<T>();
        }
        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _Set.Add(entity);
            return await SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
           return await _Set.AnyAsync(predicate, ct);
        }

        public Task<int> CountAsync(Expression<Func<T, bool>> predicate = null, CancellationToken ct = default)
            => predicate == null ? _Set.CountAsync(ct) : _Set.CountAsync(predicate, ct);
        public async Task<int> DeleteAsync(T member, CancellationToken ct = default)
        {
            _Set.Remove(member);
            return await SaveChangesAsync(ct);
        }

        public async Task<T> FirstOrDefault(Expression<Func<T, bool>> predicate, bool trackChanges = false, CancellationToken ct = default)
        {
            IQueryable<T> query = trackChanges ? _Set.AsTracking() : _Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            IQueryable<T> query = _Set.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<T> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _Set.FindAsync(new object[] { id }, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveChangesAsync(ct);
        }
        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
