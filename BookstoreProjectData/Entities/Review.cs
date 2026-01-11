using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookstoreProjectData.Entities
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Book))]
        public int? BookId { get; set; }
        public Book? Book { get; set; }


        [ForeignKey(nameof(User))]
        public string UserId {  get; set; } 
        [Required]
        public User? User { get; set; }

        [Required]
        [StringLength(2000)]
        public string Text { get; set; } = null!;
        [Required]
        public DateTime DateAndTime { get; set; }
    }
}
