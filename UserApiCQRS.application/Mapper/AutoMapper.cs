using AutoMapper;

namespace UserApiCQRS.application.Mapper
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<Domain.UserEntity, DTO.UserDTO>();
        }
    }
}
