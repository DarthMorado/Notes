using DarthNotes.DB.Entities;
using DarthNotes.Web.Models;
using Riok.Mapperly.Abstractions;

namespace DarthNotes.Web.Mapping;

[Mapper]
public partial class Mapper
{
    [MapProperty("Tag.Id", nameof(TagModel.Id))]
    [MapProperty("Tag.Name", nameof(TagModel.Name))]
    private partial TagModel ToTagModel(NoteTagEntity entity);
    
    [MapProperty(nameof(NoteEntity.ConnectedTags), nameof(NoteModel.Tags))]
    public partial NoteModel ToNoteModel(NoteEntity entity);

    public partial TagEntity ToTagEntity(TagModel model);
    
    [MapProperty(
        nameof(NoteModel),
        nameof(NoteEntity.ConnectedTags),
        Use = nameof(ToNoteTagEntities))]
    public partial NoteEntity ToNoteEntity(NoteModel model);

    //private static List<NoteTagEntity> ToNoteTagEntities(List<TagModel> tags)
    private static List<NoteTagEntity> ToNoteTagEntities(NoteModel note)
    {
        var tags = note.Tags;
        var noteId = note.Id;
        List<NoteTagEntity> results = new();
        foreach (var tag in tags)
        {
            var result = new NoteTagEntity()
            {
                TagId = tag.Id,
                Tag = new()
                {
                    Id = tag.Id,
                    Name = tag.Name
                },
                NoteId = noteId.Value
            };
            results.Add(result);
        }

        return results;
    }

    public partial NotesListModel ToNotesListModel(List<NoteEntity> listOfEntities);

    
    

}