using System.Text.Json.Serialization;
using Domain.Models.OdooVM.ShippingMethods;
using Domain.Models.Order;

namespace Domain.Models.OdooVM;



#region Attribute
public class OdooProductAttributeDTVM
{
    public int Id { get; set; }
    public int OdooId { get; set; }

    public string Name { get; set; }
    public string? ArName { get; set; }

    
    public DateTime CreatedOnUtc { get; set; } 
    public DateTime UpdatedOnUtc { get; set; } 
}

public class OdooProductAttributeValueDTVM
{
    public int Id { get; set; }

    public int OdooValueId { get; set; }

    public string Name { get; set; }
    
    
    public DateTime CreatedOnUtc { get; set; } 
    public DateTime UpdatedOnUtc { get; set; } 
}


public class OdooProductAttributeVM
{
    [JsonPropertyName("id")]
    public int OdooId { get; set; }
    [JsonPropertyName("name")]

    public string Name { get; set; }
    
    [JsonPropertyName("ArName")]
    public string? ArName { get; set; }

    
    [JsonPropertyName("values")]
    public ICollection<OdooProductAttributeValueVM>? Values { get; set; }
}

public class OdooProductAttributeValueVM
{
    [JsonPropertyName("id")]

    public int OdooValueId { get; set; }
    [JsonPropertyName("name")]

    public string Name { get; set; }
    
    [JsonPropertyName("ArName")]
    public string? ArName { get; set; }
    
}

public class OdooProductAttributeResponse
{
    [JsonPropertyName("data")]
    public OdooProductAttributeResponseData? Data { get; set; }

}
public class OdooProductAttributeResponseData
{
    
    [JsonPropertyName("message")]
    public string? Message  { get; set; }

    [JsonPropertyName("attributes")]
    public List<OdooProductAttributeVM>? Attributes { get; set; }
}
#endregion

#region Products

public class OdooProductDTVM
{
    public int Id { get; set; }
    
    public DateTime CreatedOnUtc { get; set; } 
    public DateTime UpdatedOnUtc { get; set; } 
    
    public int OdooProductId { get; set; }

    public string Name { get; set; }
    public string? ArName { get; set; }
    
    public string? Description { get; set; }
    
    public string? CategoryName { get; set; }
    
    public int? CategoryId { get; set; }
}


public class OdooProductVariantDTVM
{
    public int Id { get; set; }
    
    public DateTime CreatedOnUtc { get; set; } 
    public DateTime UpdatedOnUtc { get; set; } 
    
    public int VariantId { get; set; }
  
    public string? SKU { get; set; }
    
    public decimal? Price { get; set; }
    
    public double? QTY { get; set; }
    
    public string? Description { get; set; }
}



public class OdooProductVariantLineDTVM
{
    public int Id { get; set; }
    
    public DateTime CreatedOnUtc { get; set; } 
    
    public DateTime UpdatedOnUtc { get; set; } 
    
    public int LineId { get; set; }
  
    public string? AttributeName { get; set; }
    
    public string? ValueName { get; set; }
    
    public string? ValueIds { get; set; }
}


public class OdooProductsResponseData
{
    
    [JsonPropertyName("message")]
    public string? Message  { get; set; }

    [JsonPropertyName("products")]
    public List<OdooProductVM>? Products { get; set; }
}


public class OdooProductVM
{
    [JsonPropertyName("template_id")]
    public int OdooProductId { get; set; }
    [JsonPropertyName("name")]

    public string Name { get; set; }
    
    [JsonPropertyName("ArName")]
    public string? ArName { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    
    [JsonPropertyName("category")]
    public string? CategoryName { get; set; }
    
    [JsonPropertyName("category_id")]
    public int? CategoryId { get; set; }
    
    [JsonPropertyName("variants")]
    public ICollection<OdooProductVariantVM>? Variants { get; set; }
}

public class OdooProductVariantVM
{
    [JsonPropertyName("template_id")]
    public int? OdooProductId { get; set; }
    
    [JsonPropertyName("variant_id")]
    public int VariantId { get; set; }
  
    [JsonPropertyName("sku")]
    public string? SKU { get; set; }
    
    [JsonPropertyName("price")]
    public decimal? Price { get; set; }
    
    [JsonPropertyName("qty_available")]
    public double? QTY { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("attribute_lines")]
    public List<OdooProductVariantLineVM>? Lines { get; set; }
    
}

public class OdooWarehouseProductVariantVM
{
    [JsonPropertyName("template_id")]
    public int? OdooProductId { get; set; }
    
    [JsonPropertyName("variant_id")]
    public int VariantId { get; set; }
    
    [JsonPropertyName("qty_available")]
    public double? QTY { get; set; }
    
    
}

public class OdooWarehouseProductVariantWithQuantityVM
{
    
