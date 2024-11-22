using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace TaskOneDraft.Models
{
    public class Claims
    {
        // prop tab tab !!!!!
        [Required]
        public int Id { get; set; }
        [Required]
        public string LecturerID { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public DateTime ClaimsPeriodStart { get; set; }
        [Required]
        public DateTime ClaimsPeriodEnd { get; set; }
        [Required]
        public int HoursWorked { get; set; }
        [Required]
        public int RatePerHour { get; set; }
        [Required]
        public int TotalAmount { get; set; }
        public string? DescriptionOfWork { get; set; }
        public string? FilePath { get; set; } // For storing the path to the uploaded file
        public string? FileName { get; set; } 
        public string? FileType { get; set; } 
        public long? FileSize { get; set; }

        [NotMapped]
        public List<IFormFile> SupportingDocuments { get; set; }

        //status tag/ property
        private string _status = "Pending"; 
        public string Status
        {
            get => _status;
            set => _status = value ?? "Pending"; 
        }

       
        public Claims()
        {
            Status = "Pending"; 
        }
    }
}
