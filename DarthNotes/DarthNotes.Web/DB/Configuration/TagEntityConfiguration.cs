using DarthNotes.DB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DarthNotes.DB.Configuration;

public class TagEntityConfiguration : IEntityTypeConfiguration<TagEntity>
{
    public void Configure(EntityTypeBuilder<TagEntity> builder)
    {
        builder.ToTable("DNT_Tags");

        builder.Property(x => x.Id).HasColumnName("TAG_Id");
        builder.Property(x => x.Name).HasColumnName("TAG_Name");

        builder.HasKey(x => x.Id);

        //builder.HasMany(x => x.Notes).WithMany(x => x.Tags);
    }
}