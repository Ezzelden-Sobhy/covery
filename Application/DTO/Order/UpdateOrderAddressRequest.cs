
namespace Application.DTO.Order
{
    public class UpdateOrderAddressRequest
    {
        public int OrderId { get; set; }
        public int UserAddressId { get; set; }
    }
    public class OtpRequestModel
    {
        public string Method { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
    }
}
