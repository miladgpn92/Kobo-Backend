using Data.Repositories;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SharedModels.Dtos;

namespace Web.Pages
{
    public class MenuModel : PageModel
    {
        private readonly IRepository<RestaurantMenuCategory> _menuCategoryRepository;

        public MenuModel(IRepository<RestaurantMenuCategory> MenuCategoryRepository)
        {
            _menuCategoryRepository = MenuCategoryRepository;
        }


        [BindProperty]
        public List<RestaurantMenuCategory> Items { get; set; } = new();

        public void OnGet()
        {
            SEODto PageSeo = new SEODto()
            {
                SEOTitle = "منوی دیژون",
                SEODesc = "منوی دیژون",
            };

            ViewData["Seo"] = PageSeo;
            Items  = _menuCategoryRepository.TableNoTracking.Include(a=> a.RestaurantMenus).ToList();

        }
    }
}
