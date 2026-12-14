using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository (GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync();
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync(id, ct);
        }

        public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            dbContext.Trainers.Add(entity);
            return await SaveAsync(ct);


        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default)
        {
            dbContext.Trainers.Remove(entity);
            return await SaveAsync(ct);
        }

    }
}
