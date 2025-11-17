using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Vaida_Simona_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First name")]
        public string FirstName { get; set; }

        [Display(Name = "Last name")]
        public string LastName { get; set; }

        // Navigation property (opțional, util pentru relația 1-M)
        public ICollection<Book>? Books { get; set; }
    }
}
