using System.ComponentModel.DataAnnotations;

namespace PublicServiceManager.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(30)]
        public string MilitaryNumber { get; set; } = string.Empty;

        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Rank { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Status { get; set; } = string.Empty;

        [MaxLength(20)]
        public string NationalId { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
    }
}