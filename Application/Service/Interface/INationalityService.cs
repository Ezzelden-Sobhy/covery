using Application.Service.Interface.Base;
using Application.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface INationalityService : IService
    {
       public Task<bool> AddAsync(NationalityVM NationalityVM);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<NationalityVM>> GetAllAsync();
        public Task<NationalityVM?> GetAsync(int id);
        public Task<SelectList> GetSelectListAsync(int? selectedId = null, string? language = null, bool both = false);
        public Task<bool> UpdateAsync(NationalityVM NationalityVM);
    }
}
