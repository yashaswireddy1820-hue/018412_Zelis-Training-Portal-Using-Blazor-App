using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public class EFTraineeRepository : ITraineeRepository
    {
        ZelisTrainingDB4Context ctx = new ZelisTrainingDB4Context();

        public async Task DeleteTraineeAsync(int traineeid, int empid)

        {

            Trainee trainee2del = await GetTraineeAsync(traineeid, empid);

            try

            {

                ctx.Trainees.Remove(trainee2del);

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }

        public async Task<List<Trainee>> GetAllTraineesAsync()

        {

            List<Trainee> trainees = await ctx.Trainees.ToListAsync();

            return trainees;

        }

        public async Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int empid)

        {

            try

            {

                List<Trainee> tech = await (from c in ctx.Trainees where c.EmpId == empid select c).ToListAsync();

                if (tech == null)

                {

                    throw new TrainingException("No Employee found");

                }

                return tech;

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }



        public async Task<List<Trainee>> GetAllTrainingsByTraineeAsync(int trainingid)

        {

            try

            {

                List<Trainee> tech = await (from c in ctx.Trainees where c.TrainingId == trainingid select c).ToListAsync();

                if (tech == null)

                {

                    throw new TrainingException("No Tarinings found");

                }

                return tech;

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }

        public async Task<Trainee> GetTraineeAsync(int traineeid, int empid)

        {

            try

            {

                Trainee trainee = await (from t in ctx.Trainees where t.TrainingId == traineeid select t).FirstAsync();

                return trainee;

            }

            catch

            {

                throw new TrainingException("Technology not found!");

            }

        }

        public async Task<List<Trainee>> GetTraineesByStatusAsync(string status)

        {

            try
            {
                List<Trainee> tech = await (from c in ctx.Trainees where c.Status == status select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Trainees found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);

            }
        }

        public async Task NewTraineeAsync(Trainee trainee)

        {

            try

            {

                await ctx.Trainees.AddAsync(trainee);

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }

        public async Task UpdateTraineeAsync(int traineeid, int empid, Trainee trainee)

        {

            Trainee trainee2edit = await GetTraineeAsync(traineeid, empid);

            trainee2edit.Status = trainee.Status;

            try

            {

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }
        public async Task InsertEmployeeAsync(Employee employee)

        {

            try

            {

                ctx.Employees.Add(employee);

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }

    }
}
