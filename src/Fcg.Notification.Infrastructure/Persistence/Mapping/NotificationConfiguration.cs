using Fcg.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fcg.Notification.Infrastructure.Persistence.Mapping
{
    internal class NotificationConfiguration : IEntityTypeConfiguration<NotificationMessage>
    {
        public void Configure(EntityTypeBuilder<NotificationMessage> builder)
        {
            builder.ToTable("Notifications");

            builder.HasKey(n=>n.Id);

            builder.OwnsOne(n => n.Recipient, nv =>
            {
                nv.Property(n => n.Address)
                .HasMaxLength(150)
                .IsRequired();
            });

            builder.Property(n => n.Type)
                .HasConversion<int>()
                .IsRequired();
        }
    }
}
