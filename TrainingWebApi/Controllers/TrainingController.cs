using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;
namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainingController : ControllerBase
    {
        ITrainingRepository trainingRepo;
        public TrainingController(ITrainingRepository repository)
        {
            trainingRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Training> Trainings = await trainingRepo.GetAllTrainingsAsync();
            return Ok(Trainings);
        }
        [HttpGet("{trainingid}")]
        public async Task<ActionResult> Get(int trainingid)
        {
            try
            {
                Training training = await trainingRepo.GetTrainingAsync(trainingid);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByTrainer/{trainerid}")]
        public async Task<ActionResult> GetByTrainer(int trainerId)
        {

            try
            {

                List<Training> trainings = await trainingRepo.GetAllTrainingsByTrainerAsync(trainerId);
                return Ok(trainings);

            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }


        }
        [HttpGet("ByTechnology/{tid}")]
        public async Task<ActionResult> TechnologiesinTraining(int tid)
        {

            try
            {

                List<Training> trainings = await trainingRepo.GetAllTechnologiesInTrainingAsync(tid);
                return Ok(trainings);

            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }


        }
        [HttpPost]
        public async Task<ActionResult> Post(Training training)
        {
            try
            {
                await trainingRepo.NewTrainingAsync(training);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("Trainer")]
        public async Task<ActionResult> PostTrainer(Trainer trainer)

        {

            try

            { 
                await trainingRepo.InsertTrainerAsync(trainer);
                return Ok(trainer);

            }

            catch (TrainingException ex)
            {

                return BadRequest(ex.Message);

            }

        }

        [HttpPost("Technology")]

        public async Task<ActionResult> PostTechnology(Technology technology)

        {
            try

            {
                await trainingRepo.InsertTechnologyAsync(technology);
                return Ok(technology);

            }

            catch (TrainingException ex)

            {

                return BadRequest(ex.Message);

            }

        }

        [HttpPut("{trainingid}")]
        public async Task<ActionResult> Put(int trainingid, Training training)
        {
            try
            {
                await trainingRepo.UpdateTrainingAsync(trainingid, training);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{trainingid}")]
        public async Task<ActionResult> Delete(int trainingid)
        {
            try
            {
                await trainingRepo.DeleteTrainingAsync(trainingid);
                return Ok();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
