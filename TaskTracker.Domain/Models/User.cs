using System.Net.NetworkInformation;

namespace TaskTracker.Domain.Models;

// User Domain model
public class User
{
    public int Id { get; set; }
    public string Login { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }

    /*private Role _role;
    public Role Role
    {
        get => _role;
        set
        {
            if (_role == value) return;

            _role = value;
        }
    }*/
}/*
public enum Role
{
    PROCESS_ADMIN = 0,
    PROCESS_USER = 1,
}*/