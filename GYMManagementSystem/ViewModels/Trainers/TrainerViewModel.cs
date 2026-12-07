using GYMManagementSystem.Entites.Enums;

namespace GYMManagementSystem.ViewModels.Trainers
{
    public class TrainerViewModel
    {
        public int Id { get; set; } 
        public string Name { get; set; } 
        public string Email { get; set; } 
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Specialties { get; set; }
        public string Gender { get; set; }
        public string HireDate { get; set; }
        public string DateOfBirth { get; set; }
    }
}
