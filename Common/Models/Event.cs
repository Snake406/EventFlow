using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Common.Models
{
    //Models will be the data containers/ define the data
    //Models will be used to design the database
    public class Event
    {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int Id { get; set; }

            [Required]
            public string Title { get; set; }
            [Required]
            public string Description { get; set; }

            [Required]
            public DateTime Date { get; set; }
            [Required]
            public string Venue { get; set; }
            [Required]
            public string Category { get; set; }
            [Required]
            public string Organiser { get; set; }

            [Column(TypeName = "decimal(10,2)")]
            public decimal TicketPrice { get; set; }

            public int Capacity { get; set; }

            [StringLength(500)]
            public string? ImagePath { get; set; }

            // Navigation property
            public virtual ICollection<Session> Sessions { get; set; }= new List<Session>();
        //test
        }
    }