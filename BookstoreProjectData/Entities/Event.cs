using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BookstoreProjectData.Entities
{
    public class Event
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
        [Required]
        public DateTime DateAndTime { get; set; }

        [ForeignKey(nameof(Author))]
        public int? AuthorId { get; set; }

        [Required]
        public Author? Author { get; set; }
    }
}
