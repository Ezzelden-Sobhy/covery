using Application.Service.Interface.Base;
using Domain.Models.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductGalleryService : IService
    {
        public Task<JqueryDataTablesPagedResults<ProductMediaVM>> GetAllDataTable(JqueryDataTablesParameters table, int id);
        public Task<bool> Add(ProductMediaVM model);
        public Task<bool> Update(ProductMediaVM model);
        public Task<bool> Delete(int PostId);
        public Task<ProductGallery?> Get(int id);
    }
}
