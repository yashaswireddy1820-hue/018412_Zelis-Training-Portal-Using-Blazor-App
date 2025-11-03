using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public class EFTrainingRepository : ITrainingRepository
    {
        ZelisTrainingDB4Context ctx = new ZelisTrainingDB4Context();

        public async Task NewTrainingAsync(Training training)

        {

            try

            {

                await ctx.Trainings.AddAsync(training);

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }

        public async Task DeleteTrainingAsync(int trainingId)

        {

            Training training2del = await GetTrainingAsync(trainingId);

            try

            {

                ctx.Trainings.Remove(training2del);

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainingException("No such training id");

            }

        }

        public async Task<List<Training>> GetAllTrainingsAsync()

        {

            List<Training> training = await ctx.Trainings.ToListAsync();

            return training;

        }

        public async Task<Training> GetTrainingAsync(int trainingId)

        {

            try

            {

                Training training = await (from t in ctx.Trainings where t.TrainingId == trainingId select t).FirstAsync();

                return training;

            }

            catch

            {

                throw new TrainingException("Training  not found");

            }

        }

        public async Task<List<Training>> GetAllTechnologiesInTrainingAsync(int tid)

        {

            try

            {

                List<Training> tech = await (from c in ctx.Trainings where c.TechnologyId == tid select c).ToListAsync();

                if (tech == null)

                {

                    throw new TrainingException("No technology found ");

                }

                return tech;

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }

        public async Task<List<Training>> GetAllTrainingsByTrainerAsync(int trainerId)

        {

            try

            {

                List<Training> tech = await (from c in ctx.Trainings where c.TrainerId == trainerId select c).ToListAsync();

                if (tech == null)

                {

                    throw new TrainingException("No Trainers found ");

                }

                return tech;

            }

            catch (Exception ex)

            {

                throw new TrainingException(ex.Message);

            }

        }

        public async Task UpdateTrainingAsync(int trainingId, Training training)

        {

            Training training2edit = await GetTrainingAsync(trainingId);

            try

            {

                training2edit.StartDate = training.StartDate;

                training2edit.EndDate = training.EndDate;

                await ctx.SaveChangesAsync();

            }

            catch

            {

                throw new TrainingException("No such training id");

            }

        }

        public async Task InsertTrainerAsync(Trainer trainer)
        {
            try
            {
                await ctx.Trainers.AddAsync(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task InsertTechnologyAsync(Technology technology)
        {
            try
            {
                await ctx.Technologies.AddAsync(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
    }
}
