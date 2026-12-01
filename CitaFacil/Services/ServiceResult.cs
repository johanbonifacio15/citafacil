namespace CitaFacil.Services;

public class ServiceResult
{
    public bool Succeeded { get; private set; }
    public string? Error { get; private set; }

    public static ServiceResult Ok() => new() { Succeeded = true };

    public static ServiceResult Fail(string error) => new() { Error = error };
}