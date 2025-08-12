using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using StudyHub.Enums;
using StudyHub.Interfaces;

namespace StudyHub.Models;

public class User(int id, string name, string lastName, bool isMale, DateTime dateOfBirth, string phoneNumber, string email,
    string password, UserRole userRole) : IIdentity
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public string LastName { get; set; } = lastName;
    public bool IsMale { get; set; } = isMale;
    public DateTime DateOfBirth { get; set; } = dateOfBirth;
    public string PhoneNumber { get; set; } = phoneNumber;
    public string Email { get; set; } = email;
    public string Password { get; set; } = password;

    [JsonConverter(typeof(StringEnumConverter))]
    public UserRole UserRole { get; set; } = userRole;

    [JsonIgnore]
    public string FullName => $"{Name} {LastName}";
}