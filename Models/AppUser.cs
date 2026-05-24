using Google.Cloud.Firestore;

namespace TodoFirebaseApp.Models;

[FirestoreData]
public class AppUser
{
    [FirestoreDocumentId]
    public string? Id { get; set; }

    [FirestoreProperty]
    public string Email { get; set; } = "";

    [FirestoreProperty]
    public string PasswordHash { get; set; } = "";
}