//using UserApiCQRS.application.DTO;
using UserApiCQRS.Domain;

namespace UserApiCQRS.application;

public interface IUserRepository : IGenericRepository<UserEntity>
{
}
