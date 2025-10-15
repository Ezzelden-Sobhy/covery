using Domain.Models.Order;

namespace Application.ViewModels;

public class PaymentResopnseVM : ResponseModel
{
    public bool Sucess { get; set; }
    public string? Link { get; set; }
    public PaymentType Type { get; set; }
}
