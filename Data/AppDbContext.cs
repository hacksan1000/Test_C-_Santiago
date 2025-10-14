namespace test_C_.Data;
using Microsoft.EntityFrameworkCore;
using test_C_.Models;

//dotnet add package Microsoft.EntityFrameworkCore
//dotnet add package Pomelo.EntityFrameworkCore.Mysql
public class AppDbContext :  DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public  DbSet<Doctor> Doctors { get; set; }
    
    public DbSet<Appointment> Appointments { get; set; }
    
    public DbSet<Patient> Patients { get; set; }
}