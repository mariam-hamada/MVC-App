using AutoMapper;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Session;

namespace MVC_App.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository sessionRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMapper mapper;
        public SessionService( ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IMapper mapper)
        {
            this.sessionRepository = sessionRepository;
            this.trainerRepository = trainerRepository;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForSelectAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }
        public async Task<bool> AddAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            if (createSession.StartDate <= now || createSession.EndDate <= createSession.StartDate)
                return false;

            var trainerExists = await trainerRepository.AnyAsync(t => t.Id == createSession.TrainerId, ct);
            if (!trainerExists)
                return false;

            var hasOverlap = await sessionRepository.AnyAsync(s =>
                s.TrainerId == createSession.TrainerId &&
                s.StartDate < createSession.EndDate &&
                s.EndDate > createSession.StartDate, ct);

            if (hasOverlap)
                return false;

            var session = mapper.Map<Session>(createSession);
            return await sessionRepository.AddAsync(session, ct) > 0;
        }
        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetFirstOrDefault(s => s.Id == id, ct);
            if (session is null)
                return false;

            var now = DateTime.Now;
            var isOngoing = session.StartDate <= now && session.EndDate >= now;
            if (isOngoing)
                return false;

            return await sessionRepository.DeleteAsync(session, ct) > 0;
        }
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await sessionRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }
        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetByIdAsync(id, ct);
            if (session is null)
                return null;

            return mapper.Map<SessionViewModel>(session);
        }
        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetFirstOrDefault(s => s.Id == id, ct);
            if (session is null)
                return null;

            if (session.StartDate <= DateTime.Now)
                return null;

            return mapper.Map<UpdateSessionViewModel>(session);
        }
        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetFirstOrDefault(s => s.Id == id, ct);
            if (session is null)
                return false;

            var now = DateTime.Now;
            if (session.StartDate <= now || updateSession.StartDate <= now || updateSession.EndDate <= updateSession.StartDate)
                return false;

            var trainerExists = await trainerRepository.AnyAsync(t => t.Id == updateSession.TrainerId, ct);
            if (!trainerExists)
                return false;

            var hasOverlap = await sessionRepository.AnyAsync(s =>
                s.Id != id &&
                s.TrainerId == updateSession.TrainerId &&
                s.StartDate < updateSession.EndDate &&
                s.EndDate > updateSession.StartDate, ct);

            if (hasOverlap)
                return false;

            mapper.Map(updateSession, session);
            return await sessionRepository.UpdateAsync(ct) > 0;
        }
    }
}
