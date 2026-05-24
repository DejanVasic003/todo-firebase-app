using Google.Cloud.Firestore;

namespace TodoFirebaseApp.Models;

[FirestoreData]
public class TodoItem
{
    [FirestoreDocumentId]
    public string? Id { get; set; }

    [FirestoreProperty]
    public string Title { get; set; } = "";

    [FirestoreProperty]
    public bool IsDone { get; set; }

    [FirestoreProperty]
    public string Priority { get; set; } = "Normal";

    [FirestoreProperty]
    public string Category { get; set; } = "Privatno";

    [FirestoreProperty]
    public string? DueDate { get; set; }

    [FirestoreProperty]
    public string UserId { get; set; } = "";

    [FirestoreProperty]
    public Timestamp CreatedAt { get; set; } = Timestamp.GetCurrentTimestamp();
}