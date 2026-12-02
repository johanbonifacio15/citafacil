using CitaFacil.Data;
using CitaFacil.Models;
using CitaFacil.Services;
using Microsoft.EntityFrameworkCore;

namespace CitaFacil.Tests;

public class AppointmentServiceTests
{
    
    private static (AppointmentService Sut, AppDbContext Context) CreateSut()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        context.Customers.Add(new Customer { Id = 1, FullName = "Cliente Prueba", Phone = "8090000000" });
        context.Services.Add(new Service { Id = 1, Name = "Corte", DurationMinutes = 30, Price = 500 });
        context.Services.Add(new Service { Id = 2, Name = "Inactivo", DurationMinutes = 30, IsActive = false });
        context.SaveChanges();

        var sut = new AppointmentService(context, new BusinessSettingsService(context));
        return (sut, context);
    }

    private static DateTime Tomorrow(int hour, int minute = 0) =>
        DateTime.Today.AddDays(1).AddHours(hour).AddMinutes(minute);

    private static async Task AddAppointmentAsync(
        AppDbContext context, DateTime start,
        AppointmentStatus status = AppointmentStatus.Pending)
    {
        context.Appointments.Add(new Appointment
        {
            CustomerId = 1,
            ServiceId = 1,
            StartTime = start,
            EndTime = start.AddMinutes(30),
            Status = status
        });
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task Crear_cita_valida_calcula_la_hora_de_fin()
    {
        var (sut, context) = CreateSut();

        var result = await sut.CreateAsync(1, 1, Tomorrow(10), null);

        Assert.True(result.Succeeded);
        var saved = await context.Appointments.SingleAsync();
        Assert.Equal(Tomorrow(10, 30), saved.EndTime);
    }

    [Theory]
    [InlineData(10, 0)]   // mismo horario
    [InlineData(10, 15)]  // empieza dentro de la cita existente
    [InlineData(9, 45)]   // termina dentro de la cita existente
    public async Task Rechaza_citas_que_se_cruzan(int hour, int minute)
    {
        var (sut, context) = CreateSut();
        await AddAppointmentAsync(context, Tomorrow(10)); 

        var result = await sut.CreateAsync(1, 1, Tomorrow(hour, minute), null);

        Assert.False(result.Succeeded);
        Assert.Contains("se cruza", result.Error);
    }

    [Theory]
    [InlineData(10, 30)]  // empieza justo cuando termina la existente
    [InlineData(9, 30)]   // termina justo cuando empieza la existente
    public async Task Permite_citas_pegadas_sin_cruzarse(int hour, int minute)
    {
        var (sut, context) = CreateSut();
        await AddAppointmentAsync(context, Tomorrow(10)); 

        var result = await sut.CreateAsync(1, 1, Tomorrow(hour, minute), null);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Una_cita_cancelada_no_ocupa_horario()
    {
        var (sut, context) = CreateSut();
        await AddAppointmentAsync(context, Tomorrow(10), AppointmentStatus.Cancelled);

        var result = await sut.CreateAsync(1, 1, Tomorrow(10), null);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Rechaza_citas_en_el_pasado()
    {
        var (sut, _) = CreateSut();

        var result = await sut.CreateAsync(1, 1, DateTime.Now.AddHours(-2), null);

        Assert.False(result.Succeeded);
        Assert.Contains("pasado", result.Error);
    }

    [Theory]
    [InlineData(8, 0)]    // antes de abrir
    [InlineData(16, 45)]  // empieza dentro del horario pero termina después de cerrar
    [InlineData(17, 0)]   // empieza a la hora de cierre
    public async Task Rechaza_citas_fuera_del_horario_de_atencion(int hour, int minute)
    {
        var (sut, _) = CreateSut();

        var result = await sut.CreateAsync(1, 1, Tomorrow(hour, minute), null);

        Assert.False(result.Succeeded);
        Assert.Contains("horario de atención", result.Error);
    }

    [Theory]
    [InlineData(9, 0)]    // justo a la apertura
    [InlineData(16, 30)]  // termina justo al cierre
    public async Task Permite_citas_en_los_limites_del_horario(int hour, int minute)
    {
        var (sut, _) = CreateSut();

        var result = await sut.CreateAsync(1, 1, Tomorrow(hour, minute), null);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Rechaza_servicios_desactivados()
    {
        var (sut, _) = CreateSut();

        var result = await sut.CreateAsync(1, 2, Tomorrow(10), null);

        Assert.False(result.Succeeded);
        Assert.Contains("no está disponible", result.Error);
    }

    [Fact]
    public async Task Editar_una_cita_no_choca_consigo_misma()
    {
        var (sut, context) = CreateSut();
        await sut.CreateAsync(1, 1, Tomorrow(10), null);
        var id = (await context.Appointments.SingleAsync()).Id;

        var result = await sut.UpdateAsync(id, 1, 1, Tomorrow(10, 15), null);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task No_permite_editar_citas_completadas()
    {
        var (sut, context) = CreateSut();
        await AddAppointmentAsync(context, Tomorrow(10), AppointmentStatus.Completed);
        var id = (await context.Appointments.SingleAsync()).Id;

        var result = await sut.UpdateAsync(id, 1, 1, Tomorrow(11), null);

        Assert.False(result.Succeeded);
        Assert.Contains("Solo se pueden editar", result.Error);
    }

    [Fact]
    public async Task No_permite_reactivar_una_cita_cancelada()
    {
        var (sut, context) = CreateSut();
        await AddAppointmentAsync(context, Tomorrow(10), AppointmentStatus.Cancelled);
        var id = (await context.Appointments.SingleAsync()).Id;

        var result = await sut.ChangeStatusAsync(id, AppointmentStatus.Pending);

        Assert.False(result.Succeeded);
        Assert.Contains("no se puede reactivar", result.Error);
    }
}