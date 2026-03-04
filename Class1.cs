using System;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Net.Mail;
using Perfume_shop;
using System.Net;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;




namespace Perfume_shop
{

    public static class Forms
    {
      
 
        public static loginForm loginform;
        public static Mainform mainform;
        public static AdminForm adminform;
        public static MenCategory Menform;
        public static WomenCategory womenform;
        public static DetailsForm detailsForm;
        public static CardForm cardform;
        public static CheckOutform checkoutform;

    }









    // This is the entity class

    public class Account
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }   // unique
        public bool IsEmailVerified { get; set; } = false;//this to check the email is real 
        public string PasswordHash { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Role { get; set; } = "User";
        public string? EmailVerificationCode { get; set; }
        // this attributes is for google sign up 
        public string? GoogleId { get; set; }   // nullable
        public bool IsGoogleAccount { get; set; }


        //TO CHECK IF EMAIL IS VALID 
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        //sending email verifivation 
        public static bool SendVerificationEmail(string toEmail, string code)
        {
            try
            {
                var fromAddress = new MailAddress("molechinesecorner@gmail.com", "Perfume Shop");
                var toAddress = new MailAddress(toEmail);

                // Get app password from environment variable
                var fromPassword = Environment.GetEnvironmentVariable("EMAIL_APP_PASSWORD")?.Trim();

                if (string.IsNullOrEmpty(fromPassword))
                    throw new Exception("EMAIL_APP_PASSWORD environment variable is missing.");

                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword),
                    Timeout = 10000 // Sets a 10-second timeout if 10s finish it goes to catch block
                };

                using (var message = new MailMessage(fromAddress, toAddress))
                {
                    message.Subject = "Verify your email";
                    message.Body = $"Your verification code is: {code}";
                    smtp.Send(message);
                }
                return true;
            }

            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred. Please try again later.");
                // Log the error: Console.WriteLine(ex.Message);
                return false;
            }

        }
};









    // the perfume brand class 
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }









    public class Product
    {
        public int Id { get; set; }
        public string  Name { get; set; }
        public string Gender { get; set; }
        public decimal Price  { get; set; }
        public string Size { get; set; } = "Standard";
        public string ImagePath { get; set; }
        public string Description { get; set; }
        // Analytics & Top Sales Logic
        public int SalesCount { get; set; } = 0;

        // Foreign Key for Brand
        public int BrandId { get; set; }
        public virtual Brand Brand { get; set; }
        public int StockQuantity { get; set; }

        // constructer 
        public Product() { }
        public Product(
      int id,
      string name,
      string gender,
      decimal price,
      string size,
      string imagePath,
      string description,
      int brandId
  )
        {
            Id = id;
            Name = name;
            Gender = gender;
            Price = price;
            Size = size;
            ImagePath = imagePath;
            Description = description;
            BrandId = brandId;
        }
        public static Image LoadImageSafe(string path)
        {
            if (!File.Exists(path))
            {
               
                return null;
              

            }
               

            using (var temp = Image.FromFile(path))
            {
                return new Bitmap(temp);
            }
        }

    }












   









    // card item class 
    public class CartItem
    {
        public Product Products { get; set; }

        public int Quantity { get; set; }

        public string SelectedSize { get; set; }

        [NotMapped]// we didnt mapthe card item to DB , but if we did  image shoudnt be mapped 
        public Image ProductImage { get; set; }
        // the total price 
        public decimal TotalPrice => Products.Price * Quantity;
       

    }














    public static class CartManager
    {
        public static List<CartItem> Items { get; private set; } = new List<CartItem>();

        // Event fired when cart changes (add/remove/update quantity)
        public static event EventHandler CartChanged;



        public static void AddItem(CartItem item)
        {
            if (item == null) return;

            //  if same product+size exists, increase quantity instead of new row.
            var existing = Items.Find(x =>
                x.Products.Id == item.Products.Id &&
                x.SelectedSize == item.SelectedSize);

            if (existing != null)
            {
                existing.Quantity += item.Quantity;
            }
            else
            {
                Items.Add(item);
            }

            CartChanged?.Invoke(null, EventArgs.Empty);
        }


        public static void RemoveItem(CartItem item)
        {
            if (item == null) return;
            Items.Remove(item);
            CartChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void UpdateQuantity(CartItem item, int newQty)
        {
            if (item == null) return;
            item.Quantity = newQty;
            //in case the card chnaged (null = we dont care who is the sender ) ( not even happen )
            // just telling the card form that something chnaged 
            CartChanged?.Invoke(null, EventArgs.Empty);
        }

        public static decimal Subtotal()
        {
            decimal s = 0;
            foreach (var it in Items) s += it.TotalPrice;
            return s;
        }

        public static int TotalItems()
        {

            return Items.Sum(i => i.Quantity);
        }

        public static void Clear()
        {
            Items.Clear();
            CartChanged?.Invoke(null, EventArgs.Empty);
        }
    }


















    //CLASS FOR USER OR GUEST CHECK , IT CAN USE TO YAKE ACCOUNTS INFO (More flexible and professional )
    public static class UserSession
    {
        public static Account CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsGuest { get; set; }
    }


















    public class Discount
    {
        public int Id { get; set; }

        public string CouponName { get; set; }

        public string DiscountType { get; set; }
        // Percentage / Fixed Amount / BuyXGetY / FreeShipping

        public decimal DiscountValue { get; set; }

        public DateTime ValidUntil { get; set; }

        public bool ApplyToAll { get; set; }

        public int? BrandId { get; set; }
        public Brand? Brand { get; set; }

        public string? Category { get; set; } // Male / Female

        public int RedemptionCount { get; set; } = 0; // how many times used
    }
















    public class Order
    {
        public int Id { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }

        public string Status { get; set; } = "Pending";

        public string ShippingAddress { get; set; }
        public string PhoneNumber { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }



















    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } // snapshot
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }
        public string Size { get; set; }
    }

















    // This is the DbContext
    public class dbManager : DbContext
    {
        // creating a table name Tests ( contains TestEntity attributes ) 
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> Orderitems { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                "Server=.;Database=Perfume_shop;Trusted_Connection=True;TrustServerCertificate=True"
            );
        }
        // for clearing how many digits after . for the Price 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // call this first to fix any weird EF issues 
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // make the Emiail unique 
            modelBuilder.Entity<Account>().HasIndex(a => a.Email).IsUnique();
            modelBuilder.Entity<Account>().Property(a => a.Email).IsRequired();
            modelBuilder.Entity<Account>().Property(a => a.PasswordHash).IsRequired();

            //setting limits for db 
            modelBuilder.Entity<Account>().Property(a => a.Email).HasMaxLength(150);
            modelBuilder.Entity<Account>().Property(a => a.FirstName).HasMaxLength(50);
            modelBuilder.Entity<Account>().Property(a => a.LastName) .HasMaxLength(50);

            //setting relationships to avoid any problems ( Ef do it but itself but we just added for secure)
            modelBuilder.Entity<Product>().HasOne(p => p.Brand) .WithMany() .HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);

        }

    };

}
