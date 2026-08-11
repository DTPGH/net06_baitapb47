using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CybersoftMarketPlace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Lấy danh sách danh mục  
    /// </summary>
    /// <param name="keyword"></param>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns> Trả về danh sách danh mục </returns>
    // [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAllCategories([FromQuery] string keyword = "", [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
    {
        var response = await _categoryService.GetAllCategoriesAsync(keyword, pageIndex, pageSize);
        return Ok(response);
    }

    /// <summary>
    /// Tạo danh mục mới
    /// </summary>
    /// <param name="categoryCreateDTO"></param>
    /// <returns> Trả về thông báo thành công hoặc thất bại </returns>
    
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(HTTPResponseData<string>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(HTTPResponseData<string>))]
    // [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDTO categoryCreateDTO)
    {
        var response = await _categoryService.CreateCategoryAsync(categoryCreateDTO);
        return StatusCode(response.statusCode, response);
    }
}