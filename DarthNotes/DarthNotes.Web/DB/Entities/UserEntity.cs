
namespace DarthNotes.DB.Entities;

public class UserEntity : BaseEntity
{
    public string Username { get; set; }
    public string? Token { get; set; }
    public DateTime? TokenDate { get; set; }
    
    public List<NoteEntity> Notes { get; set; }
    
}