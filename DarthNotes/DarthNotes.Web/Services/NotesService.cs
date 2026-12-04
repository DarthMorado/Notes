using DarthNotes.DB;
using DarthNotes.DB.Entities;
using DarthNotes.DB.Repositories;
//using DarthNotes.Web.DTO;
using DarthNotes.Web.Models;
using DarthNotes.Web.Services.Auth;
//using MapsterMapper;

namespace DarthNotes.Web.Services;

public interface INotesService
{
    Task<int?> CreateAsync(NoteEntity note);
    Task<NoteEntity> GetAsync(int id);
    Task UpdateAsync(NoteEntity note);
    Task<bool> DeleteAsync(int id);
    
    Task<List<NoteEntity>> ListAsync(int userId);
    Task<List<TagEntity>> GetALlTags();

}

public class NotesService : INotesService
{
    //private readonly IMapper _mapper;    
    private readonly INotesRepository _noteRepository;
    private readonly IBaseRepository<TagEntity> _tagsRepository;
    private readonly IBaseRepository<NoteTagEntity> _noteTagsRepository;
    private readonly IUserContext _userContext;
    private readonly IUnitOfWork _uow;
    
    public NotesService(
        //IMapper mapper,
        INotesRepository noteRepository,
        IBaseRepository<TagEntity> tagsRepository,
        IBaseRepository<NoteTagEntity> noteTagsRepository,
        IUserContext userContext,
        IUnitOfWork uow)
    {
        _uow = uow;
        //_mapper = mapper;
        _noteRepository = noteRepository;
        _userContext = userContext;
        _tagsRepository = tagsRepository;
        _noteTagsRepository = noteTagsRepository;
    }

    //todo[vg]:check
    public async Task UpdateAsync(NoteEntity note)
    {
        //var entity = _mapper.Map<NoteEntity>(note);
        var entity = note;
        
        using (var scope = _uow.CreateScope())
        {
            // New Tags
            //Todo: New Tags
            
            // Manage tag connections
            // Existing connections
            List<NoteTagEntity> dbNoteTags = await _noteTagsRepository.FindAsync(x => x.NoteId == note.Id);
            // Add New
            foreach (var newConnection in note.ConnectedTags.Where(x =>
                         !dbNoteTags.Any(c => c.NoteId == x.NoteId && c.TagId == x.TagId)))
            {
                newConnection.Tag = null;
                await _noteTagsRepository.AddAsync(newConnection);
            }
            //Todo:Delete removed
            foreach (var removedConnection in dbNoteTags.Where(x => !note.ConnectedTags.Any(a => a.TagId == x.TagId)))
            {
                await _noteTagsRepository.RemoveAsync(removedConnection);

            }
            //dbNoteTags.RemoveAll(x => !note.ConnectedTags.Any(a => a.Id == x.Id));
            
            //todo:update tags
            //var existingTags = _
            // var existingTags = entity.Tags;
            // entity.Tags.RemoveAll(x => true);
            // foreach (var tagName in ParseTagNames(entity.Name))
            // {
            //     var tag = await GetTagEntityAsync(tagName);
            //     entity.Tags.Add(tag);
            // }
            
            //await _noteRepository.UpdateAsync(entity);
            await scope.Complete();
        }
        //await _uow.SaveChangesAsync();
    }

    public async Task<List<TagEntity>> GetALlTags()
    {
        return await _tagsRepository.FindAsync(x => true, false);
    }
    
    //todo[vg]:check
    private async Task<TagEntity> GetTagEntityAsync(string tagName)
    {
        var existingTags = await _tagsRepository.FindAsync(x => x.Name == tagName);
        if (existingTags != null && existingTags.Any())
        {
            return existingTags.First();
        }

        var newTag = new TagEntity()
        {
            Name = tagName
        };
        await _tagsRepository.AddAsync(newTag);
        await _tagsRepository.SaveChangesAsync();

        return newTag;
    }
    
    //todo[vg]:check
    public async Task<int?> CreateAsync(NoteEntity note)
    {
        //await PrepareAsync(note); //Populates Tags parameter
        //var entity = _mapper.Map<NoteEntity>(note);
        var entity = note;
        
        //Check user
        if (entity.UserId != _userContext.GetUserId())
        {
            return null;
        }

        using (var scope = _uow.CreateScope())
        {
            // entity.Tags = new();
            // foreach (var tagName in ParseTagNames(entity.Name))
            // {
            //     var tag = await GetTagEntityAsync(tagName);
            //     entity.Tags.Add(tag);
            // }
            
            await _noteRepository.AddAsync(entity);
            await scope.Complete();
        }

        return entity.Id;
    }

    public async Task<List<NoteEntity>> ListAsync(int userId)
    {
        var entities = await _noteRepository
            .FindAsync(x => x.UserId == userId);
        return entities;
    }

    //todo[vg]:check
    public async Task<NoteEntity> GetAsync(int id)
    {
        var note = await _noteRepository.GetByIdAsync(id);
        //var noteDto = _mapper.Map<NoteDto>(note);
        return note;
    }

    //todo[vg]:check
    public async Task<bool> DeleteAsync(int id)
    {
        var note = await _noteRepository.GetByIdAsync(id);
        if (note.UserId == _userContext.GetUserId())
        {
            await _noteRepository.RemoveAsync(note);
            await _noteRepository.SaveChangesAsync();
            return true;
        }

        return false;
    }

    //todo[vg]:check
    private List<string> ParseTagNames(string input)
    {
        return input.Split(' ', '\r', '\n')
            .Where(x => !String.IsNullOrWhiteSpace(x)).ToList()
            .Where(x => x.StartsWith("#"))
            .ToList();
    }
    
    // private async Task PrepareAsync(NoteDto note)
    // {
    //     note.Tags = note.Name.Split(' ', '\r', '\n')
    //         .Where(x => !String.IsNullOrWhiteSpace(x)).ToList()
    //         .Where(x => x.StartsWith("#"))
    //         //.ToList();
    //         .Select(x => new TagDto() { Name = x })
    //         .ToList();
    //
    //     foreach (var tag in note.Tags)
    //     {
    //             var existingTags = await _tagsRepository.FindAsync(x => x.Name == tag.Name, noTracking: true);
    //             if (existingTags.Any())
    //             {
    //                 var existingTag = existingTags.First();
    //                 tag.Id = existingTag.Id;
    //             }
    //     }
    //
    // }
}