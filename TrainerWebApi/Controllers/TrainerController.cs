using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainerLibrary.Models;
using TrainerLibrary.Repos;

namespace TrainerWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        ITrainerRepository trainerRepo;
        public TrainerController(ITrainerRepository repository)
        {
            trainerRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Trainer> Trainers = await trainerRepo.GetAllTrainersAsync();
            return Ok(Trainers);
        }
        [HttpGet("{trainerid}")]
        public async Task<ActionResult> Get(int trainerid)
        {
            try
            {
                Trainer trainer = await trainerRepo.GetTrainerByIdAsync(trainerid);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByType/{type}")]

        public async Task<ActionResult> GetByType(string type)

        {

            try

            {

                List<Trainer> trainers = await trainerRepo.GetTrainerByTypeAsync(type);

                return Ok(trainers);

            }

            catch (TrainerException ex)

            {

                return NotFound(ex.Message);

            }


        }

        [HttpPost]
        public async Task<ActionResult> Post(Trainer trainer)
        {
            try
            {
                await trainerRepo.NewTrainerAsync(trainer);
                HttpClient client = new HttpClient()
                {
                    BaseAddress = new Uri("http://localhost:5031/api/training/")
                };

                client.PostAsJsonAsync("Trainer", new { trainer.TrainerId });



                return Created($"api/trainer/{trainer.TrainerId}", trainer);
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{trainerid}")]
        public async Task<ActionResult> Put(int trainerid, Trainer trainer)
        {
            try
            {
                await trainerRepo.UpdateTrainerAsync(trainerid, trainer);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{trainerid}")]
        public async Task<ActionResult> Delete(int trainerid)
        {
            try
            {
                await trainerRepo.DeleteTrainerAsync(trainerid);
                return Ok();
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
