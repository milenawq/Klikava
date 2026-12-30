namespace Klikava.ViewModels
{
    public class ProductPageViewModel
    {
        public List<ProductCardViewModel> Items { get; set; } = new();
        public int Page { get; set; }
        public bool HasMore { get; set; }
    }
}
