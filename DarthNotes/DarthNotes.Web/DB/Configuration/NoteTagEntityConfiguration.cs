using DarthNotes.DB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DarthNotes.DB.Configuration;

public class NoteTagEntityConfiguration : IEntityTypeConfiguration<NoteTagEntity>
{
    public void Configure(EntityTypeBuilder<NoteTagEntity> builder)
    {
        builder.ToTable("DNT_Note_Tags");

        builder.Ignore(x => x.Id);

        builder.Property(x => x.NoteId).HasColumnName("MNT_NOT_Id");
        builder.Property(x => x.TagId).HasColumnName("MNT_TAG_Id");

        builder.HasKey(x => new { x.NoteId, x.TagId });

        builder.HasOne(x => x.Note)
            .WithMany(x => x.ConnectedTags)
            .HasForeignKey(x => x.NoteId);

        builder.HasOne(x => x.Tag)
            .WithMany(x => x.ConnectedNotes)
            .HasForeignKey(x => x.TagId);
    }
}