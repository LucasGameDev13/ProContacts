namespace ProContacts.Models
{
    public class Filter
    {
        public string FilterString { get; set; }
        public string ProfessionId { get; set; }
        public string GenderId { get; set; }

        public Filter(string filterString)
        {
            FilterString = filterString ?? "all-all";
            string[] filters = FilterString.Split('-');
            ProfessionId = filters[0];
            GenderId = filters[1];
        }

        public bool HasProfession => ProfessionId.ToLower() != "all";
        public bool HasGender => GenderId.ToLower() != "all";
    }
}
