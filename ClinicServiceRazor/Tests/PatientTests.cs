using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Patients.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ClinicServiceRazor.Tests;

public class PatientTests
{
    private AppDbContext CreateContext() => new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private Patient Sample(string email = "test@clinic.com") => new()
    {
        Surname = "Іваненко", FirstName = "Іван", Patronymic = "Іванович",
        Email = email, PhoneNumber = "+380991234567",
        BirthDate = new DateOnly(1990, 5, 15), Gender = Gender.Male,
        InsuranceNumber = "UA123456", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public void Create_Patient_ShouldAddToDatabase()
    {
        using var ctx = CreateContext();
        ctx.Patients.Add(Sample()); ctx.SaveChanges();
        Assert.Equal(1, ctx.Patients.Count());
    }

    [Fact]
    public void Read_Patient_ShouldReturnCorrectData()
    {
        using var ctx = CreateContext();
        ctx.Patients.Add(Sample("read@clinic.com")); ctx.SaveChanges();
        var p = ctx.Patients.FirstOrDefault(x => x.Email == "read@clinic.com");
        Assert.NotNull(p);
        Assert.Equal("Іваненко", p.Surname);
    }

    [Fact]
    public void Read_AllPatients_ShouldReturnAll()
    {
        using var ctx = CreateContext();
        ctx.Patients.Add(Sample("p1@clinic.com"));
        ctx.Patients.Add(Sample("p2@clinic.com"));
        ctx.Patients.Add(Sample("p3@clinic.com"));
        ctx.SaveChanges();
        Assert.Equal(3, ctx.Patients.Count());
    }

    [Fact]
    public void Update_Patient_ShouldChangeData()
    {
        using var ctx = CreateContext();
        var p = Sample("upd@clinic.com"); ctx.Patients.Add(p); ctx.SaveChanges();
        p.Surname = "Петренко"; p.UpdatedAt = DateTime.UtcNow; ctx.SaveChanges();
        Assert.Equal("Петренко", ctx.Patients.First().Surname);
    }

    [Fact]
    public void Delete_Patient_ShouldRemoveFromDatabase()
    {
        using var ctx = CreateContext();
        var p = Sample("del@clinic.com"); ctx.Patients.Add(p); ctx.SaveChanges();
        ctx.Patients.Remove(p); ctx.SaveChanges();
        Assert.Equal(0, ctx.Patients.Count());
    }

    [Fact]
    public void Patient_ToString_ShouldContainSurname()
    {
        var p = Sample(); p.Id = 1;
        Assert.Contains("Іваненко", p.ToString());
    }
}