using backend_netcore_dotnet06.Helper;

public interface ICategoryService
{
    Task<HTTPResponseData<List<CategoryDTO>>> GetAllCategoriesAsync(string keyword = "", int pageIndex = 1, int pageSize = 10);
}
public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<HTTPResponseData<List<CategoryDTO>>> GetAllCategoriesAsync(string keyword = "", int pageIndex = 1, int pageSize = 10)
    {

        var categories = await _unitOfWork.CategoryRepository.GetAllAsync();
        keyword = HelperFunction.StringToSlug(keyword);
        categories = categories.Where(c=>c.Deleted == false && c.Alias.Contains(keyword));
        if (categories == null || categories.Count() == 0)
        {
            return new HTTPResponseData<List<CategoryDTO>>
            {
                DataResponse = new List<CategoryDTO>(),
                Message = "Không có danh mục nào",
                statusCode = 200
            };
        }
        var categoryDTOs = categories.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(c => new CategoryDTO
        {
            Id = c.Id,
            Name = c.Name,
            Alias = c.Alias
        }).ToList();

        return new HTTPResponseData<List<CategoryDTO>>
        {
            statusCode = 200,
            Message = "Categories retrieved successfully.",
            DataResponse = categoryDTOs
        };
    }
}