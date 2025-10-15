using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Tag;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class TagService : ServiceBase<Tag>, ITagService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public TagService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard


        public async Task<IEnumerable<TagVM>> GetAllAsync()
        {
            return await _UoW.TagRepository.GetProjectionAsync<TagVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted , orderBy: e=>e.OrderBy(e=>e.DisplayOrder).ThenByDescending(e=>e.Id));
        }
        public async Task<bool> AddAsync(TagVM model)
        {
            try
            {
                var Tag = _mapper.Map<Tag>(model);

                await _UoW.TagRepository.AddAsync(Tag);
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
        public async Task<bool> UpdateAsync(TagVM model)
        {

            try
            {

                var Tag = _mapper.Map<Tag>(model);
                _UoW.TagRepository.Update(Tag);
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
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var Tag = await _UoW.TagRepository.GetByIdAsync(id);
                if (Tag != null)
                {

                    Tag.Deleted = true;
                    _UoW.TagRepository.Update(Tag);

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
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }
        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.TagRepository.Any(e => e.Id == id && e.Hidden != true);
        }
        public async Task<TagVM?> GetAsync(int id)
        {
            return await _UoW.TagRepository.GetFirstProjectionAsync<TagVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id );
        }
        public async Task<MultiSelectList> GetMultiSelectList(IEnumerable<int>? selected = null)
        {
            var tags = await GetAllAsync();

            var result = tags.Where(c => !c.Hidden).Select(c => new
            {
                c.Id,
                EnName = c.EnName
            }).ToList();
            var listOftags = new MultiSelectList(result, "Id", "EnName", selected);
            return listOftags;
        }




        #endregion

        #region Web

        public async Task<IEnumerable<SelectListVM>> GetAllLightAsync(string language)
        {
            return await _UoW.TagRepository.GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => !e.Deleted && !e.Hidden);
        }

        #endregion



    }
}
