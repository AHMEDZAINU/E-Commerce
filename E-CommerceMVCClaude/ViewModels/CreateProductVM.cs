using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_CommerceMVCClaude.ViewModels
{
    public class CreateProductVM
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; }
        public Guid CategoryId { get; set; }

        // عشان نملي الـ Dropdown بالـ Categories
        public IEnumerable<SelectListItem> Categories { get; set; }

    }
}
