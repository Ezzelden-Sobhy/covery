using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Data.UnitOfWork;
using Domain.Models.Category;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Application.ViewModels.Invoices;
using AutoMapper.QueryableExtensions;
using Application.ViewModels.HomePage;
using Application.ViewModels.Enums;
using Domain.Models.OdooVM;
using Application.Service.Interface.Cache;
using Application.ViewModels.Warehouse;
using Data.Service;

namespace Application.Service.Implementation
{
    public class CategoryService : ServiceBase<Category>, ICategoryService
    {
        private readonly IMapper _mapper;
        private readonly IProductService  _productService;
        private readonly UnitOfWork _UoW;
        private readonly ICacheService _cache;
        public CategoryService(IMapper mapper, UnitOfWork uoW, IProductService productService, ICacheService cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _productService = productService;
            _cache = cache;
        }

        #region Dashboard

        public async Task<IEnumerable<CategoryDatatableVM>?> GetAllAsync()
        {
            var categories =  await _UoW.CategoryRepository.GetProjectionAsync<CategoryDatatableVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted, orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            return categories ;
        }
        public async Task<IEnumerable<CategoryVM>?> GetAllParentCategoryAsync(int? id = null)
        {
            return await _UoW.CategoryRepository.GetProjectionAsync<CategoryVM>(config: _mapper.ConfigurationProvider,
                predicate:  s => (id == null || s.Id != id) && !s.Deleted  && s.ParentCategoryId == null , orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }
        public async Task<CategoryVM?> GetAsync(int id)
        {
            return await _UoW.CategoryRepository.GetFirstProjectionAsync<CategoryVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(CategoryVM CategoryVM)
        {
            try
            { 
                var category = _mapper.Map<Category>(CategoryVM);
                await _UoW.CategoryRepository.AddAsync(category);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {

                    //var info = await GetByIdAsync(category.Id);
                    //if (info != null)
                    //{
                    //    var operationType = OperationType.AddCategory;
                    //    info.CategoryId = category.OdooCategoryId;
                    //    info.BarcodePrefix = Extantion.GenerateUniquePrefix();
                    //    info.TagPrefix = Extantion.GenerateUniquePrefix();
                    //    info.OperationType = operationType;
                    //    var message = JsonSerializer.Serialize(info);
                    //    await _odooService.SendSQS(message, operationType);
                    //}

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
        public async Task<bool> UpdateAsync(CategoryVM CategoryVM)
        {

            try
            {
                var category = _mapper.Map<Category>(CategoryVM);
                _UoW.CategoryRepository.Update(category);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {

                    //var info = await GetByIdAsync(category.Id);
                    //if (info != null)
                    //{
                    //    var operationType = OperationType.EditCategory;
                    //    info.CategoryId = category.OdooCategoryId;
                    //    info.OperationType = operationType;
                    //    var message = JsonSerializer.Serialize(info);
                    //    await _odooService.SendSQS(message, operationType);
                    //}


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

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var result = await _UoW.CategoryRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.CategoryRepository.Update(result);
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
            return await _UoW.CategoryRepository.Any(e =>e.Id == id  );
        }
        public async Task<IEnumerable<WarehouseCategoryVM>> GetWareHouseCategoryAsync()
        {
            var getCategorys = await _UoW.CategoryRepository.GetProjectionAsync<WarehouseCategoryVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Hidden && e.ProductCategories.Any());

            //foreach (var category in getCategorys)
            //{
            //    if (!string.IsNullOrEmpty(category.ParentCategoryName))
            //    {
            //        category.Name = $"{category.ParentCategoryName} >> {category.Name}";
            //    }
            //}

            return getCategorys;
        }


        #endregion


        #region Select List


        public async Task<SelectList> GetCategorySelectListAsync(int? selectedId = null)
        {

            var productCategoryIds = await _productService.GetCategoryIds();
            var getCategorys = await _UoW.CategoryRepository.GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Hidden  && !productCategoryIds.Contains(e.Id)  && e.Id != selectedId);

            foreach (var category in getCategorys)
            {
                if (!string.IsNullOrEmpty(category.ParentCategoryName))
                {
                    category.Name = $"{category.ParentCategoryName} >> {category.Name}";
                }
            }

            return new SelectList(getCategorys, "Id", "Name", selectedId);
        }

        // Mult Categories for Prodcts
        public async Task<MultiSelectList> GetCategoryMultiSelectList(IEnumerable<int>? selected = null)
        {
            var categories = await GetAllAsync();
            var parentList = await _UoW.CategoryRepository.GetQuery().Where(e => !e.Deleted).Select(p => p.ParentCategoryId).ToListAsync();

            var result = categories.Where(c => !c.Hidden && !parentList.Contains(c.Id)).Select(c => new
            {
                c.Id,
                EnName = c.ParentCategory != null ? $"{c.ParentCategory.EnName} >> {c.EnName}" : c.EnName
            }).ToList();

            var listOfCategories = new MultiSelectList(result, "Id", "EnName", selected);
            return listOfCategories;
        }

        // Multi Categories for Section
        public async Task<MultiSelectList> GetMultiSCategoriesForSection(int sectionId, IEnumerable<int>? selected = null)
        {
            List<int> sectionCategoryIds = await GetCategoriesBySectionId(sectionId);
            var categories = await GetAllAsync();
            var results = categories.Where(e => !e.Hidden && !e.Deleted && !sectionCategoryIds.Contains(e.Id)).ToList();

            var listed = results.Select(e => new
            {
                e.Id,
                e.EnName
            }).ToList();

            return new MultiSelectList(listed, "Id", "EnName", selected);
        }

        public async Task<List<CategoryFilterVM>?> GetSubcategories(int parentCategoryId)
        {
            var allSubcategories = await _UoW.CategoryRepository.GetQuery().Where(e => e.ParentCategoryId == parentCategoryId && !e.Hidden && !e.Deleted)
                .ProjectTo<CategoryFilterVM>(_mapper.ConfigurationProvider)
                .ToListAsync();
            foreach (var subcategory in allSubcategories)
            {
                var subcategories = await GetSubcategories(subcategory.Id);
                if (subcategories != null && subcategories.Any())
                {
                    subcategory.Subcategories = subcategories; // Add its children
                }
            }

            return allSubcategories;
        }
        public async Task<HashSet<int>?> GetCategoryIds()
        {
            var categoryIds = await _UoW.CategoryRepository.GetQuery().Where(e => !e.Hidden && !e.Deleted)
                .Select(e=>e.Id)
                .ToListAsync();
            return categoryIds.ToHashSet();
        }

        public HashSet<int> GetDistinctIds(IList<CategoryFilterVM> categories)
        {
            {
                var ids = new HashSet<int>();

                foreach (var category in categories)
                {
                    ids.Add(category.Id); // Add current ID
                    if (category.Subcategories != null && category.Subcategories.Any())
                    {
                        var subcategoryIds = GetDistinctIds(category.Subcategories); // Recursive call
                        foreach (var id in subcategoryIds)
                        {
                            ids.Add(id);
                        }
                    }
                }

                return ids;

            }
        }

        public async Task<bool> UpdateCategoryFilterData(string data, int id)
        {
            var category =await _UoW.CategoryRepository.GetByIdAsync(id);
            if (category == null) return false;
            category.FilterData = data;
            _UoW.CategoryRepository.Update(category);
            return await _UoW.SaveChangesAsync(isTransaction: false) > 0;
        }

        private async Task<List<int>> GetCategoriesBySectionId(int sectionId)
        {
            return await _UoW.SectionCategoryRepository
                .GetQuery()
                .Where(e => e.SectionId == sectionId)
                .Select(e => e.CategoryId)
                .ToListAsync();
        }


        #endregion

        #region Web
        public async Task<IEnumerable<SelectListVM>?> GetTopCategoryAsync(string language , TopCategory category)
        {
            var key = $"get_top_category_{category}_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<IEnumerable<SelectListVM>>(key);

            // otherwise load from DB...
            
            IEnumerable<SelectListVM>? categories = null; 

            if (category  == TopCategory.IncludeInSearch)
            {
                categories = await _UoW.CategoryRepository.GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: language,
                    predicate: e => !e.Deleted && !e.Hidden && e.IncludeInSearch, orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            }
            else if (category == TopCategory.IncludeInTopMenu)
            {
                categories = await _UoW.CategoryRepository.GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: language,
                    predicate: e => !e.Deleted && !e.Hidden && e.IncludeInTopMenu, orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
            }
            else if (category == TopCategory.IncludeInFooter)
            {
                categories = await _UoW.CategoryRepository.GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: language,
                    predicate: e => !e.Deleted && !e.Hidden && e.IncludeInFooter, orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
            }
      
            // then cache it for 0 minutes
            await _cache.SetAsync(key, categories ?? new List<SelectListVM>(), Config.AbsoluteExpirationMinute);
            return categories;
        }

        public  IQueryable<SectionCategoryLightVM>? GetAllWebAsync(string language, List< int> catIds)
        {
            var categories = _UoW.CategoryRepository.GetQuery()
                .Where(e =>  e.ParentCategoryId != null && catIds.Contains(e.ParentCategoryId.Value) && !e.Hidden )
                .OrderBy(e => e.DisplayOrder)
                .ThenByDescending(e => e.Id)
                .AsNoTracking()
                .ProjectTo<SectionCategoryLightVM>(_mapper.ConfigurationProvider, new { language });

            return categories ;
        }


        public async Task<IEnumerable<Category>?> GetCategorySidebarAsync(string? language = null)
        {
            var key = $"get_category_sidebar_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<IEnumerable<Category>>(key);

            // otherwise load from DB...
            var categories = await _UoW.CategoryRepository.GetQuery().Include(e=>e.ParentCategory).Where(e => !e.Deleted && !e.Hidden)
                .OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id)
                .ToListAsync();
            
            // then cache it for 0 minutes
            await _cache.SetAsync(key, categories, Config.AbsoluteExpirationMinute);
            return categories;
            
        }

        public async Task<IEnumerable<CategoryLightVM>?> GetCategoryNavbarAsync(string? language = null)
        {
            var key = $"get_category_navbar_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<IEnumerable<CategoryLightVM>>(key);

            // otherwise load from DB...
            var categories = await _UoW.CategoryRepository.GetQuery().Include(e => e.ParentCategory).Where(e => !e.Deleted && !e.Hidden && e.IncludeInTopMenu)
                .OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id)
                .Take(Config.CategoryNavbarCount)
                .ProjectTo<CategoryLightVM>(_mapper.ConfigurationProvider , new { language })
                .ToListAsync();
            
            // then cache it for 0 minutes
            await _cache.SetAsync(key, categories, Config.AbsoluteExpirationMinute);
            return categories;
        }

        #endregion
         
        #region  Odoo 

        public async Task<OdooCategory?> GetByIdAsync(int id)
        {
            return await _UoW.CategoryRepository.GetQuery().Where(e => e.Id == id && !e.Deleted)
                .ProjectTo<OdooCategory>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }


        #endregion

    }
}