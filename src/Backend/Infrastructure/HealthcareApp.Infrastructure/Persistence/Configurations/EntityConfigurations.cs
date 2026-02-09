using HealthcareApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthcareApp.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.HasIndex(u => u.Email).IsUnique();
        
        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(20);
            
        builder.Property(u => u.PasswordHash)
            .IsRequired();
            
        builder.Property(u => u.Role)
            .HasConversion<string>();
            
        builder.HasOne(u => u.Doctor)
            .WithOne(d => d.User)
            .HasForeignKey<Doctor>(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(u => u.Patient)
            .WithOne(p => p.User)
            .HasForeignKey<Patient>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(u => u.RefreshTokens)
            .WithOne(rt => rt.User)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasQueryFilter(u => !u.IsDeleted);
    }
}

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasKey(d => d.Id);
        
        builder.Property(d => d.Specialization)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(d => d.LicenseNumber)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.HasIndex(d => d.LicenseNumber).IsUnique();
        
        builder.Property(d => d.Status)
            .HasConversion<string>();
            
        builder.HasMany(d => d.Appointments)
            .WithOne(a => a.Doctor)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(d => d.AvailabilitySlots)
            .WithOne(s => s.Doctor)
            .HasForeignKey(s => s.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(d => d.VisitReports)
            .WithOne(v => v.Doctor)
            .HasForeignKey(v => v.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.BloodType)
            .IsRequired()
            .HasMaxLength(10);
            
        builder.HasMany(p => p.Appointments)
            .WithOne(a => a.Patient)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(p => p.MedicalRecords)
            .WithOne(mr => mr.Patient)
            .HasForeignKey(mr => mr.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(p => p.Prescriptions)
            .WithOne(pr => pr.Patient)
            .HasForeignKey(pr => pr.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.Status)
            .HasConversion<string>();
            
        builder.HasIndex(a => new { a.DoctorId, a.AppointmentDateTime });
        
        builder.HasOne(a => a.VisitReport)
            .WithOne(v => v.Appointment)
            .HasForeignKey<VisitReport>(v => v.AppointmentId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasQueryFilter(a => !a.IsDeleted);
    }
}

public class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.HasKey(s => s.Id);
        
        builder.HasIndex(s => new { s.DoctorId, s.StartTime });
        
        builder.HasQueryFilter(s => !s.IsDeleted);
    }
}

public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.HasKey(mr => mr.Id);
        
        builder.Property(mr => mr.Diagnosis)
            .IsRequired();
            
        builder.Property(mr => mr.Treatment)
            .IsRequired();
            
        builder.HasMany(mr => mr.Attachments)
            .WithOne(a => a.MedicalRecord)
            .HasForeignKey(a => a.MedicalRecordId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasQueryFilter(mr => !mr.IsDeleted);
    }
}

public class VisitReportConfiguration : IEntityTypeConfiguration<VisitReport>
{
    public void Configure(EntityTypeBuilder<VisitReport> builder)
    {
        builder.HasKey(v => v.Id);
        
        builder.Property(v => v.Diagnosis)
            .IsRequired();
            
        builder.Property(v => v.TreatmentPlan)
            .IsRequired();
            
        builder.HasMany(v => v.Prescriptions)
            .WithOne(p => p.VisitReport)
            .HasForeignKey(p => p.VisitReportId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasMany(v => v.Attachments)
            .WithOne(a => a.VisitReport)
            .HasForeignKey(a => a.VisitReportId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasQueryFilter(v => !v.IsDeleted);
    }
}

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.MedicationName)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(p => p.Dosage)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(p => p.Frequency)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(p => p.Status)
            .HasConversion<string>();
            
        builder.HasIndex(p => new { p.PatientId, p.StartDate });
        
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.FileName)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(a => a.ContentType)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(a => a.Type)
            .HasConversion<string>();
            
        builder.HasQueryFilter(a => !a.IsDeleted);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(rt => rt.Id);
        
        builder.Property(rt => rt.Token)
            .IsRequired();
            
        builder.HasIndex(rt => rt.Token).IsUnique();
    }
}

