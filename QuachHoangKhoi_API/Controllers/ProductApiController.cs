using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuachHoangKhoi_API.Models;
using QuachHoangKhoi_API.Repositories;

namespace QuachHoangKhoi_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
        //1. khai báo đối tượng để thao tác đến csdl
        private readonly IProductRepository _productRepository;
        public ProductApiController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        /// <summary>
        /// API lấy toàn bộ danh sách sản phẩm (Không cần ID giống của thầy)
        /// Gọi bằng phương thức HTTP GET tổng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                // Đã đổi sang GetProductsAsync() để khớp chính xác với Repository của bạn
                var products = await _productRepository.GetProductsAsync();
                return Ok(products);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Lấy về thông tin của sản phẩm thông qua id
        /// Gọi bằng phương thức http get
        /// </summary>
        /// <param name="id">mã của sản phẩm</param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetProductById")] // <--- Đảm bảo có Name định tuyến ở đây
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                //Query vào csdl để lấy thông tin
                var product = await _productRepository.GetProductByIdAsync(id);
                //Trường hợp tìm ko thấy thì trả về lỗi NOT FOUND
                if (product == null)
                    return NotFound();
                //Tìm thấy thì trả về thông tin của sản phẩm
                return Ok(product);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Api thực hiện thêm sản phẩm vào
        /// gọi bằng phương thức POST
        /// </summary>
        /// <param name="product">Thông tin của sản phẩm</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            try
            {
                await _productRepository.AddProductAsync(product);
                return CreatedAtAction(nameof(GetProductById), new
                {
                    id = product.Id // <--- ĐÃ SỬA THÀNH p THƯỜNG (product đối tượng cụ thể)
                }, product);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// API dùng để update sản phẩm
        /// Gọi thông qua phương thức PUT
        /// </summary>
        /// <param name="id">id sản phẩm</param>
        /// <param name="product">thông tin sản phẩm</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            try
            {
                //Id khác nhau thì trả về bad request.
                if (id != product.Id)
                    return BadRequest();
                //Tiến hành update
                await _productRepository.UpdateProductAsync(product);
                //Trả về no content
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// API xóa sản phẩm
        /// Gọi qua phương thức DELETE
        /// </summary>
        /// <param name="id">id sản phẩm</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                //Gọi xóa sản phẩm
                await _productRepository.DeleteProductAsync(id);
                //Trả về no content
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}