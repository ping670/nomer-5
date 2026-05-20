using Microsoft.EntityFrameworkCore;
using nomer_5.Models;

namespace nomer_5.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<DoctorSpecialty> DoctorSpecialties => Set<DoctorSpecialty>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
    public DbSet<MedicalService> MedicalServices => Set<MedicalService>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<VisitNote> VisitNotes => Set<VisitNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DoctorSpecialty>()
            .HasKey(ds => new { ds.DoctorId, ds.SpecialtyId });

        modelBuilder.Entity<DoctorSpecialty>()
            .HasOne(ds => ds.Doctor)
            .WithMany(d => d.DoctorSpecialties)
            .HasForeignKey(ds => ds.DoctorId);

        modelBuilder.Entity<DoctorSpecialty>()
            .HasOne(ds => ds.Specialty)
            .WithMany(s => s.DoctorSpecialties)
            .HasForeignKey(ds => ds.SpecialtyId);

        modelBuilder.Entity<DoctorSchedule>()
            .HasOne(ds => ds.Doctor)
            .WithMany(d => d.Schedules)
            .HasForeignKey(ds => ds.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Room)
            .WithMany(r => r.Appointments)
            .HasForeignKey(a => a.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.MedicalService)
            .WithMany(ms => ms.Appointments)
            .HasForeignKey(a => a.MedicalServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.CreatedByUser)
            .WithMany(u => u.CreatedAppointments)
            .HasForeignKey(a => a.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.UpdatedByUser)
            .WithMany(u => u.UpdatedAppointments)
            .HasForeignKey(a => a.UpdatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.ConfirmedByUser)
            .WithMany(u => u.ConfirmedAppointments)
            .HasForeignKey(a => a.ConfirmedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.CanceledByUser)
            .WithMany(u => u.CanceledAppointments)
            .HasForeignKey(a => a.CanceledByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<VisitNote>()
            .HasOne(vn => vn.Appointment)
            .WithMany(a => a.VisitNotes)
            .HasForeignKey(vn => vn.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VisitNote>()
            .HasOne(vn => vn.CreatedByUser)
            .WithMany(u => u.VisitNotes)
            .HasForeignKey(vn => vn.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
