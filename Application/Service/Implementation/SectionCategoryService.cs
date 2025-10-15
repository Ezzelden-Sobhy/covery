using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using AutoMapper;
using Data.UnitOfWork;

using Domain.Models;
using Domain.Models.Product;
using Domain.Models.Sections;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class SectionCategoryService : ServiceBase<SectionCategory> , ISectionCategoryService
    {
        private readonly UnitOfWork _UoW;
        private readonly IMapper  _mapper;

        public SectionCategoryService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard
        public async Task<JqueryDataTablesPagedResults<SectionCategoryVM>> GetAllDataTable(JqueryDataTablesParameters table, int id)
        {
            var q = table?.Search?.Value?.ToLower() ?? string.Empty;

            var result = await _UoW.SectionCategoryRepository.GetDataTableProjectionAsync<SectionCategoryVM>(
                query: query =>
                {
                    query = query.Where(e => !e.Deleted && e.SectionId == id);

                    if (!string.IsNullOrWhiteSpace(q))
                    {
                        query = query.Where(e =>
                            (e.Category != null && e.Category.EnName.ToLower().Contains(q)) ||
                            (e.Category != null && e.Category.ArName.ToLower().Contains(q))
                        );
                    }

                    query = query.OrderByDescending(e => e.CreatedOnUtc);

                    return query;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }


        public async Task<bool> Add(SectionCategory model)
        {
            try
            {


                await _UoW.SectionCategoryRepository.AddAsync(model);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            PushLog(Message(CommandResultType.CreationFailed));
            return false;

        }

        public async Task<bool> Update(SectionCategoryVM model)
        {
            try
            {
                var result = await _UoW.SectionCategoryRepository.GetQuery().Where(e => model.Id == e.Id).FirstOrDefaultAsync();
                if (result != null)
                {

                    result.CategoryId = model.CategoryId;
                    result.DisplayOrder = model.DisplayOrder;
                    result.Hidden = model.Hidden;
                    result.UpdatedOnUtc = Extantion.AddUtcTime();

                    _UoW.SectionCategoryRepository.Update(result);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }

        public async Task<bool> Delete(int Id)
        {
            try
            {
                var result = await _UoW.SectionCategoryRepository.GetFirstAsync(e => e.Id == Id);
                if (result == null)
                    return false;

                result.Deleted = true;
                _UoW.SectionCategoryRepository.Update(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.DeleteSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<SectionCategory?> Get(int id)
        {
            return await _UoW.SectionCategoryRepository.GetFirstAsync(e => e.Id == id);
        }

        public async Task<bool> AddCategoriesToSection(int sectionId, IEnumerable<int> catIds)
        {
            var sectionCategories = catIds.Select(categoryId => new SectionCategory
            {
                SectionId = sectionId,
                CategoryId = categoryId,
                DisplayOrder = 10,
            });

             await _UoW.SectionCategoryRepository.AddRangeAsync(sectionCategories);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }
            PushLog(Message(CommandResultType.CreationFailed));
            return false;
        }

        #endregion

    }
}
