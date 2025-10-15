using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Product;
using Domain.Models.Product;
using Domain.Models.Sections;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ISectionCategoryService : IService
    {
        public Task<bool> Add(SectionCategory model);
        public Task<bool> Delete(int Id);
        public Task<SectionCategory?> Get(int id);
        public Task<JqueryDataTablesPagedResults<SectionCategoryVM>> GetAllDataTable(JqueryDataTablesParameters table, int id);
        public Task<bool> Update(SectionCategoryVM model);
        public  Task<bool> AddCategoriesToSection(int sectionId, IEnumerable<int> catIds);
    }
}
