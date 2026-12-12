using AutoMapper;
using MVC_App.Entities;
using MVC_App.Repositories.Classes;
using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Member;
using MVC_App.ViewModels.Trainer;

namespace MVC_App.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepository;
        private readonly IMapper mapper;
        private readonly ISessionRepository sessionRepository;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper, ISessionRepository sessionRepository)
        {
            this.trainerRepository = trainerRepository;
            this.mapper = mapper;
            this.sessionRepository = sessionRepository ;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepository.GetAllAsync(ct);
            var trainerVM = mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

            return trainerVM;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetByIdAsync(id, ct);
            if (trainer == null) return null;

            var trainerVM = mapper.Map<TrainerViewModel>(trainer);

            return trainerVM;
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await trainerRepository.AnyAsync(t => t.Email == createTrainer.Email))
                return false;
            if (await trainerRepository.AnyAsync(t => t.Phone == createTrainer.Phone))
                return false;


            var trainer = mapper.Map<MVC_App.Entities.Trainer>(createTrainer);
            var result = await trainerRepository.AddAsync(trainer   , ct) > 0;

            return result;

        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetFirstOrDefault(T => T.Id == id, ct);

            if (trainer == null)
                return null;

            var trainerVM = mapper.Map<TrainerToUpdateViewModel>(trainer);
            return trainerVM    ;
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetFirstOrDefault(T => T.Id == id, ct);
            if (trainer == null)
                return false;
            if (await trainerRepository.AnyAsync(m => m.Email == updateTrainer.Email && m.Id != id))
                return false;
            if (await trainerRepository.AnyAsync(m => m.Phone == updateTrainer.Phone && m.Id != id))
                return false;

            mapper.Map(updateTrainer, trainer);
            return await trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetFirstOrDefault(M => M.Id == id, ct);
            if (trainer == null)
                return false;

            var flag = await  sessionRepository.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now, ct);
            if (flag)
                return false;

            return await trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

        
    }
}
