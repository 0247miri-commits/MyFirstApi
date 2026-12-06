using Entities;
using Microsoft.EntityFrameworkCore.Storage;
using Repository;

namespace Store.Tests.Repositories
{
    // כל בדיקה רצה בתוך טרנזקציה שמתבטלת בסופה, כך שכל בדיקה מתחילה ממסד ריק
    public abstract class RepositoryTestBase : IDisposable
    {
        private readonly IDbContextTransaction _transaction;

        protected storeDBContext Context { get; }

        protected RepositoryTestBase(DatabaseFixture fixture)
        {
            Context = fixture.CreateContext();
            _transaction = Context.Database.BeginTransaction();
        }

        // מנקה את המעקב של EF כדי שהבדיקה תקרא מהמסד ולא מאובייקטים שכבר בזיכרון
        protected void ClearTracking() => Context.ChangeTracker.Clear();

        protected async Task<Category> AddCategoryAsync(string name)
        {
            var category = new Category { category_name = name };
            Context.Categories.Add(category);
            await Context.SaveChangesAsync();
            return category;
        }

        protected async Task<Product> AddProductAsync(Category category, string name, decimal price, string description)
        {
            var product = new Product
            {
                product_name = name,
                price = price,
                description = description,
                image_name = $"{name}.png",
                category_id = category.id
            };
            Context.Products.Add(product);
            await Context.SaveChangesAsync();
            return product;
        }

        protected async Task<User> AddUserAsync(string email, string password = "secret")
        {
            var user = new User { Email = email, Password = password, First_name = "Dina", Last_name = "Levi" };
            Context.Users.Add(user);
            await Context.SaveChangesAsync();
            return user;
        }

        protected async Task<Order> AddOrderAsync(User user, params (Product Product, int Quantity)[] items)
        {
            var order = new Order
            {
                user_id = user.Id,
                date = new DateOnly(2026, 1, 1),
                Order_Items = items
                    .Select(item => new Order_Item { product_id = item.Product.id, quantity = item.Quantity })
                    .ToList()
            };
            Context.Orders.Add(order);
            await Context.SaveChangesAsync();
            return order;
        }

        public void Dispose()
        {
            _transaction.Rollback();
            _transaction.Dispose();
            Context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
