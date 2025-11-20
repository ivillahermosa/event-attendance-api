using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Data.Mappings;

public class AttendanceConfiguration : IEntityTypeConfiguration<Domain.Entities.Attendance.Attendance>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Attendance.Attendance> builder)
    {
        builder
            .Property(attendance => attendance.Id)
            .IsRequired();

        builder
            .Property(attendance => attendance.ClientId)
            .IsRequired();

        builder
            .Property(attendance => attendance.EventId)
            .IsRequired();

        builder
            .Property(attendance => attendance.AttendedAt)
            .IsRequired();

        builder
            .Property(attendance => attendance.CreatedBy)
            .IsRequired();
    }
}
