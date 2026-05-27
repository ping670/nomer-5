using nomer_5.Models;

namespace nomer_5.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Users.Any()) return;

        context.Users.AddRange(
            new User { Username = "admin", Role = "Admin" },
            new User { Username = "reception", Role = "Receptionist" });

        context.Specialties.AddRange(
            new Specialty { Name = "Cardiology" },
            new Specialty { Name = "Neurology" });

        context.Patients.AddRange(
            new Patient { FirstName = "Ivan", LastName = "Petrov", DateOfBirth = new DateOnly(1990, 1, 1) },
            new Patient { FirstName = "Maria", LastName = "Ivanova", DateOfBirth = new DateOnly(1988, 2, 2) });

        context.Doctors.AddRange(
            new Doctor { FirstName = "Georgi", LastName = "Dimitrov" },
            new Doctor { FirstName = "Elena", LastName = "Koleva" });

        context.Rooms.AddRange(
            new Room { Name = "101", Floor = 1 },
            new Room { Name = "202", Floor = 2 });

        context.MedicalServices.AddRange(
            new MedicalService { Name = "General Consultation", DurationMinutes = 30, Price = 60 },
            new MedicalService { Name = "ECG", DurationMinutes = 20, Price = 40 });

        context.SaveChanges();
    }
}
