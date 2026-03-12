using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductManagmentWithDto.Model;
using ProductManagmentWithDto.Service.IService;

namespace ProductManagmentWithDto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var products = _productService.GetAll();
            return Ok(products);
        }
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetById(id);
            return Ok(product);
        }
        [HttpPost("Add")]
        public IActionResult Add(Product product)
        {
            _productService.Add(product);
            return Ok(product);
        }
        [HttpPut("Update")]
        public IActionResult Update(Product product)
        {
            _productService.Update(product);
            return Ok(product);
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            _productService.Delete(id);
            return Ok("product deleted");
        }

    }
}
