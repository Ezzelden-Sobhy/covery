namespace Domain.Models.Paymob;

public class PaymentIntentionResponse
{
    public List<PaymentKey> payment_keys { get; set; }
    public string id { get; set; }
    public IntentionDetail intention_detail { get; set; }
    public string client_secret { get; set; }
    public List<PaymentMethod> payment_methods { get; set; }
    public string special_reference { get; set; }
    public ExtrasResponse extras { get; set; }
    public bool confirmed { get; set; }
    public string status { get; set; }
    public DateTime created { get; set; }
    public string card_detail { get; set; }
    public string Object { get; set; }
}
public class PaymentKey
{
    public int integration { get; set; }
    public string key { get; set; }
    public string gateway_type { get; set; }
    public string iframe_id { get; set; }
}

public class IntentionDetail
{
    public decimal amount { get; set; }
    public List<IntentionItem> items { get; set; }
    public string currency { get; set; }
}

public class IntentionItem
{
    public string name { get; set; }
    public decimal amount { get; set; }
    public string description { get; set; }
    public int quantity { get; set; }
}

public class PaymentMethod
{
    public int integration_id { get; set; }
    public string alias { get; set; }
    public string name { get; set; }
    public string method_type { get; set; }
    public string currency { get; set; }
    public bool live { get; set; }
}

public class ExtrasResponse
{
    public CreationExtras creation_extras { get; set; }
    public string confirmation_extras { get; set; }
}

public class CreationExtras
{
    public int ee { get; set; }
}
