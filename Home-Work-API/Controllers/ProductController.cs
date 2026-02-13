using Microsoft.AspNetCore.Mvc;
using WepApiFirstProject.Context;
using WepApiFirstProject.DTOs;
using WepApiFirstProject.Entities;
namespace WepApiFirstProject.Properties.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProdcutController : ControllerBase
    {
        private readonly YeniMarketDbContext _context;
        public ProdcutController(YeniMarketDbContext yeniMarketDbContext)
        {
            _context = yeniMarketDbContext;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var Products = _context.Products.ToList();
            return Ok(Products);
        }

        [HttpPost]
        public IActionResult Create(CreateProduct createProduct)
        {
            var checkCategory = _context.Categories.FirstOrDefault(c => c.Id == createProduct.CategoryId);

            if (checkCategory == null)
            {
                return NotFound("Category not found");
            }

            var checkProduct = _context.Products.FirstOrDefault(p => p.Name == createProduct.Product);
            
            if (checkProduct == null)
            {
                Product newProduct = new Product
                {
                    Name = createProduct.Product,
                    Price = createProduct.Price,
                    Stock = createProduct.Stock,
                    CategoryId = createProduct.CategoryId,
                };
                _context.Products.Add(newProduct);
                _context.SaveChanges();
            }
                return Ok("Product created successfully");
        }

            [HttpPut]
        public IActionResult Update(UpdateProduct updateProduct)
        {
            var Product = _context.Products.FirstOrDefault(p => p.Id == updateProduct.OldId);

            if (Product == null)
            {
                return NotFound("Product not found");
            }

            var UpdateProduct = new Product
            {
                Name = updateProduct.Product,
                Price = updateProduct.Price,
                Stock = updateProduct.Stock,
                CategoryId = updateProduct.CategoryId,
            };

            _context.Products.Update(UpdateProduct);
            _context.SaveChanges();
            return Ok("Product updated successfully");
        }

        [HttpDelete]
        public IActionResult Delete(int Id)
        {
            var existingProduct = _context.Products.FirstOrDefault(p => p.Id == Id);

            if (existingProduct == null)
            {
                return NotFound("Product not found");
            }

            _context.Products.Remove(existingProduct);
            _context.SaveChanges();
            return Ok("Product deleted successfully");
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult ById(int id)
        {
            var Product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (Product == null)
            {
                return NotFound("Product not found");
            }
            return Ok(Product);
        }
    }
}
