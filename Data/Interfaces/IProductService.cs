using Data.DTOs;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{
    public interface IProductService
    {
        public Task<IEnumerable<ProductModel>> FindAll();
        public Task<ProductModel> FindOneById(FindProductByIdDTO dto);
        public Task<ProductModel> CreateProduct(CreateProductDTO dto);
        public Task<ProductModel> UpdateProduct(int id, UpdateProductDTO dto);
        public Task<ProductModel> DeleteProduct(DropProductDTO dto);
    }
}
