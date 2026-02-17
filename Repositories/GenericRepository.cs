using ClinicBookingSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicBookingSystem.Repositories;

public class GenericRepository<T>: IGenericRepository<T> where T : class
{
    
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository()
    {

    }
    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    
    
    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
    
    
    // pagination optional 
    public async Task<IEnumerable<T>> GetAllAsync(int? pageNumber = null, int? pageSize = null)
    {
        var query = _dbSet.AsQueryable();

        if (pageNumber.HasValue && pageSize.HasValue)
        {
            query = query.Skip((pageNumber.Value - 1) * pageSize.Value).Take(pageSize.Value);
        }
        
        return await query.ToListAsync();
    }

    public async  Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public async Task<int> SaveChangesAsync()
    {
       return  await _context.SaveChangesAsync();
    }
}