namespace MiniCrm.Api.Dtos;

internal static class DataUtc
{
    public static DateTime Marcar(DateTime data) => DateTime.SpecifyKind(data, DateTimeKind.Utc);

    public static DateTime? Marcar(DateTime? data) => data.HasValue ? Marcar(data.Value) : null;
}
