using AutoMapper;
using MediatR;
using UserApiCQRS.application.DTO;
using UserApiCQRS.application.User.Requests.Queries;

namespace UserApiCQRS.application.User.Handlers.Queries;

public class GetUserRequestHandlers : IRequestHandler<GetUserRequest, UserDTO>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    public GetUserRequestHandlers(IUserRepository repository, IMapper mapper)
    {
        _userRepository = repository;
        _mapper = mapper;
    }

    public async Task<UserDTO> Handle(GetUserRequest request, CancellationToken cancellationToken)
    {
        var userResponse = await _userRepository.GetIdAsync(request.UserId);
        var getUserDTO = _mapper.Map<UserDTO>(userResponse);
        return getUserDTO;
    }
}
