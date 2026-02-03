using Ecommerce.Dto.Request;
using Ecommerce.Service;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(List<ProductRequest> pr)
        {
            var result = await _service.AddProduct(pr);
            return Ok(new
            {
                inserted = result,
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var data=await _service.GetProduct(id);
            if (data == null)
                return NotFound();
            return Ok(data);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _service.DeleteProduct(id);
            if(!deleted) return NotFound();
            return NoContent();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateProduct(int id,ProductRequest pr)
        {
            var updatedData = await _service.UpdateProduct(id,pr);
            if (updatedData==null) return NotFound();
            return Ok(updatedData);
        }
    }
}

