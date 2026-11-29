using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs
{
    public class StoreDTOs
    {

        // ---------- קטגוריות ----------
        public record CategoryDTO(int id, string category_name);

        // ---------- משתמשים ----------
        // החזרה ללקוח (בלי סיסמה)
        public record UserDTO(int id, string email, string first_name, string last_name);

        // הרשמה (קבלה מהלקוח)
        public record RegisterDTO(string email, string first_name, string last_name, string password);

        // התחברות (קבלה מהלקוח)
        public record LoginDTO(string email, string password);

        // ---------- מוצרים ----------
        // החזרה ללקוח
        public record ProductDTO(
            int id,
            string product_name,
            decimal price,
            string? description,
            string? image_name
        );

        // ---------- הזמנות ----------
        public record OrderItemDTO(int product_id, string product_name, int quantity);

        // החזרה ללקוח
        public record OrderDTO(
            int id,
            DateOnly date,
            decimal order_sum,
            int user_id,
            List<OrderItemDTO> items
        );

        // יצירת הזמנה (קבלה מהלקוח)
        public record CreateOrderItemDTO(int product_id, int quantity);
        public record CreateOrderDTO(int user_id, List<CreateOrderItemDTO> items);









    }
}
