using GYMManagementSystem.Entites.Enums;
using System.ComponentModel.DataAnnotations;

namespace GYMManagementSystem.ViewModels.Members
{
    public class CreateMemberViewModel
    {

        [Required(ErrorMessage = "Please enter a name.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string Name { get; set; } = default!;


        [Required(ErrorMessage = "Please enter an email.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [DataType(DataType.EmailAddress)]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = default!;


        [Required(ErrorMessage = "Please enter a phone number.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Please enter a valid phone number.")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Please enter a date of birth.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Please select a gender.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Please select a valid gender.")]
        public Gender Gender { get; set; }


        [Required(ErrorMessage = "Please select a membership type.")]
        [Display(Name = "Building Number")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid building number.")]
        public int BuildingNumber { get; set; }


        [Required(ErrorMessage = "Please enter a street.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces.")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Please enter a street.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces.")]
        public string Street { get; set; } = default!;


    }
}
