using Application.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IHomePageService
    {
       public Task<HomePageDto> GetHomePageAsync(string language, string? UserId = null);
    }
}
