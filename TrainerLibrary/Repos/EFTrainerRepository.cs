using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrainerLibrary.Models;


namespace TrainerLibrary.Repos
{
    public class EFTrainerRepository : ITrainerRepository
    {
        ZelisTrainerDBContext ctx = new ZelisTrainerDBContext();
        public async Task DeleteTrainerAsync(int trainerid)
        {
            Trainer trainer2del = await GetTrainerByIdAsync(trainerid);

            try

            {

                ctx.Trainers.Remove(trainer2del);

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {
            }
        }

        public async Task<List<Trainer>> GetAllTrainersAsync()
        {
            List<Trainer> trainers = await ctx.Trainers.ToListAsync();

            return trainers;
        }

        public async Task<Trainer> GetTrainerByIdAsync(int trainerid)
        {
            try
            {
                Trainer trainer = await (from t in ctx.Trainers where t.TrainerId == trainerid select t).FirstAsync();
                return trainer;
            }
            catch
            {
                throw new TrainerException("No such trainer id");
            }
        }

        public async Task<List<Trainer>> GetTrainerByTypeAsync(string type)
        {
            try
            {
               
                List<Trainer> trainer = await (from t in ctx.Trainers where t.TrainerType == type select t).ToListAsync();
                if(trainer == null)
                {
                    throw new TrainerException("No trainer found based on type");
                }
                return trainer;
            }
            catch
            {
                throw new TrainerException("No such trainer type");
            }
        }

        public async Task NewTrainerAsync(Trainer trainer)
        {
            try

            {

                await ctx.Trainers.AddAsync(trainer);

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainerException(ex.Message);

            }
        }

        public async Task UpdateTrainerAsync(int trainerid, Trainer trainer)
        {
            Trainer trainer2edit = await GetTrainerByIdAsync(trainerid);

            try

            {

                trainer2edit.TrainerName = trainer.TrainerName;

                trainer2edit.TrainerType = trainer.TrainerType;

                trainer2edit.Email = trainer.Email;

                trainer2edit.Phone = trainer.Phone;

                await ctx.SaveChangesAsync();

            }

            catch (Exception ex)

            {

                throw new TrainerException(ex.Message);

            }
        }
    }
}
