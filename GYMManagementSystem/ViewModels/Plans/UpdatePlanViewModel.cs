using System.ComponentModel.DataAnnotations;

namespace GYMManagementSystem.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage ="Description Is Required")]
        [StringLength(200,ErrorMessage = "Description Must Be Between 5 TO 200",MinimumLength = 5)]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Durations Days are Required")]
        [Range(1,365, ErrorMessage = "Duration Must Be Between 1 To 365")]
        [Display(Name="Duration (Days)")]
        public int DurationDay {  get; set; }
        [Required(ErrorMessage = "Price Days are Required")]
        [Range(1, 365, ErrorMessage = "Price Must be Grater Than 0")]
        [Display(Name = "Price (EGY)")]
        public decimal Price {  get; set; }

    }
}
