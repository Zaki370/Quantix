namespace Application.Common.Responses;

public class AppResponse<T>
{
    public bool Status { get; set; } = true;
    public bool IsAdminSetupRequired { get; set; }
    public bool IsLicenseValid { get; set; }
    public string? Message { get; set; }
    public T? Result { get; set; }
}
