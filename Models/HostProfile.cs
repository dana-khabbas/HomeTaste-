namespace graduation_proj.Models
{
    public class HostProfile
    {
        public int HostProfileId { get; set; }
        public string UserId { get; set; }
        public string Bio { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public bool IsApproved { get; set; } = false;

    
        public ApplicationUser User { get; set; }
    }
}