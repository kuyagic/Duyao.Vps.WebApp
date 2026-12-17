using Duyao.VpnList.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Duyao.VpnList.Data;

public class VpnHostnameStarConfig : IEntityTypeConfiguration<VpnHostnameStar>
{
    public void Configure(EntityTypeBuilder<VpnHostnameStar> builder)
    {
        builder.ToTable("vpn_hostname_star");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(v => v.HostName)
            .HasColumnName("host_name")
            .HasMaxLength(256);

        builder.Property(v => v.CreateAt)
            .HasColumnName("create_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(v => v.HostName)
            .IsUnique()
            .HasDatabaseName("ix_vpn_hostname_star_host_name");
    }
}
