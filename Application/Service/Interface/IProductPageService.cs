using Application.ViewModels;
using Application.ViewModels.TopFilter;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductPageService
    {
       public Task<ProductPageDto> ProductPageAsync(string language, SortBy sortBy, List<int>? catIds = null, int? setId = null, string? search = null, string? userId = null, int? p = 1, int? pageSize = 12, List<string>? filterNames = null, int? tagId = null);
    }
}
