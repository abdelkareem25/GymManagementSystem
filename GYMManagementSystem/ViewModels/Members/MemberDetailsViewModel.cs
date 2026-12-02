namespace GYMManagementSystem.ViewModels.Members
{
    public class MemberDetailsViewModel: MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
