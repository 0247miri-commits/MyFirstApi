using Entities;
using AutoMapper;
using static Service.DTOs.StoreDTOs;

namespace MyApiProject.Mapping
{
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
            CreateMap<LoginDTO, LoginDetails>();

            // כשנרצה להחזיר ללקוח מוצר מDB
            CreateMap<Product, ProductDTO>();

            CreateMap<CreateOrderItemDTO, Order_Item>();
            CreateMap<CreateOrderDTO, Order>();


            CreateMap<Order_Item, OrderItemDTO>()
            .ForCtorParam("product_name",
                  opt => opt.MapFrom(src => src.product.product_name));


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
