using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TraineeController : ControllerBase
    {
        ITraineeRepository traineeRepo;
        public TraineeController(ITraineeRepository repository)
        {
            traineeRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Trainee> Trainees = await traineeRepo.GetAllTraineesAsync();
            return Ok(Trainees);
        }
        [HttpGet("{trainingid}/{eid}")]
        public async Task<ActionResult> Get(int trainingid, int eid)
        {
            try
            {
                Trainee trainee = await traineeRepo.GetTraineeAsync(trainingid, eid);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByStatus/{status}")]

        public async Task<ActionResult> GetTraineeByStatus(string status)

        {

            try

            {

                List<Trainee> trainee = await traineeRepo.GetTraineesByStatusAsync(status);

                return Ok(trainee);

            }

            catch (TrainingException ex)

            {

                return NotFound(ex.Message);

            }
        }
        [HttpGet("ByTraining/{trainingId}")]

        public async Task<ActionResult> TrainingByTrainee(int trainingid)

        {

            try

            {

                List<Trainee> trainee = await traineeRepo.GetAllTrainingsByTraineeAsync(trainingid);

                return Ok(trainee);

            }

            catch (TrainingException ex)

            {

                return NotFound(ex.Message);

            }

        }

        [HttpGet("ByEmployee/{eid}")]

        public async Task<ActionResult> TraineesByEmployee(int eid)

        {

            try

            {

                List<Trainee> trainee = await traineeRepo.GetAllTraineesByEmployeeAsync(eid);

                return Ok(trainee);

            }

            catch (TrainingException ex)

            {

                return NotFound(ex.Message);

            }

        }


        [HttpPost]

         public async Task<ActionResult> Post(Trainee trainee)
         {
            try
            {
                await traineeRepo.NewTraineeAsync(trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
          
         }
        [HttpPut("{trainingid}/{eid}")]

        public async Task<ActionResult> Put(int trainingid, int eid, Trainee trainee)

        {

            try

            {

                await traineeRepo.UpdateTraineeAsync(trainingid, eid, trainee);

                return Ok(trainee);

            }

            catch (TrainingException ex)

            {

                return BadRequest(ex.Message);

            }

        }

        [HttpDelete("{trainingid}/{eid}")]

        public async Task<ActionResult> Delete(int trainingid, int eid)

        {

            try

            {

                await traineeRepo.DeleteTraineeAsync(trainingid, eid);

                return Ok();

            }

            catch (TrainingException ex)

            {

                return BadRequest(ex.Message);

            }

        }


        [HttpPost("Employee")]

        public async Task<IActionResult> Post(Employee employee)

        {

            try

            {

                await traineeRepo.InsertEmployeeAsync(employee);

                return Ok(employee);

            }

            catch (TrainingException ex)

            {

                return BadRequest(ex.Message);

            }

        }

    }
}
