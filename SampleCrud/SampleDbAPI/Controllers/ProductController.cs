using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using SampleCrud;
using System.Net.Http.Headers;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SampleDbAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductRepo _productsRepo;
        public ProductController(ProductRepo productsRepo)
        {
            _productsRepo = productsRepo;
        }

        // GET: api/<ProductController>
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await Task.Run(()=> _productsRepo.GetProducts());

            return Ok(products);
        }

        // GET api/<ProductController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await Task.Run(() => _productsRepo.getProductById(id));
            if(product is null)
            {
                return BadRequest($"product Id: {id} not found");
            }

            return Ok(new { product, message = "Success" });
        }

        // POST api/<ProductController>
        [HttpPost("Save")]
        public async Task<IActionResult> saveProduct([FromBody] Products entity)
        {
            var result = await Task.Run(() => _productsRepo.addProduct(entity));
            if (result == -1)
            {
                return BadRequest("Failed to save the product");
            }

            return Ok(new { result, message = "Success" });
        }

        // PUT api/<ProductController>/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> updateProduct(int id, [FromBody] Products entity)
        {
            var result = await Task.Run(() => _productsRepo.updateProduct(entity));
            if (result == -1)
            {
                return BadRequest("Failed to update the product");
            }

            return Ok(new { result, message = "Success" });
        }

        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await Task.Run(() => _productsRepo.deleteProduct(id));
            if (!result)
            {
                return BadRequest($"Failed to delete the product with Id: {id}");
            }
            return Ok($"product with Id: {id} deleted successfully");
        }
    }
}
