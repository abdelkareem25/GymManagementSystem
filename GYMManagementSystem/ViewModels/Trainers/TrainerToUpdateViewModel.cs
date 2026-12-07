using GYMManagementSystem.Entites.Enums;

namespace GYMManagementSystem.ViewModels.Trainers
{
    public class TrainerToUpdateViewModel : TrainerViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public Speciality Specialties { get; set; }
        public int BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
    }
}
