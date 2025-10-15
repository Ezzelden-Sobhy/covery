
using Domain.Models;

namespace Application.Service.Interface
{
    public interface IErrorMessageService
    {
        public Task<IEnumerable<ErrorMessage>> GetErrorMessagesAsync();
        public Task<ErrorMessage> GetErrorMessageAsync(int id);
        public Task<string> GetErrorMessageByKeyAsync(string key, string language);
        public Task<bool> AddErrorMessageAsync(ErrorMessage ErrorMessage);
        public Task<bool> UpdateErrorMessageAsync(ErrorMessage ErrorMessage);
        public Task<bool> DeleteErrorMessageAsync(int id);
    }
}
