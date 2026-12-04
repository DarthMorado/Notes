namespace DarthNotes.DB.Entities;

public class TagEntity : BaseEntity
{
    public string Name { get; set; }
    public List<NoteTagEntity> ConnectedNotes { get; set; }
}