using Application.Service.Interface.Base;
using Application.ViewModels;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ISubscriberService : IService
    {
       public  Task<bool> AddAsync(SubscriberVM model);
        public Task<bool> AnyAsync(string email);
        public Task<IEnumerable<Subscriber>> GetAllAsync();
    }
}
