using Application.DTO.User;

namespace Application.ViewModels
{


    public class IdentityResultViewModel {
        public IEnumerable<ErrorRequestViewModel> Errors { get; set; }
        public bool Succeeded { get; set; }
        public int? ItemId { get; set; }
        public string UserId { get; set; }
        public string Msg { get; set; }
        public UserReadDto Data { get; set; }
    }

    public class ErrorRequestViewModel {
        public string? Code { get; set; }
        public string? Description { get; set; }
    }
   

}
