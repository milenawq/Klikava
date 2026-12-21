namespace Klikava.Models.Entities
{
    public class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Customer = "Customer";
        public const string Seller = "Seller";

        public const string AdminOrSuper = SuperAdmin + "," + Admin;
        public static readonly string[] All = { SuperAdmin, Admin, Seller, Customer };

    }
}
