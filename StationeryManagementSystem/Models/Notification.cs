using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StationeryManagementSystem.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        [Column("NotificationId")]
        public int NotificationId { get; set; }

        [Required]
        [Column("EmployeeNo")]
        public int EmployeeNo { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("Message")]
        public string Message { get; set; } = null!;

        [Column("IsRead")]
        public bool IsRead { get; set; } = false;

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
