using Data.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Data.Filters;
using Data.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InteraxisCrudPrueba.Controllers
{
    [Route("api/[controller]")]
    [ServiceFilter<ExceptionFilter>]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService) => _productService = productService;
        // GET: api/<ProductController>
        [HttpGet]
        public async Task<IActionResult> FindAll()
        {
            var result = await _productService.FindAll();
            return Ok(result);
        }

        // GET api/<ProductController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> FindOneById(int id)
        {
            FindProductByIdDTO dto = new FindProductByIdDTO
            {
                Id = id,
            };

            var response = await _productService.FindOneById(dto);
            return Ok(response);
        }

        // POST api/<ProductController>
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDTO dto)
        {
            var response = await _productService.CreateProduct(dto);
            return Ok(response);
        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDTO dto)
        {
            var result = await _productService.UpdateProduct(id, dto);
            return Ok(result);
        }

        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            DropProductDTO dto = new DropProductDTO { Id = id };

            var result = await _productService.DeleteProduct(dto);
            return Ok(result);
        }
    }
}
