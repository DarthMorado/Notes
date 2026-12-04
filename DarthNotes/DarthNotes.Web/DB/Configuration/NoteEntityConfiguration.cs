using DarthNotes.DB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DarthNotes.DB.Configuration;

public class NoteEntityConfiguration : IEntityTypeConfiguration<NoteEntity>
{
    public void Configure(EntityTypeBuilder<NoteEntity> builder)
    {
        builder.ToTable("DNT_Notes");

        builder.Property(x => x.Id).HasColumnName("NOT_Id");
        builder.Property(x => x.Name).HasColumnName("NOT_Name");
        builder.Property(x => x.Content).HasColumnName("NOT_Content");
        builder.Property(x => x.UserId).HasColumnName("NOT_USR_Id");

        builder.HasKey(x => x.Id);

        //DB:FK Note -> User
        builder.HasOne(x => x.User)
            .WithMany(y => y.Notes)
            .HasForeignKey(x => x.UserId);
    }
}