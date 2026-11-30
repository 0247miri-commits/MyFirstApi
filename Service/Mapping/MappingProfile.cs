using Entities;
using AutoMapper;
using static Service.DTOs.StoreDTOs;

namespace MyApiProject.Mapping
{
    //The assignment asks every service class to implement an interface: is this class a service? If it is, add its interface
    public class MappingProfile : Profile
    {


        public MappingProfile()
        {
            // כאן כל ה-CreateMap
            CreateMap<Category, CategoryDTO>();


            // הרשמה של לקוח - מגיע עם ססמא ללא ID ומוחזר עם ID
            CreateMap<RegisterDTO, User>();

           // החזרה של לקוח מההרשמה - חוזר ללא סיסמא
            CreateMap<User, UserDTO>();

            // כניסה למערכת של לקוח
            CreateMap<LoginDTO, User>();

            // כשנרצה להחזיר ללקוח מוצר מDB
            CreateMap<Product, ProductDTO>();

            CreateMap<CreateOrderItemDTO, Order_Item>();

            CreateMap<Order_Item,OrderItemDTO>();



            // שם שונה במקור וביעד
            CreateMap<CreateOrderDTO, Order>().
                ForMember(destination => destination.Order_Items,
                opts => opts.MapFrom(src => src.items));


            CreateMap<Order, OrderDTO>()
               .ForMember(dest => dest.items,
                          opts => opts.MapFrom(src => src.Order_Items));



        }





    }
}
