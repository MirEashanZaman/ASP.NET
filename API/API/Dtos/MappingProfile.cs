using System;
using System.Collections.Generic;
using AutoMapper;
using API.Data.Entities;
using API.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API.Dtos;

namespace API.Dtos
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentDto>().ForMember(d=>d.FullName,s=>s.MapFrom(e=>e.Name));
        }
    }
}
