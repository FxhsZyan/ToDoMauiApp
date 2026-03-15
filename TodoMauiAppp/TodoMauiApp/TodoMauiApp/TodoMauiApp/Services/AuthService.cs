using System.Collections.ObjectModel;
using System.Text.Json;
using TodoMauiApp.Models;

namespace TodoMauiApp.Services
{
    public class AuthService
    {
        private static AuthService? _instance;
        public static AuthService Instance => _instance ??= new AuthService();

        private const string UsersKey = "RegisteredUsers";
        private const string CurrentUserKey = "CurrentUser";

        public User? CurrentUser { get; private set; }

        private AuthService() { }

        // Register new user
        public async Task<(bool success, string message)> RegisterUser(string userName, string email, string password)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return (false, "All fields are required");
                }

                // Validate email format
                if (!IsValidEmail(email))
                {
                    return (false, "Please enter a valid email address");
                }

                if (password.Length < 6)
                {
                    return (false, "Password must be at least 6 characters");
                }

                // Get existing users
                var users = await GetAllUsers();

                // Check if email already exists
                if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                {
                    return (false, "Email already registered");
                }

                // Create new user
                var newUser = new User
                {
                    UserId = users.Count > 0 ? users.Max(u => u.UserId) + 1 : 1,
                    UserName = userName,
                    Email = email.ToLower(),
                    Password = password
                };

                users.Add(newUser);

                // Save users
                await SaveUsers(users);

                return (true, "Registration successful!");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        // Login user
        public async Task<(bool success, string message)> LoginUser(string email, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return (false, "Email and password are required");
                }

                var users = await GetAllUsers();
                var user = users.FirstOrDefault(u =>
                    u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    u.Password == password);

                if (user == null)
                {
                    return (false, "Invalid email or password");
                }

                // Set current user
                CurrentUser = user;
                await SaveCurrentUser(user);

                return (true, "Login successful!");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        // Logout user
        public async Task LogoutUser()
        {
            CurrentUser = null;
            Preferences.Remove(CurrentUserKey);

            // Clear todos when logging out
            TodoDataService.Instance.ClearTodos();
        }

        // Check if user is logged in
        public async Task<bool> IsUserLoggedIn()
        {
            if (CurrentUser != null)
                return true;

            var currentUserJson = Preferences.Get(CurrentUserKey, null);
            if (string.IsNullOrEmpty(currentUserJson))
                return false;

            try
            {
                CurrentUser = JsonSerializer.Deserialize<User>(currentUserJson);
                return CurrentUser != null;
            }
            catch
            {
                return false;
            }
        }

        // Get all registered users
        private async Task<List<User>> GetAllUsers()
        {
            var usersJson = Preferences.Get(UsersKey, null);
            if (string.IsNullOrEmpty(usersJson))
                return new List<User>();

            try
            {
                return JsonSerializer.Deserialize<List<User>>(usersJson) ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }

        // Save users to preferences
        private async Task SaveUsers(List<User> users)
        {
            var json = JsonSerializer.Serialize(users);
            Preferences.Set(UsersKey, json);
        }

        // Save current user
        private async Task SaveCurrentUser(User user)
        {
            var json = JsonSerializer.Serialize(user);
            Preferences.Set(CurrentUserKey, json);
        }

        // Get current user info
        public string GetUserName() => CurrentUser?.UserName ?? "User";
        public string GetUserEmail() => CurrentUser?.Email ?? "user@example.com";
        public int GetUserId() => CurrentUser?.UserId ?? 0;

        // Email validation helper
        private bool IsValidEmail(string email)
        {
            try
            {
                // Basic email validation
                if (string.IsNullOrWhiteSpace(email))
                    return false;

                // Check for @ symbol
                if (!email.Contains("@"))
                    return false;

                // Split by @
                var parts = email.Split('@');
                if (parts.Length != 2)
                    return false;

                // Check parts aren't empty
                if (string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
                    return false;

                // Check domain has a dot
                if (!parts[1].Contains("."))
                    return false;

                // Check domain parts
                var domainParts = parts[1].Split('.');
                if (domainParts.Length < 2)
                    return false;

                // Check domain parts aren't empty
                foreach (var part in domainParts)
                {
                    if (string.IsNullOrWhiteSpace(part))
                        return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}