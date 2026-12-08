using System.ComponentModel.DataAnnotations;

namespace MVC_App.ViewModels.Plan
{
    public class EditPlanViewModel
    { 
        public string Name { get; set; }
        [Required(ErrorMessage ="Description is required")]
        public string Description { get; set; }
        [Range(1,365)]
        [Required(ErrorMessage = "DurationDays is required")]
        public int DurationDays { get; set; }
        [Display(Name ="Price (EGP)")]
        public decimal Price { get; set; }
    }
}
