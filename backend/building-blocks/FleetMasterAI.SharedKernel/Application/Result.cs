namespace FleetMasterAI.SharedKernel.Application;

public sealed record Result<T>(bool Success, T? Value, IReadOnlyCollection<string> Errors)
{
    public static Result<T> Ok(T value) => new(true, value, []);
    public static Result<T> Fail(params string[] errors) => new(false, default, errors);
}
