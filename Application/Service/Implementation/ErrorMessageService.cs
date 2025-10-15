using Microsoft.EntityFrameworkCore;
using Application.Service.Interface;
using Data.Context;
using Domain.Models;

namespace Application.Service.Implementation
{
    public class ErrorMessageService : IErrorMessageService
    {
        private readonly WriteDbContext _context;

        public ErrorMessageService(WriteDbContext context)
        {
            _context = context;
        }



        public async Task<IEnumerable<ErrorMessage>> GetErrorMessagesAsync()
        {
            return await _context.ErrorMessage.Where(e => e.Deleted != true)
                .OrderBy(e => e.DisplayOrder)
                .ThenBy(e => e.Id)
                .ToListAsync();
        }

        public async Task<bool> AddErrorMessageAsync(ErrorMessage ErrorMessage)
        {

            try
            {
                await _context.AddAsync(ErrorMessage);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public async Task<bool> UpdateErrorMessageAsync(ErrorMessage ErrorMessage)
        {

            try
            {
                _context.Update(ErrorMessage);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public async Task<bool> DeleteErrorMessageAsync(int id)
        {
            try
            {
                var ErrorMessage = await _context.ErrorMessage.FirstOrDefaultAsync(m => m.Id == id);
                if (ErrorMessage == null)
                {
                    throw new Exception();
                }
                    _context.ErrorMessage.Remove(ErrorMessage);
                    await _context.SaveChangesAsync();

                    return true;

            }
            catch (Exception ex)
            {
            return false;
            }

        }

        public async Task<ErrorMessage?> GetErrorMessageAsync(int id)
        {
            return await _context.ErrorMessage.Where(e => e.Id == id).OrderBy(e => e.DisplayOrder).ThenBy(e => e.Id).FirstOrDefaultAsync();
        }

        public async Task<string?> GetErrorMessageByKeyAsync(string key, string language)
        {
            return await _context.ErrorMessage.Where(e => e.Key == key && e.Deleted != true).OrderBy(e => e.DisplayOrder)
                .ThenBy(e => e.Id).Select(e => language == "ar" ? e.ArDescription : e.EnDescription).FirstOrDefaultAsync();
        }
    }
}
