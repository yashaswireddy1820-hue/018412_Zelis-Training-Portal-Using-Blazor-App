using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public interface ITrainingRepository
    {
        Task NewTrainingAsync(Training training);
        Task UpdateTrainingAsync(int trainingid, Training training);
        Task DeleteTrainingAsync(int trainingid);
        Task<Training> GetTrainingAsync(int trainingid);
        Task<List<Training>> GetAllTrainingsAsync();
        Task<List<Training>> GetAllTechnologiesInTrainingAsync(int tid);
        Task<List<Training>> GetAllTrainingsByTrainerAsync(int trainerid);
        Task InsertTrainerAsync(Trainer trainer);

        Task InsertTechnologyAsync(Technology technology);

    }
}
