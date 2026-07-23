using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.DTOs.Product;
using ProductManagementAPI.Interfaces;

namespace ProductManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Seller")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

      
        // Add Product
       

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] ProductDto dto)
        {
            int sellerId = Convert.ToInt32(User.FindFirst("SellerId")?.Value);

            var result = await _productService.AddProductAsync(dto, sellerId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

       
        // Product Listing
       

        [HttpGet]
        public async Task<IActionResult> GetProducts(
            int pageNumber = 1,
            int pageSize = 10)
        {
            int sellerId = Convert.ToInt32(User.FindFirst("SellerId")?.Value);

            var result = await _productService.GetProductsAsync(
                sellerId,
                pageNumber,
                pageSize);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

      
        // View Product PDF
        

        [HttpGet("pdf/{productId}")]
        public async Task<IActionResult> ViewPdf(int productId)
        {
            int sellerId = Convert.ToInt32(User.FindFirst("SellerId")?.Value);

            var pdf = await _productService.GenerateProductPdfAsync(
                productId,
                sellerId);

            return File(
                pdf,
                "application/pdf",
                $"Product_{productId}.pdf");
        }

       
        // Delete Product
      

        [HttpDelete("{productId}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            int sellerId = Convert.ToInt32(User.FindFirst("SellerId")?.Value);

            var result = await _productService.DeleteProductAsync(
                productId,
                sellerId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("test-exception")]
        [AllowAnonymous]
        public IActionResult TestException()
        {
            throw new Exception("Global Exception Test");
        }
    }
}