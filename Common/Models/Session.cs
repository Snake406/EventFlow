using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Common.Models
{
    public class Session
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]

        public string Speaker { get; set; }
        [Required]

        public DateTime StartTime { get; set; }
        [Required]

        public DateTime EndTime { get; set; }
        [Required]
        public string Room { get; set; }

        // Foreign key
        [Required]
        [ForeignKey(nameof(Event))]
        public int EventId { get; set; }

        // Navigation property
        public virtual required Event Event { get; set; }
    }
}
