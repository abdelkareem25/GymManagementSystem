using AutoMapper;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Trainers;

namespace GYMManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository , IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if(await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct)) return false;
            if (await _trainerRepository.AnyAsync(t => t.PhoneNumber == model.Phone, ct)) return false;
            var trainer = _mapper.Map<Trainer>(model);
            await _trainerRepository.AddAsync(trainer, ct);
            return true;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer == null) return false;
            await _trainerRepository.DeleteAsync(trainer, ct);
            return true;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            if (trainers == null) return null;
            var trainerMapped = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerMapped;
        }

        public async Task<TrainerDetailsViewModel> GetTrainerDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer == null) return null;
            var trainerMapped = _mapper.Map<TrainerDetailsViewModel>(trainer);
            return trainerMapped;
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var existingTrainer = await _trainerRepository.FirstOrDefault(t => t.Id == id, trackChanges: true, ct: ct);
            if (existingTrainer == null) return false;
            _mapper.Map(model, existingTrainer);
            var result = await _trainerRepository.UpdateAsync(ct);
            return result > 0;
        }
    }
}
