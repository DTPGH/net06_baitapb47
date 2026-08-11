


public class HTTPResponseData<T>
{
    public T DataResponse { get; set; }
    public string Message { get; set; }
    public int statusCode { get; set; }
    public DateTime Timestamp { get; set; }
}


public static class UserResponseMessageDTO
{
    public const string SuccessRegister = "User registered successfully.";
    public const string FailedRegister = "User registration failed.";
    public const string EmailUsernameOrPhoneExists = "Email, username, or phone already exists.";
    public const string SuccessLogin = "User logged in successfully.";
    public const string InvalidLogin = "Invalid email, username, phone, or password.";
    public const string UserNotFound = "Username/Phone/Email or password is incorrect.";
}

public static class CategoryResponseMessageDTO
{
    public const string SuccessCreate = "Category created successfully.";
    public const string FailedCreate = "Category creation failed.";
    public const string NameAlreadyExists = "Category name already exists in this shop.";
    public const string SuccessUpdate = "Category updated successfully.";
    public const string FailedUpdate = "Category update failed.";
    public const string SuccessDelete = "Category deleted successfully.";
    public const string FailedDelete = "Category deletion failed.";
    public const string CategoryNotFound = "Category not found.";
}