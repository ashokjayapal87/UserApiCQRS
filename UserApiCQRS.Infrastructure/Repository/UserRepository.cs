using UserApiCQRS.application;
using UserApiCQRS.application.DTO;
using UserApiCQRS.Domain;

namespace UserApiCQRS.Infrastructure;

public class UserRepository : GenericRepository<UserEntity>, IUserRepository
{
    public UserRepository(DbContextClass context) : base(context)
    {
    }
}
