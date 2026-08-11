using backend_netcore_dotnet06.Helper;
using Infrastructure.Models;

public interface ICategoryService
{
    Task<HTTPResponseData<List<CategoryDTO>>> GetAllCategoriesAsync(string keyword = "", int pageIndex = 1, int pageSize = 10);

    Task<HTTPResponseData<string>> CreateCategoryAsync(CategoryCreateDTO categoryCreateDTO);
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
        categories = categories.Where(c => c.Deleted == false && c.Alias.Contains(keyword));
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

    public async Task<HTTPResponseData<string>> CreateCategoryAsync(CategoryCreateDTO categoryCreateDTO)
    {
        try
        {
            var existingCategory = await _unitOfWork.CategoryRepository.SingleOrDefault(
                c => c.Name == categoryCreateDTO.Name &&
                c.ShopId == categoryCreateDTO.ShopId &&
                c.Deleted == false);
            if (existingCategory != null)
            {
                return new HTTPResponseData<string>
                {
                    statusCode = 400,
                    Message = CategoryResponseMessageDTO.NameAlreadyExists,
                    DataResponse = CategoryResponseMessageDTO.NameAlreadyExists
                };
            }

            // nếu shopid không tồn tại thì trả về lỗi
            // var existingShop = await _unitOfWork.ShopRepository.SingleOrDefault(s => s.Id == categoryCreateDTO.ShopId && s.Deleted == false);
            // if (existingShop == null)
            // {
            //     return new HTTPResponseData<string>
            //     {
            //         statusCode = 400,
            //         Message = CategoryResponseMessageDTO.ShopNotFound,
            //         DataResponse = CategoryResponseMessageDTO.ShopNotFound
            //     };
            // }

            var newCategory = new Category
            {
                Name = categoryCreateDTO.Name,
                Alias = HelperFunction.StringToSlug(categoryCreateDTO.Name),
                ShopId = categoryCreateDTO.ShopId,
                Deleted = false
            };

            await _unitOfWork.CategoryRepository.AddAsync(newCategory);
            await _unitOfWork.SaveChangesAsync();

            // var categoryDTO = new CategoryDTO
            // {
            //     Id = newCategory.Id,
            //     Name = newCategory.Name,
            //     Alias = newCategory.Alias
            // };

            return new HTTPResponseData<string>
            {
                statusCode = 201,
                Message = CategoryResponseMessageDTO.SuccessCreate,
                DataResponse = CategoryResponseMessageDTO.SuccessCreate
            };
        }
        catch (Exception ex)
        {
            {
                await _unitOfWork.RollbackTransactionAsync();
            }
            return new HTTPResponseData<string>
            {
                statusCode = 400,
                Message = CategoryResponseMessageDTO.FailedCreate,
                DataResponse = CategoryResponseMessageDTO.FailedCreate
            };
        }
    }


}