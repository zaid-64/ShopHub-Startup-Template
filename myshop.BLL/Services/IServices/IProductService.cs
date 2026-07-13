using myshop.Entities.Models;
using System.Collections.Generic;

namespace myshop.BLL.Services.IServices
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
        Product GetProductById(int? id);
        void CreateProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int? id);
    }
}