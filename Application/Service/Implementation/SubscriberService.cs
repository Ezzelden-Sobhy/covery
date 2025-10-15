using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.AboutUs;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Country;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class SubscriberService : ServiceBase<Subscriber>, ISubscriberService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IMemoryCache _cache;
        public SubscriberService(IMapper mapper, UnitOfWork uoW, IMemoryCache memoryCache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = memoryCache;
        }


        public async Task<IEnumerable<Subscriber>> GetAllAsync()
        {
            return await _UoW.SubscriberRepository.GetAsync(predicate: e=> !e.Deleted , orderBy: e=>e.OrderByDescending(e=>e.CreatedOnUtc));
        }


        public async Task<bool> AddAsync(SubscriberVM model)
        {
            try
            {
                     var result = _mapper.Map<Subscriber>(model);
                await _UoW.SubscriberRepository.AddAsync(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return false;

        }


        public async Task<bool> AnyAsync(string email)
        {
            return await _UoW.SubscriberRepository.Any(e => e.Email.ToLower() == email.ToLower());
        }









    }
}
