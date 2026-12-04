namespace DarthNotes.Web.Models;

public class NoteModel : BaseNoteModel
{
    public ModelMode Mode { get; set; }
    public string Name { get; set; }
    public List<TagModel> Tags { get; set; }    
}