namespace CitaFacil.Services;
public class BusinessHoursOptions
{
    public TimeSpan Open { get; set; } = new(9, 0, 0);
    public TimeSpan Close { get; set; } = new(17, 0, 0);
}