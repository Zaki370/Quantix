using Api.Common.Responses;

namespace Api.Extensions;

public static class ApiResponseExtensions
{
    public static ApiResponse<T> ToApiResponse<T>(this T data, string? message = null)
    {
        var response = new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Meta = new Meta
            {
                Timestamp = DateTime.UtcNow
            }
        };

        if (data is not null && IsPaginatedResult(data))
        {
            dynamic paged = data;

            response.Data = paged.Items;
            response.Meta.Page = paged.Page;
            response.Meta.PageSize = paged.PageSize;
            response.Meta.TotalCount = paged.TotalItems;
        }

        return response;
    }

    private static bool IsPaginatedResult(object data)
    {
        var type = data.GetType();

        return type.IsGenericType &&
               type.GetGenericTypeDefinition().Name == "PagedResult`1";
    }
}