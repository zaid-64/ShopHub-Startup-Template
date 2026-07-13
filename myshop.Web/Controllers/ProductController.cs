using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using myshop.BLL.Services.IServices;
using myshop.Entities.Models;
using myshop.Entities.ViewModels;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace myshop.Web.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public IActionResult Index()
        {
            var products = _productService.GetAllProducts();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ProductVM productVM = new()
            {
                Product = new Product(),
                CategoryList = _categoryService.GetAllCategories().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                })
            };
            return View(productVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductVM productVM)
        {
            if (ModelState.IsValid)
            {
                _productService.CreateProduct(productVM.Product);
                TempData["success"] = "Product created successfully";
                return RedirectToAction("Index");
            }
            productVM.CategoryList = _categoryService.GetAllCategories().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            return View(productVM);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            ProductVM productVM = new()
            {
                Product = _productService.GetProductById(id),
                CategoryList = _categoryService.GetAllCategories().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                })
            };

            if (productVM.Product == null)
                return NotFound();

            return View(productVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductVM productVM)
        {
            if (ModelState.IsValid)
            {
                _productService.UpdateProduct(productVM.Product);
                TempData["success"] = "Product updated successfully";
                return RedirectToAction("Index");
            }
            productVM.CategoryList = _categoryService.GetAllCategories().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            return View(productVM);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
    
            var product = _productService.GetProductById(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePOST(int? id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
                return NotFound();

            _productService.DeleteProduct(id);
            TempData["success"] = "Product deleted successfully";
            return RedirectToAction("Index");
        }
    }
}