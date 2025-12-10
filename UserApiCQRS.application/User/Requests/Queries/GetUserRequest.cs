using MediatR;
using UserApiCQRS.application.DTO;

namespace UserApiCQRS.application.User.Requests.Queries;

public class GetUserRequest : IRequest<UserDTO>
{
    public int UserId { get; set; }
}