    [JsonPropertyName("template_id")]
    public int? OdooProductId { get; set; }
    
    [JsonPropertyName("variant_id")]
    public int? VariantId { get; set; }
    
    [JsonPropertyName("qty_available")]
    public double? QTY { get; set; }
    

}

public class OdooWarehouseProductVariantWithQuantityResponseVM
{
    
    [JsonPropertyName("variant_id")]
    public int VariantId { get; set; }
    
    [JsonPropertyName("qty_available")]
    public double? QTY { get; set; }
    
    [JsonPropertyName("allow")]
    public bool Allow { get; set; } = false;
    
    [JsonPropertyName("covery_stock_qty")]

    public int StockQuantity { get; set; }

    [JsonPropertyName("covery_available_qty")]

    public int AvailableQuantity { get; set; }

    [JsonPropertyName("covery_saved_qty")]
    public int SavedQuantity { get; set; }
}
public class OdooProductVariantLineVM
{
    [JsonPropertyName("id")]
    public int LineId { get; set; }
  
    [JsonPropertyName("attribute_name")]
    public string? AttributeName { get; set; }
    
    [JsonPropertyName("value_name")]
    public string? ValueName { get; set; }
    
    [JsonPropertyName("value_id")]
    public int? ValueIds { get; set; }
    
    
}

public class OdooProductsResponse
{
    [JsonPropertyName("data")]
    public OdooProductsResponseData? Data { get; set; }

}


public class OdooUpdateOrderVM
{
    [JsonPropertyName("orderId")]
    public string OdooOrderId { get; set; }
    
    [JsonPropertyName("status")]
    public OrderStatus OrderStatus { get; set; }
    
}

public class OdooUpdateReturnOrderCreditLineVM
{
    [JsonPropertyName("credit_note_id")]
    public int CreditNoteId { get; set; }
    
    [JsonPropertyName("status")]
    public OdooReturnStatus OdooReturnStatus { get; set; }
    
    [JsonPropertyName("amount")]
    public double? Amount { get; set; }
    
}

#endregion

#region Category
public class OdooCategoryResponseData
{
    
    [JsonPropertyName("message")]
    public string? Message  { get; set; }

    [JsonPropertyName("categories")]
    public List<OdooCategoryVM>? Categories { get; set; }
}


public class OdooCategoryVM
{
    
    [JsonPropertyName("parent_name")]
    public string? CategoryName { get; set; }
    
    [JsonPropertyName("parent_id")]
    public int? ParentCategoryId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("ArName")]
    public string? ArName { get; set; }
    
    [JsonPropertyName("id")]
    public int OdooCategoryId { get; set; }
}
public class OdooCategoryResponse
{
    [JsonPropertyName("data")]
    public OdooCategoryResponseData? Data { get; set; }
}


public class OdooCustomerResponse
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("data")]
    public OdooCustomerResponseData? Data { get; set; }
}

public class OdooOrderResponse
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("data")]
    public OdooOrderResponseData? Data { get; set; }
}

public class OdooCustomerResponseData
{
    
    [JsonPropertyName("message")]
    public string? Message  { get; set; }

    [JsonPropertyName("id")]
    public int? OdooCustomerId { get; set; }
}

public class OdooOrderResponseData
{
    
    [JsonPropertyName("message")]
    public string? Message  { get; set; }

    [JsonPropertyName("id")]
    public string? OdooOrderId { get; set; }
}

public class OdooCategoryDTVM
{
    public int Id { get; set; }
    
    public DateTime CreatedOnUtc { get; set; } 

    public DateTime UpdatedOnUtc { get; set; } 
    
    public int? ParentOdooCategoryId { get; set; }
    
    public int OdooCategoryId { get; set; }

    public string Name { get; set; }
    
    public string? ArName { get; set; }
    
    public string? ParentCategoryName { get; set; }

}

public class OdooShippingMethodResponse
{
    [JsonPropertyName("data")]
    public OdooShippingMethodDataResponse? Data { get; set; }
}


public class OdooShippingMethodDataResponse
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("methods")]
    public List<OdooShippingMethodVM>? Methods { get; set; }
}
public class OdooShippingMethodVM 
{
    [JsonPropertyName("id")]
    public int OdooShippingId { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("ArName")]
    public string? ArName { get; set; }
    
    
    [JsonPropertyName("fixed_price")]
    public double FixedPrice { get; set; }
}


public class OdooShippingMethodDTVM
{
    public int Id { get; set; }
    
    public DateTime CreatedOnUtc { get; set; } 

    public DateTime UpdatedOnUtc { get; set; } 
    
    public int? OdooShippingId { get; set; }
    
    public string Name { get; set; }
    public string? ArName { get; set; }
    
    public double? FixedPrice { get; set; }

}

#endregion


