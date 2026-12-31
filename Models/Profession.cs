using System.ComponentModel.DataAnnotations;

namespace ProContacts.Models
{
    public class Profession
    {
        public string ProfessionId { get; set; }
        [Required(ErrorMessage = "Please, inform a profession")] public string Name { get; set; }
    }
}
