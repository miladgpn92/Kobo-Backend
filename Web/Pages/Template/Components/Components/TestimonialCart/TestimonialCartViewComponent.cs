using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Web.Pages.Template.Components.ViewComponents
{
    public class TestimonialCartViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke(string? Name, string? Desc , string? Pic , string? Company)

        {
            TestimonialCartVCModel model = new TestimonialCartVCModel()
            {
                Name = Name,
                Desc = Desc,
                Pic = Pic ,
                Company = Company
            };
            return View("/Pages/Template/Components/Components/TestimonialCart/Index.cshtml", model);
        }
    }
}
public class TestimonialCartVCModel
{
    public TestimonialCartVCModel()
    {
    }
    public string? Name { get; set; }
    public string? Desc { get; set; }

    public string? Pic { get; set; }

    public string? Company { get; set; }


}