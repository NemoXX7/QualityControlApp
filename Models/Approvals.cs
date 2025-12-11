using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QualityControlApp.Models
{
    public class Approvals
    {
        public int ApprovalsId { get; set; }

        [Required(ErrorMessage = "Please enter a project name")]
        [MaxLength(100)]
        public string ProjectName { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        [Range(5000.00, 9999999999.99, ErrorMessage = "Amount should be between 5000.00 and 9999999999.99")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "R {0:N2}", ApplyFormatInEditMode = false)]
        [Required(ErrorMessage = "Please enter an amount in ZAR")]
        public decimal Amount { get; set; }

        public bool ManagerApproved { get; set; }

        public bool DirectorApproved { get; set; }

        public bool CEOApproved { get; set; }

        public bool Status { get; set; }

        public string? CapturedBy { get; set; } //Anybody can capture a new approval request

        [NotMapped]
        public bool IsDirectorApprovalRequired => Amount >= 25000;

        [NotMapped]
        public bool IsCEOApprovalRequired => Amount >= 100000;

        public void UpdateStatus()
        {
            // Determine if all required approvals are done
            bool managerApproved = ManagerApproved;
            bool directorApproved = !IsDirectorApprovalRequired || DirectorApproved;
            bool ceoApproved = !IsCEOApprovalRequired || CEOApproved;

            Status = managerApproved && directorApproved && ceoApproved;
        }

        [NotMapped]
        public bool NewStatus =>
            ManagerApproved &&
            (!IsDirectorApprovalRequired || DirectorApproved) &&
            (!IsCEOApprovalRequired || CEOApproved);
    }
}
