namespace TraniningPortalBlazorApp.Models
{
    public class Training
    {
        public int TrainingId { get; set; }

        public int TrainerId { get; set; }

        public int TechnologyId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public virtual Trainer Trainer { get; set; }

        public Technology Technology { get; set; }
    }
}
