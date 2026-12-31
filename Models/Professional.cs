using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ProContacts.Models
{
    public class Professional
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please, a name")] public string Name { get; set; }
        [Required(ErrorMessage = "Please, an age")] public int Age { get; set; }
        [Required(ErrorMessage = "Please, an email")] public string Email { get; set; }
        [Required(ErrorMessage = "Please, phone number")] public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please, inform a profession description")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please, inform a gender")] public string GenderId { get; set; }
        [ValidateNever] public Gender Gender { get; set; }

        [Required(ErrorMessage = "Please, inform a profession")] public string ProfessionId { get; set; }
        [ValidateNever] public Profession Profession { get; set; }
    }
}
