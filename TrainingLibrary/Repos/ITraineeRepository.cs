using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public interface ITraineeRepository
    {
        Task NewTraineeAsync(Trainee trainee);
        Task UpdateTraineeAsync(int traineeid, int eid, Trainee trainee);
        Task DeleteTraineeAsync(int trainingid, int eid);
        Task<Trainee> GetTraineeAsync(int traineeid, int eid);
        Task<List<Trainee>> GetAllTraineesAsync();
        Task<List<Trainee>> GetTraineesByStatusAsync(string status);
        Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int eid);
        Task<List<Trainee>> GetAllTrainingsByTraineeAsync(int trainingid);
        Task InsertEmployeeAsync(Employee employee);

    }
}
