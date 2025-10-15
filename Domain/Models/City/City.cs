using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.City;

public class City : EntityBase<int>, ILocalizedName {
    
    public string ArName { get; set; }

    public string EnName { get; set; }
    public double DeliveryCharge { get; set; }
    
    public int? OdooShippingId { get; set; }
    public int? StateId { get; set; }
    public State? State { get; set; }
    public ICollection<UserAddress>? UserAddresses { get; set; }

}
