namespace Domain.Models.Paymob;

public class CreatePaymentIntentionRequest
{
    public string? currency { get; set; }
    public object? payment_methods { get; set; }
    public decimal? amount { get; set; }
    public List<PaymobItemIntention>? items { get; set; }
    public PaymobBillingDataRequest? billing_data { get; set; }
    public CustomerInfo? customer { get; set; }
    public CreationExtras? Extras { get; set; }
    public string special_reference { get; set; }
    public int expiration { get; set; } 
}

public class PaymobItemIntention
{
    public string? name { get; set; }
    public decimal amount { get; set; }
    public string? description { get; set; }
    public int quantity { get; set; }
}
public class PaymobBillingDataRequest
{
    public string apartment { get; set; }
    public string first_name { get; set; }
    public string last_name { get; set; }
    public string street { get; set; }
    public string building { get; set; }
    public string phone_number { get; set; }
    public string country { get; set; }
    public string email { get; set; }
    public string floor { get; set; }
    public string state { get; set; }

}
public class CustomerInfo
{
    public string first_name { get; set; }
    public string last_name { get; set; }
    public string email { get; set; }
    public CustomeExtras Extras { get; set; }

}


public class CustomeExtras
{
    public int re { get; set; }
}