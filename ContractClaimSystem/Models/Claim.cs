using System;
using System.ComponentModel.DataAnnotations;

namespace ContractClaimSystem.Models
{
    public enum ClaimStatus
    {
        Submitted,
        Pending,
        Approved,
        Rejected,
        Settled
    }

    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        [Required, StringLength(100)]
        public string LecturerName { get; set; }

        [Required, EmailAddress]
        public string LecturerEmail { get; set; }

        [Required, StringLength(100)]
        public string LecturerDepartment { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public double HoursWorked { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public double HourlyRate { get; set; }

        [DataType(DataType.Currency)]
        public double TotalAmount => Math.Round(HoursWorked * HourlyRate, 2);

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        [Required]
        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;

        public string? SupportingDocumentName { get; set; }
        public string? SupportingDocumentPath { get; set; }
    }
}
