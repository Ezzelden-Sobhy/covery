using Application.Filter.Base;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.HomePage;
using Application.ViewModels.TopFilter;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Wordprocessing;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using X.PagedList;

namespace Application.Service.Implementation
{
    public class ProductPageService : ServiceBase<HomePageDto> , IProductPageService
    {
        private IProductService  _productService;
        private ICategoryService   _categoryService;

        public ProductPageService(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<ProductPageDto> ProductPageAsync(string language, SortBy sortBy, List<int>? catIds = null, int? setId = null, string? search = null, string? userId = null, int? p = 1, int? pageSize = 12 , List<string>? filterNames = null, int? tagId = null)
        {
            var nextPage = p ?? 1;
            var count = 0;

            var result = new ProductPageDto();

            if (catIds != null && catIds.Any())
            {
                var categories = _categoryService.GetAllWebAsync(language, catIds);

                if (categories != null)
                {
                    count = await categories.CountAsync();
                    if (count > 0)
                    {
                        var categoryPagedList = await categories.ToPagedListAsync(nextPage, pageSize??12);
                        result.Categories = categoryPagedList;
                        result.CurrentPage = nextPage;
                        result.PageSize = pageSize;
                        result.Total = count;
                        return result;
                    }
                }
            }

            var products = _productService.GetProductsDtoAsync(language, catIds, setId, search, userId, filterNames, tagId);
            if (products != null)
            {
                products = ApplySorting(products, sortBy);
                count = await products.CountAsync();
                var productPagedList = await products.ToPagedListAsync(nextPage, pageSize??12);

                result.Products = productPagedList;
                result.SortBy = sortBy;
                result.CurrentPage = nextPage;
                result.PageSize = pageSize;
                result.Total = count;
            }

            return result;
        }

        private IQueryable<SectionProductLightVM> ApplySorting(IQueryable<SectionProductLightVM> products, SortBy sortBy)
        {
            return sortBy switch
            {
                SortBy.PriceLowToHigh => products.OrderBy(p => p.ProductPrice),
                SortBy.PriceHighToLow => products.OrderByDescending(p => p.ProductPrice),
                SortBy.Newest => products.OrderByDescending(p => p.CreatedOnUtc),
                SortBy.Oldest => products.OrderBy(p => p.CreatedOnUtc),
                _ => products.OrderBy(p => p.DisplayOrder).ThenByDescending(p => p.Id)
            };
        }

    }
}
