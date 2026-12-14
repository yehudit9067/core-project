using System.Text.Json;
using System.Text.Json.Serialization;
using TravelApi.Interfaces;
using TravelApi.Models;

namespace TravelApi.Services;

/// <summary>
/// שירות אחסון הטיולים בקובץ JSON. רשום כ-Singleton, ולכן כל גישה
/// לנתונים מוגנת בנעילה (lock) וכל כתיבה מתבצעת בצורה אטומית.
/// </summary>
public class UserService : IUserService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // כדי שה-enum יישמר וייקרא כמחרוזת ("Admin") ולא כמספר.
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly string _tempPath;
    private readonly object _lock = new();
    private readonly List<User> _users;

    public UserService(IWebHostEnvironment environment)
    {
        // שם הקובץ חייב להיות זהה בדיוק לשם שעל הדיסק — כולל אותיות גדולות/קטנות.
        _filePath = Path.Combine(environment.ContentRootPath, "Data", "users.json");
        _tempPath = _filePath + ".tmp";

        _users = Load(_filePath);
    }

    public IReadOnlyList<User> GetAll()
    {
        lock (_lock)
        {
            return _users.OrderBy(user => user.JoinedAt).ToArray();
        }
    }

    public User? Get(Guid id)
    {
        lock (_lock)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }
    }

    public User Add(UserRequest request)
    {
        var user = ToUser(Guid.NewGuid(), request);

        lock (_lock)
        {
            _users.Add(user);
            Save();
        }

        return user;
    }

    public User? Update(Guid id, UserRequest request)
    {
        var user = ToUser(id, request);

        lock (_lock)
        {
            var index = _users.FindIndex(u => u.Id == id);
            if (index < 0)
            {
                return null;
            }

            _users[index] = user;
            Save();
        }

        return user;
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            var removed = _users.RemoveAll(user => user.Id == id) > 0;
            if (removed)
            {
                Save();
            }

            return removed;
        }
    }

    private static User ToUser(Guid id, UserRequest request) => new(
        id,
        request.Name.Trim(),
        request.Email.Trim(),
        request.Role,
        DateOnly.FromDateTime(DateTime.UtcNow));
      

    private static List<User> Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        var json = File.ReadAllText(filePath);
        return string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<List<User>>(json, JsonOptions) ?? [];
    }

    /// <summary>
    /// כתיבה אטומית: קודם לטמפוררי, ואז החלפה. צריך להיקרא בתוך lock.
    /// </summary>
    private void Save()
    {
        var json = JsonSerializer.Serialize(_users, JsonOptions);

        File.WriteAllText(_tempPath, json);
        File.Move(_tempPath, _filePath, overwrite: true);
    }
}