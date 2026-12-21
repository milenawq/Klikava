namespace Klikava.Models.Entities
{
    public class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Customer = "Customer";
        public const string Seller = "Seller";
        public static readonly string[] All = { SuperAdmin, Admin, Seller, Customer };

    }
}
