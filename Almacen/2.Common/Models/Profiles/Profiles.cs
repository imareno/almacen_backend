
using Api._2.Common.Models.Security;
using AutoMapper;

namespace Api._2.Common.Models.Profiles
{
    public class Profiles : Profile
    {
        public Profiles()
        {
          
            CreateMap<Login, LoginDto>();
   
        }
    }
}
