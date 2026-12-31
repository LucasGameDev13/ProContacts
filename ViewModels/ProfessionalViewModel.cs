using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ProContacts.Models;
using System.ComponentModel.DataAnnotations;

namespace ProContacts.ViewModels
{
    public class ProfessionalViewModel
    {
        public List<Professional> Professionals { get; set; }
        public List<Profession> Professions { get; set; }
        public List<Gender> Genders { get; set; }
        public Filter Filters { get; set; }
    }
}
