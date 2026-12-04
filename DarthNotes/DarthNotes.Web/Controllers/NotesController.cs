//using DarthNotes.Web.DTO;

using DarthNotes.Web.Mapping;
using DarthNotes.Web.Models;
using DarthNotes.Web.Services;
using DarthNotes.Web.Services.Auth;
//using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarthNotes.Web.Controllers;

public class NotesController : Controller
{
    private readonly Mapper _mapper;
    private readonly INotesService _notesService;
    private readonly IUserContext _userContext;
    
    public NotesController(
        Mapper mapper,
        INotesService notesService,
        IUserContext userContext)
    {
        _userContext = userContext;
        _mapper = mapper;
        _notesService = notesService;
    }

    //todo[vg]:check
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> ListAsync()
    {
        var userId = _userContext.GetUserId().Value;
        var notes = await _notesService.ListAsync(userId);
        
        var model = _mapper.ToNotesListModel(notes);

        return View(model);
    }
    
    //todo[vg]:check
    [HttpPost]
    public async Task<IActionResult> SaveAsync(NoteModel model)
    {
        // var tags = new List<string>();
        // SeparateTagsFromName(model.Name, out tags);
        //
        var entity = _mapper.ToNoteEntity(model);
        // if (tags.Any())
        // {
        //     dto.Tags = tags.Select(x => new TagDto()
        //     {
        //         Name = x
        //     }).ToList();
        // }
        
        var userId = User.FindFirst("Id")?.Value;
        if (int.TryParse(userId, out var userIdValue))
        {
            entity.UserId = userIdValue;
        }

        if (entity.Id == default(int))
        {
            model.Id = await _notesService.CreateAsync(entity);
        }
        else
        {
            await _notesService.UpdateAsync(entity);
        }

        model.Mode = ModelMode.View;
        return View("Note", model);
    }

    [HttpGet]
    public async Task<IActionResult> ListTags()
    {
        var tags = await _notesService.GetALlTags();
        return Json(tags);
        // return Json(_service.GetAvailableValues(id)
        //     .Select(x => new { value = x.Id, text = x.Name }));
    }
    
    //todo[vg]:check
    [HttpGet]
    public async Task<IActionResult> UpdateAsync(int? id)
    {
        NoteModel model;
        if (id.HasValue)
        {
            var note = await _notesService.GetAsync(id.Value);
            model = _mapper.ToNoteModel(note);
            model.Mode = ModelMode.Update;
        }
        else
        {
            model = new();
            model.Mode = ModelMode.Create;
        }
        
        return View("Note", model);
    }
    
    //todo[vg]:check
    [HttpGet]
    public async Task<IActionResult> ViewAsync(int id)
    {
        NoteModel model;
        var note = await _notesService.GetAsync(id);
        model = _mapper.ToNoteModel(note);
        model.Mode = ModelMode.View;
        
        return View("Note", model);
    }

    //todo[vg]:check
    [HttpGet]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        await _notesService.DeleteAsync(id);
        return RedirectToAction("List");
    }
    
    //todo[vg]:check
    [HttpGet]
    public async Task<IActionResult> CreateAsync()
    {
        var model = new NoteModel()
        {
            Mode = ModelMode.Create
        };
        return View(model);
    }

    //todo[vg]:check
    private string SeparateTagsFromName(string name, out List<string> tags)
    {
        tags = new();
        if (String.IsNullOrEmpty(name)) return name;
        var parts = name.Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        tags = parts.Where(x => x.StartsWith("#")).ToList();
        return name;
    }
}