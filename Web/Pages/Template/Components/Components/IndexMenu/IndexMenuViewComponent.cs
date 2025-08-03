using Data.Repositories;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedModels.Dtos;

namespace Web.Pages.Template.Components.Components.IndexMenu
{
    public class IndexMenuViewComponent:ViewComponent
    {
        private readonly IRepository<RestaurantMenuCategory> _repositoryMenuCategory;

        public IndexMenuViewComponent(IRepository<RestaurantMenuCategory> RepositoryMenuCategory)
        {
            _repositoryMenuCategory = RepositoryMenuCategory;
        }

        public async Task<IViewComponentResult> InvokeAsync()

        {
          var model= await _repositoryMenuCategory.TableNoTracking.Include(a=> a.RestaurantMenus).ToListAsync();
 
            return View("/Pages/Template/Components/Components/IndexMenu/Index.cshtml", model);
        }
    }
}
