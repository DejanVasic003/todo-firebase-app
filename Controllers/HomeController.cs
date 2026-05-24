using Microsoft.AspNetCore.Mvc;
using TodoFirebaseApp.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace TodoFirebaseApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly FirestoreService _firestoreService;

    public HomeController(FirestoreService firestoreService)
    {
        _firestoreService = firestoreService;
    }

    public async Task<IActionResult> Index(string filter = "all", string search = "", string sort = "newest")
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var allTodos = await _firestoreService.GetTodosAsync(userId);
        var todos = allTodos;

        if (!string.IsNullOrWhiteSpace(search))
        {
            todos = todos
                .Where(x => x.Title.ToLower().Contains(search.ToLower()))
                .ToList();
        }

        todos = filter switch
        {
            "active" => todos.Where(x => !x.IsDone).ToList(),
            "done" => todos.Where(x => x.IsDone).ToList(),
            _ => todos
        };

        todos = sort switch
        {
            "priority" => todos.OrderByDescending(x => x.Priority == "Visok")
                               .ThenByDescending(x => x.Priority == "Normal")
                               .ToList(),
            "due" => todos.OrderBy(x => string.IsNullOrWhiteSpace(x.DueDate))
                          .ThenBy(x => x.DueDate)
                          .ToList(),
            _ => todos.OrderBy(x => x.IsDone).ThenByDescending(x => x.CreatedAt).ToList()
        };

        ViewBag.Filter = filter;
        ViewBag.Search = search;
        ViewBag.Sort = sort;

        ViewBag.Total = allTodos.Count;
        ViewBag.Done = allTodos.Count(x => x.IsDone);
        ViewBag.Active = allTodos.Count(x => !x.IsDone);

        ViewBag.Progress = allTodos.Count == 0 ? 0 : (int)Math.Round((double)ViewBag.Done / allTodos.Count * 100);

        return View(todos);
    }

    [HttpPost]
    public async Task<IActionResult> Add(string title, string priority, string category, string? dueDate)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
await _firestoreService.AddTodoAsync(title, priority, category, dueDate, userId);
            TempData["Message"] = "Zadatak je uspešno dodat.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Update(string id, string title, string priority, string category, string? dueDate)
    {
        await _firestoreService.UpdateTodoAsync(id, title, priority, category, dueDate);
        TempData["Message"] = "Zadatak je izmenjen.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(string id)
    {
        await _firestoreService.ToggleTodoAsync(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        await _firestoreService.DeleteTodoAsync(id);
        TempData["Message"] = "Zadatak je obrisan.";
        return RedirectToAction("Index");
    }
}