using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainerLibrary.Models;

namespace TrainerLibrary.Repos
{
    public interface ITrainerRepository
    {
        Task NewTrainerAsync(Trainer trainer);
        Task UpdateTrainerAsync(int trainerid, Trainer trainer);
        Task DeleteTrainerAsync(int trainerid);
        Task<List<Trainer>> GetAllTrainersAsync();
        Task<Trainer> GetTrainerByIdAsync(int trainerid);
        Task<List<Trainer>> GetTrainerByTypeAsync(string type);
    }
}
