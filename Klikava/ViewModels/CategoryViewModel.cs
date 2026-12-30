namespace Klikava.ViewModels
{
    // Категория для меню, вкладок Top products и страницы каталога.
    // Children — подкатегории.
    public class CategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int? ParentCategoryId { get; set; }
        public List<CategoryViewModel> Children { get; set; } = new();
    }
}
