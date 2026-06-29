namespace GMS.Application.DTOs.Members
{
    public class UpdateMemberDto
    {
        public string? FullName { get; set; }
        public string? Mobile { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? Address { get; set; }
        public string? Height { get; set; }
        public string? Weight { get; set; }
        public string? Status { get; set; }
        public bool? IsActive { get; set; }
    }
}