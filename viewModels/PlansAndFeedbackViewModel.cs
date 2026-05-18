// ViewModels/PlansAndFeedbackViewModel.cs
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using System.Collections.Generic;


namespace NEXUS_SERVICE_MARKETING_SYSTEM.viewModels
{

    public class PlansAndFeedbackViewModel
    {
        public List<Plan> Plans { get; set; }
        public List<Feedback> Feedbacks { get; set; }
        public List<Product> products { get; set; }


    }

}
