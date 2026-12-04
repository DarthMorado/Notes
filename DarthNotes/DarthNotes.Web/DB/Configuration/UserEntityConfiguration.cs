using DarthNotes.DB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DarthNotes.DB.Configuration;

public class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("SYS_Users");

        builder.Property(x => x.Id).HasColumnName("USR_Id");
        builder.Property(x => x.Token).HasColumnName("USR_Token");
        builder.Property(x => x.TokenDate).HasColumnName("USR_TokenDate");
        builder.Property(x => x.Username).HasColumnName("USR_Username");

        builder.HasKey(x => x.Id);
    }
}