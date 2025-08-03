using Microsoft.AspNetCore.Mvc;
using Services.Services.CMS.Testimonial;
using SharedModels.Dtos.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Web.Pages.Template.Components.ViewComponents
{
    public class TestimonialListViewComponent : ViewComponent
    {
        private readonly ITestimonialService _service;

        public TestimonialListViewComponent(ITestimonialService service)
        {
            this._service = service;
        }
        public async Task<IViewComponentResult> InvokeAsync(int Style = 0)

        {


            List<TestimonialSelectDto> model = new();
            var res = await _service.List(1, 12, null,true, HttpContext.RequestAborted);
            if (res.IsSuccess)
            {
                model = res.Model;
            }

            TestimonialVCModel testimonialVCModel = new TestimonialVCModel()
            {
                Style= Style,
                Items = model
            };


            return View("/Pages/Template/Components/Components/TestimonialList/Index.cshtml", testimonialVCModel);
        }

    }

    public class TestimonialVCModel
    {
        public int Style { get; set; } = 0;

        public List<TestimonialSelectDto> Items { get; set; } = new();
    }
}
 