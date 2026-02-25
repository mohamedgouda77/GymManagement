using AutoMapper;
using GymManagementBLL.ViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL
{
    public class MappingProfile :Profile
    {
        public MappingProfile() 
        {
            MapSession();
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                     .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                     .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                     .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());
            CreateMap<Category, CategorySelectViewModel>()
                     .ForMember(x => x.Name,x => x.MapFrom(c => c.CategoryName));


            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<UpdateSessionViewModel, Session>().ReverseMap();

            CreateMap<Category, CategorySelectViewModel>();

            CreateMap<Trainer, TrainerSelectViewModel>();

        }
       
    }
}
