using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.DAL.Models.Forms.IncrementLetterModel
{
    public class IncrementLetter
    {
        [Key]
        public int IncrementId { get; set; }

        // Employee Info
        [Required]
        public int EmployeeId { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Email { get; set; } = null!;


        [MaxLength(100)]
        public string? Designation { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        // Increment Details
        [Required]
        public decimal CurrentSalary { get; set; }

        [Required]
        public decimal IncrementAmount { get; set; }

        [Required]
        public decimal NewSalary { get; set; }

        [Required]
        public DateTime EffectiveFrom { get; set; }

        // Letter Info
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        public string? Reason { get; set; }

        public string? TermsAndConditions { get; set; }

        [MaxLength(500)]
        public string? PdfUrl { get; set; }

        // Audit / Tenant
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    }
}
