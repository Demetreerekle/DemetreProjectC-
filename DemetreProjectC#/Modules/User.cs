using System;
using System.Collections.Generic;
using System.Text;

namespace DemetreProjectC_.Modules;
public enum UserRole
{
    Admin,
    User,
}
public class User
{
    public string Username { get; set; }
    public string Password { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public decimal Balance { get; set; }

}
