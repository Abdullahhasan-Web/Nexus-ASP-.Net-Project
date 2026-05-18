using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.viewModels
{
    public class CheckoutViewModel
    {
        [Required]
        public string ShippingAddress { get; set; }
    }
}
