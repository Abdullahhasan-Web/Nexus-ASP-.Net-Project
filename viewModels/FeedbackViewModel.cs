namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class FeedbackViewModel
    {
        public Feedback NewFeedback { get; set; } = new Feedback();
        public List<Feedback> FeedbackList { get; set; } = new List<Feedback>();
    }

}
