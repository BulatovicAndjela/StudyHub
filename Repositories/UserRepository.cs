using StudyHub.Models;

namespace StudyHub.Repositories;

public class UserRepository<T>() : JsonRepositoryBase<T>(FileName) where T : User
{
    private const string FileName = "users.json";

}