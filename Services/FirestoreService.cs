using Google.Cloud.Firestore;
using TodoFirebaseApp.Models;

namespace TodoFirebaseApp.Services;

public class FirestoreService
{
    private readonly FirestoreDb _db;

    public FirestoreService(IConfiguration configuration)
    {
        string projectId = configuration["Firebase:ProjectId"]!;
        string keyPath = configuration["Firebase:KeyPath"]!;

        Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", keyPath);

        _db = FirestoreDb.Create(projectId);
    }

    public async Task<AppUser?> GetUserByEmailAsync(string email)
    {
        var snapshot = await _db.Collection("users")
            .WhereEqualTo("Email", email)
            .GetSnapshotAsync();

        var doc = snapshot.Documents.FirstOrDefault();

        if (doc == null)
            return null;

        var user = doc.ConvertTo<AppUser>();
        user.Id = doc.Id;

        return user;
    }

    public async Task<string> RegisterUserAsync(string email, string password)
    {
        var user = new AppUser
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        var doc = await _db.Collection("users").AddAsync(user);

        return doc.Id;
    }

    public async Task<List<TodoItem>> GetTodosAsync(string userId)
    {
        var snapshot = await _db.Collection("todos")
            .WhereEqualTo("UserId", userId)
            .GetSnapshotAsync();

        return snapshot.Documents
            .Select(doc =>
            {
                var item = doc.ConvertTo<TodoItem>();
                item.Id = doc.Id;
                return item;
            })
            .OrderBy(x => x.IsDone)
            .ThenByDescending(x => x.CreatedAt)
            .ToList();
    }

    public async Task AddTodoAsync(string title, string priority, string category, string? dueDate, string userId)
    {
        var todo = new TodoItem
        {
            Title = title,
            Priority = priority,
            Category = category,
            DueDate = dueDate,
            UserId = userId,
            IsDone = false,
            CreatedAt = Timestamp.GetCurrentTimestamp()
        };

        await _db.Collection("todos").AddAsync(todo);
    }

    public async Task UpdateTodoAsync(string id, string title, string priority, string category, string? dueDate)
    {
        var docRef = _db.Collection("todos").Document(id);

        await docRef.UpdateAsync(new Dictionary<string, object>
        {
            { "Title", title },
            { "Priority", priority },
            { "Category", category },
            { "DueDate", dueDate ?? "" }
        });
    }

    public async Task ToggleTodoAsync(string id)
    {
        var docRef = _db.Collection("todos").Document(id);
        var snapshot = await docRef.GetSnapshotAsync();

        if (snapshot.Exists)
        {
            var todo = snapshot.ConvertTo<TodoItem>();

            await docRef.UpdateAsync("IsDone", !todo.IsDone);
        }
    }

    public async Task DeleteTodoAsync(string id)
    {
        await _db.Collection("todos")
            .Document(id)
            .DeleteAsync();
    }
}