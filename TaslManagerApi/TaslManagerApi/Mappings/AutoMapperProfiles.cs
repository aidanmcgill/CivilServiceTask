using AutoMapper;
using TaskManagerApi.Model.Domain;
using TaskManagerApi.Model.Dtos;

namespace TaskManagerApi.Mappings
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Assignment, CreateAssignmentDto>().ReverseMap();
            CreateMap<Assignment, ReturnAssignmentDto>().ReverseMap();
        }
    }
}
