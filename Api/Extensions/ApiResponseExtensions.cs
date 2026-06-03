using Api.Common.Responses;

namespace Api.Extensions;

public static class ApiResponseExtensions
{
    public static ApiResponse<object> ToApiResponse<T>(this T data, string? message = null)
    {
        return BuildResponse(data, message);
    }

    private static ApiResponse<object> BuildResponse<T>(T data, string? message)
    {
        var response = new ApiResponse<object>
        {
            Success = true,
            Message = message,
            Meta = new Meta
            {
                Timestamp = DateTime.UtcNow
            }
        };

        // Pagination erkennen
        if (data is not null && IsPaginatedResult(data))
        {
            dynamic paged = data;

            response.Data = paged.Items;
            response.Meta.Page = paged.Page;
            response.Meta.PageSize = paged.PageSize;
            response.Meta.TotalCount = paged.TotalItems;

            return response;
        }

        response.Data = data;
        return response;
    }

    private static bool IsPaginatedResult(object data)
    {
        var type = data.GetType();

        if (!type.IsGenericType)
            return false;

        return type.GetGenericTypeDefinition().Name == "PagedResult`1";
    }
}