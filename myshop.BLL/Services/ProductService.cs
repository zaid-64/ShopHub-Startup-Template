using myshop.BLL.Services.IServices;
using myshop.DataAccess.Repositories.IRepositories;
using myshop.Entities.Models;
using System.Collections.Generic;

namespace myshop.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _unitOfWork.Product.GetAll();
        }

        public Product GetProductById(int? id)
        {
            return _unitOfWork.Product.GetFirstOrDefault(p => p.Id == id);
        }

        public void CreateProduct(Product product)
        {
            _unitOfWork.Product.Add(product);
            _unitOfWork.Save();
        }

        public void UpdateProduct(Product product)
        {
            _unitOfWork.Product.Update(product);
            _unitOfWork.Save();
        }

        public void DeleteProduct(int? id)
        {
            var product = _unitOfWork.Product.GetFirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _unitOfWork.Product.Remove(product);
                _unitOfWork.Save();
            }
        }
    }
}