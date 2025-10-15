using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Data.UnitOfWork;
using Domain.Models.Category;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Application.ViewModels.Invoices;
using System.Linq.Expressions;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using Data.Context;
using AutoMapper.QueryableExtensions;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using Application.ViewModels.HomePage;
using Application.Filter.Base;
using DocumentFormat.OpenXml.Bibliography;
using Amazon.Runtime.Internal.Util;
using Application.Service.Helpers;
using Application.Service.Interface.Cache;
using Data.Service;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class SectionService : ServiceBase<Domain.Models.Sections.Section>, ISectionService
    {
        private readonly IMapper _mapper;
        private readonly IProductService  _productService;
        private readonly ICacheService _cache;
        private readonly IUserFavoriteService  _userFavoriteService;
        private readonly UnitOfWork _UoW;
        public SectionService(IMapper mapper, UnitOfWork uoW, IUserFavoriteService userFavoriteService, IProductService productService, ICacheService cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _userFavoriteService = userFavoriteService;
            _productService = productService;
            _cache = cache;
        }

        #region Dashboard

        public async Task<IEnumerable<SectionVM>?> GetAllAsync()
        {
            var sections = await _UoW.SectionRepository.GetProjectionAsync<SectionVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted, orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            return sections;
        }
        public async Task<SectionVM?> GetAsync(int id)
        {
            return await _UoW.SectionRepository.GetFirstProjectionAsync<SectionVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(Domain.Models.Sections.Section model)
        {
            try
            {
                await _UoW.SectionRepository.AddAsync(model);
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
        public async Task<bool> UpdateAsync(SectionVM model)
        {

            try
            {
                var result = _mapper.Map<Domain.Models.Sections.Section>(model);
                _UoW.SectionRepository.Update(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }

        public async Task<bool> UpdateSectionFilterData(string data, int id)
        {
            var section =await _UoW.SectionRepository.GetByIdAsync(id);
            if (section == null) return false;
            section.FilterData = data;
            _UoW.SectionRepository.Update(section);
            return await _UoW.SaveChangesAsync(isTransaction: false) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var result = await _UoW.SectionRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.SectionRepository.Update(result);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.DeleteSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }
        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.SectionRepository.Any(e => e.Id == id);
        }

        #endregion



        #region Web

        // Adjusted GetAllLightAsync method
        public async Task<IEnumerable<SectionLightVM>?> GetAllLightAsync(string language, string? userId = null)
        {
            
            var key = $"sections_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<IEnumerable<SectionLightVM>>(key);

            // otherwise load from DB...
            var data = await _UoW.SectionRepository.GetQuery()
                .Where(e => !e.Hidden)
                .OrderBy(e => e.DisplayOrder)
                .ThenByDescending(e => e.Id)
                .ProjectTo<SectionLightVM>(_mapper.ConfigurationProvider, new { language })
                .ToListAsync();
            
            
            if (userId != null && data.Any())
            {
                var favoriteProductIds = await _userFavoriteService.GetUserFavoritesAsync(userId);
                foreach (var section in data)
                {
                    if (section.SectionProducts != null)
                        foreach (var product in section.SectionProducts)
                        {
                            product.IsFavorite = favoriteProductIds.Contains(product.Id);
                        }
                }
            }

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
            
        }



        public async Task<bool> IncrementClickCount(int id)
        {

            var result = await _UoW.SectionRepository.GetByIdAsync(id);
            if (result == null)
                return false;

            result.Click += 1;
            _UoW.SectionRepository.Update(result);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                return true;
            }

            return false;
        }

        #endregion



    }
}