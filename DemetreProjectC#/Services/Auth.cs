using DemetreProjectC_.Modules;

namespace DemetreProjectC_.Services;

public class Auth
{
    private readonly List<User> _users;
    private readonly FileService _fileService;

    public Auth(List<User> users, FileService fileservice)
    {
        _users = users;
        _fileService = fileservice;
    }

    public bool Register(string username, string password, UserRole role, decimal balance, out string error)
    {
        error = string.Empty;
        string cleanUser = username.Trim();
        string cleanPass = password.Trim();

        if (string.IsNullOrWhiteSpace(cleanUser) || string.IsNullOrWhiteSpace(cleanPass))
        {
            error = "Username and password cannot be empty.";
            return false;
        }

        if (_users.Any(u => u.Username.Equals(cleanUser, StringComparison.OrdinalIgnoreCase)))
        {
            error = "Username is already taken.";
            return false;
        }

        var newUser = new User
        {
            Username = cleanUser,
            Password = cleanPass,
            Role = role,
            Balance = balance
        };

        _users.Add(newUser);
        _fileService.SaveUsers(_users);
        return true;
    }

    public User? Login(string username, string password)
    {
        string cleanUser = username.Trim();
        string cleanPass = password.Trim();
        return _users.FirstOrDefault(u => u.Username == cleanUser && u.Password == cleanPass);
    }
}