using Domain.Models.Base;


namespace Domain.Models
{
    public class UserAddress : EntityBase<int>
    {
        public string Name { get; set; }
        public string MobileNumber { get; set; }
        public string? Email { get; set; }
        public string Building { get; set; }
        public string? Area { get; set; }
        public string? PinCode { get; set; }
        public string? Note { get; set; }
        public bool DefaultAddress { get; set; }

        public DateTime? AvailableFrom { get; set; }
        public DateTime? AvailableTo { get; set; }


        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public int? CityId { get; set; }
        public Domain.Models.City.City? City { get; set; }
        public int? StateId { get; set; }
        public State? State { get; set; }
        public AddressType? AddressType { get; set; }

        public string? GetAddressDetails(string? language = "en")
        {
            var building = string.IsNullOrWhiteSpace(Building) ? "N/A" : Building;
            var area = string.IsNullOrWhiteSpace(Area) ? "N/A" : Area;
            var note = string.IsNullOrWhiteSpace(Note) ? "N/A" : Note;
            var city = (language == "ar" ? City?.ArName : City?.EnName) ?? "N/A";
            var state = (language == "ar" ? State?.ArName : State?.EnName) ?? "N/A";
            var pinCode = string.IsNullOrWhiteSpace(PinCode) ? "N/A" : PinCode;
    
            return $"Flat, House no:\n {building},\n Area, Colony, Street:\n {area},\n City:\n {city},\n State:\n {state},\n Pin Code:\n {pinCode},\n Address Note:\n {note}";
        }
    }


    public enum AddressType
    {
        Home,
        Work,
    }
}