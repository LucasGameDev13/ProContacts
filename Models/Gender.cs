using System.ComponentModel.DataAnnotations;

namespace ProContacts.Models
{
    public class Gender
    {
        public string GenderId { get; set; }
        [Required(ErrorMessage = "Please, inform a gender")]public string Name { get; set; }
    }
}
