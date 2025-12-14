using System.ComponentModel.DataAnnotations;

namespace Handrau_Andrei_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        

        [Display(Name = "Full Name")]
        public string FullName => FirstName + " " + LastName;

        public ICollection<Book>? Books { get; set; }
    }
}
