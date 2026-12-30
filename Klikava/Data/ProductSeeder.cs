using Klikava.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Klikava.Data
{
    public static class ProductSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            if (await db.Products.AnyAsync())
                return;

            var categories = await db.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);
            var home = categories["Home and comfort"];
            var kitchen = categories["Kitchen"];
            var beauty = categories["Beauty and care"];
            var children = categories["Goods for children"];
            var office = categories["Office"];

            var seller = await userManager.FindByEmailAsync("seller@klikava.test");

            var products = new List<Product>
            {
                // Порядок параметров: название, категория, цена, старая цена (null — без скидки), продано, рейтинг, фото, теги, описание

                // Каталог «Everything you need in one place!» 
                
                Make("NUOYAQI Men's Corduroy Crossbody Bag", beauty, 68, 80, 422, 4, "corduroy-bag",
                     "bag,men,corduroy", "Compact corduroy crossbody bag with an adjustable strap and a front pocket."),
                Make("High-Quality Solid Color Leather Texture Phone Case", office, 31, 40, 2521, 5, "leather-phone-case",
                     "phone,case,leather", "Phone case with a leather texture and camera protection."),
                Make("Silvery Thorn Rings Spiked Wire Rings", beauty, 2, 5, 5213, 3, "thorn-ring",
                     "ring,jewelry,gothic", "Open silver-tone ring in the shape of a thorn wire."),
                Make("Three-dimensional Water Ripples Phone Case", office, 4, 10, 3214, 5, "ripples-phone-case",
                     "phone,case,mirror", "Mirror phone case with a three-dimensional water ripples effect."),


                Make("Glossy Finish | Men's Casual Crew Neck T-Shirt", beauty, 123, null, 5315, 4, "crew-neck-tshirt",
                     "t-shirt,men,clothes", "Black cotton T-shirt with a glossy print."),
                Make("White and Black ABS Material 911 Super Sports Car", children, 53, null, 943, 4, "sports-car-model",
                     "toy,car,constructor", "Construction set: a white sports car model made of ABS plastic."),
                Make("Pair Elegant Vintage Irregular Heart Design Earrings", beauty, 2, null, 351, 5, "heart-earrings",
                     "earrings,jewelry,heart", "Vintage stud earrings in the shape of red hearts."),
                Make("MexicanMan's Personalized Ring - Bohemian", beauty, 32, null, 864, 4, "bohemian-ring",
                     "ring,jewelry,men", "Adjustable twisted ring in bohemian style."),


                Make("Gothic Punk Cross Ring | Unisex Zinc Alloy", beauty, 2, 5, 5213, 3, "gothic-cross-ring",
                     "ring,jewelry,gothic", "Unisex zinc alloy ring with a gothic cross."),
                Make("Trendy Glossy Patent Shoulder Bag for Women", beauty, 32, null, 5423, 3, "patent-shoulder-bag",
                     "bag,women,patent", "Glossy patent leather shoulder bag."),
                Make("A Trendy And Simple Lightning Bolt Open Ring", beauty, 421, 450, 8246, 4, "lightning-ring",
                     "ring,jewelry,silver", "Open ring in the shape of a lightning bolt."),
                Make("Vintage Square Glasses for Men 2023", beauty, 42, null, 715, 5, "square-glasses",
                     "glasses,men,vintage", "Square glasses in a transparent frame."),


                Make("Cross Star Shape Pendant Necklace For Men", beauty, 23, 25, 5213, 5, "cross-star-pendant",
                     "necklace,pendant,men", "Silver-tone chain with a cross star pendant."),
                Make("Starlight Titanium Steel Bracelet for Men", beauty, 13, 15, 731, 2, "starlight-bracelet",
                     "bracelet,steel,men", "Titanium steel chain bracelet with star details."),
                Make("Men's Casual Faux Leather Folding Wallet", office, 62, null, 125, 5, "leather-wallet",
                     "wallet,men,leather", "Folding faux leather wallet with a printed pattern."),
                Make("Car Silhouette Metal Wall Art, 39.98*14.88 cm", home, 24, null, 942, 3, "car-wall-art",
                     "decor,wall,metal", "Metal wall decoration in the shape of a sports car silhouette."),


                Make("JSQ Men's Black Genuine Faux Leather Belt", beauty, 68, 80, 422, 4, "leather-belt",
                     "belt,men,leather", "Black faux leather belt with a metal buckle."),
                Make("Ninja Statue Set - Sword Master Miniature", home, 31, 40, 743, 5, "ninja-statue",
                     "decor,statue,miniature", "Set of two miniature sword master statues."),
                Make("Men's Cross Pendant Necklace", beauty, 2, 5, 853, 3, "cross-pendant",
                     "necklace,pendant,cross", "Chain necklace with a black cross pendant."),
                Make("Crown Of Thorns - Silvery Ring, Gothic Ring", beauty, 4, 10, 543, 5, "crown-of-thorns-ring",
                     "ring,jewelry,gothic", "Silver-tone ring in the shape of a crown of thorns."),


                Make("New Fashion Vintage Creative Versatile Niche Ring", beauty, 123, null, 5315, 4, "vintage-niche-ring",
                     "ring,jewelry,vintage", "Open ring with a smooth wavy shape."),
                Make("Bold Neo-Gothic Viking Black Dragon Ring", beauty, 53, null, 2521, 4, "viking-dragon-ring",
                     "ring,jewelry,dragon", "Black ring in the shape of a dragon in neo-gothic style."),
                Make("CreativePuppy Keychain, Plating Hanging", beauty, 4, null, 3214, 5, "puppy-keychain",
                     "keychain,accessories,puppy", "Metal keychain in the shape of a balloon puppy."),


                Make("Plush Cartoon Cat Toy for Cats", home, 2, 5, 732, 3, "cat-toy",
                     "toy,plush,cat", "Soft plush cat toy in cartoon style."),
                Make("Fashion Ink Gray Glass Bead Bracelet", beauty, 54, null, 542, 3, "glass-bead-bracelet",
                     "bracelet,beads,glass", "Bracelet made of gray glass beads with an ink pattern."),
                Make("Elegant Golden-Tone Necklace with Red Heart", beauty, 2, 5, 7423, 3, "golden-heart-necklace",
                     "necklace,heart,gold", "Golden-tone necklace with a small red heart."),
                Make("Three-dimensional Water Ripples Bracelet", beauty, 14, null, 3214, 5, "ripples-bracelet",
                     "bracelet,jewelry,silver", "Tennis bracelet with shining stones."),

                
                Make("Mobius Wave Ring, Adjustable Open Cuff", beauty, 2, 5, 5213, 3, "mobius-ring",
                     "ring,jewelry,adjustable", "Adjustable open cuff ring in the shape of a Mobius wave."),
                Make("Elegant & Sexy Star Pendant Necklace", beauty, 2, 5, 5213, 3, "star-pendant",
                     "necklace,pendant,star", "Necklace with a red star pendant."),
                Make("Chic Irregular Oval Imitation Pearl Stud", beauty, 2, null, 5213, 3, "pearl-stud-earrings",
                     "earrings,pearl,gold", "Stud earrings with oval imitation pearls."),

                
                Make("Wizard King Ring Spirit Statue", home, 68, 80, 422, 4, "wizard-statue",
                     "decor,statue,figure", "Black figure of a wizard king in a long cloak."),
                Make("Retro Starry Night Art Ring for Men", beauty, 31, 40, 2521, 5, "starry-night-ring",
                     "ring,jewelry,men", "Wide retro ring with a starry night pattern."),
                Make("Elegant Navy Blue Heart-Shaped Earrings", beauty, 2, 5, 5213, 3, "navy-heart-earrings",
                     "earrings,heart,blue", "Stud earrings with navy blue hearts."),
                Make("Luxury Glitter Full Of Zirconia Bracelet", beauty, 4, 10, 3214, 5, "zirconia-bracelet",
                     "bracelet,zirconia,silver", "Bracelet fully covered with glittering zirconia stones."),

                
                Make("Bohemian Couple's Waterproof Surf Bracelets", beauty, 123, null, 5315, 4, "surf-bracelets",
                     "bracelet,couple,surf", "Pair of waterproof woven bracelets in bohemian style."),
                Make("Stylish Retro Chocolate Brown Flap Bag", beauty, 53, null, 372, 4, "brown-flap-bag",
                     "bag,women,retro", "Chocolate brown flap bag with a gold-tone clasp."),
                Make("Gothic Spider Hair Clip", beauty, 62, null, 783, 3, "spider-hair-clip",
                     "hair clip,gothic,spider", "Silver-tone hair clip in the shape of a spider."),
                Make("Vintage Minimalist Unique Thorn Dragon Tail Ring", beauty, 721, null, 642, 5, "dragon-tail-ring",
                     "ring,jewelry,dragon", "Silver-tone ring in the shape of a dragon tail."),

                
                Make("Simple Style Couple Rings, Sun and Moon Engraved", beauty, 52, 59, 5213, 3, "sun-moon-rings",
                     "ring,couple,engraved", "Pair of open rings engraved with the sun and the moon."),
                Make("Hollow Knight Inspired Gamepad Holder for PS4", home, 124, null, 5213, 3, "gamepad-holder",
                     "gamepad,holder,decor", "Figure-shaped holder for a PS4 gamepad."),
                Make("Retro Gothic Anime Seductive Little Devil Bat Necklace", beauty, 2, 5, 5213, 3, "devil-bat-necklace",
                     "necklace,pendant,gothic", "Necklace with a little devil bat pendant."),
                Make("Pair Charming Floral Stud Earrings - Vibrant Multiple", beauty, 4, null, 3214, 5, "floral-stud-earrings",
                     "earrings,flower,white", "Stud earrings in the shape of white flowers."),

                // Top products
                Make("Energy Saving Spiral Light Bulb E27", home, 20, null, 9600, 5, "light-bulb",
                     "lamp,light,home", "Energy saving spiral light bulb with an E27 base."),
                Make("Soft Quilted Grey Blanket", home, 20, null, 9500, 5, "blanket",
                     "blanket,home,bedroom", "Warm quilted blanket in grey colour."),
                Make("Glass Electric Kettle 1.7 L", kitchen, 20, null, 9400, 5, "kettle",
                     "kettle,kitchen,glass", "Electric kettle with a glass body and a steel lid."),
                Make("Mattifying Face Gel-Cream", beauty, 20, null, 9300, 5, "face-cream",
                     "cream,face,care", "Light gel-cream with a matte effect for daily care."),
                Make("Plush Teddy Bear Toy", children, 20, null, 9200, 5, "teddy-bear",
                     "toy,plush,bear", "Soft plush teddy bear with button eyes."),
                Make("Mesh Pen Holder with Markers Set", office, 20, null, 9100, 5, "pen-holder",
                     "office,pens,markers", "Metal mesh pen holder with a set of pens and markers.")
            };

            // Общие поля: артикул, продавец, дата.
            for (int i = 0; i < products.Count; i++)
            {
                products[i].Sku = "KLK-" + (i + 1).ToString("D4");
                products[i].SellerId = seller?.Id;
                products[i].CreatedAt = DateTime.UtcNow.AddMinutes(-i);
            }

            db.Products.AddRange(products);
            await db.SaveChangesAsync();
        }

        private static Product Make(string name, int categoryId, decimal price, decimal? oldPrice, int soldCount, double rating, string image, string tags, string description)
        {
            return new Product
            {
                Name = name,
                CategoryId = categoryId,
                Price = price,
                OldPrice = oldPrice,
                SoldCount = soldCount,
                Rating = rating,
                ImageUrl = "/img/products/" + image + ".png",
                Tags = tags,
                Description = description,
                Quantity = 50,
                Status = ProductStatus.Published
            };
        }
    }
}
