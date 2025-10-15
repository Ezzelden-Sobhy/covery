function updatePriceInCardProduct(productId)
{
    $.ajax({
        url: '@Url.Action("CalculatePrice", "Products")',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            productId: productId
        }),
        success: function (result)
        {
            $(`#updatePriceInCardProduct[data-product-id="${productId}"]`).html(result);
        },
        error: function (xhr, status, error)
        {
            console.error('Error updating price:', error);
        }
    });
}
