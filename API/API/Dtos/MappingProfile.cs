
using AutoMapper;
using API.Data.Entities;

namespace API.Dtos
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => src.Name)
                )
                .ForMember(
                    dest => dest.DepartmentTitle,
                    opt => opt.MapFrom(src => src.Department.Title)
                );

            CreateMap<Employee, EmployeeDto>()
                .ForMember(
                    dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department.Title)
                );
        }
    }
}
