using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository (GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        

    }
}
