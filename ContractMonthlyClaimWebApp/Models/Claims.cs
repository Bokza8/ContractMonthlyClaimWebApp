using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimWebApp.Models
{
    public class Claim
    {
        [Key]
        public string ClaimID { get; set; }

        [Required]
        public string LecturerID { get; set; }

        [Required]
        public string ContractID { get; set; }

        [Required]
        public double HoursWorked { get; set; }

        [Required]
        public double HourlyRate { get; set; }

        public string Notes { get; set; }

        public string AttachmentName { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
