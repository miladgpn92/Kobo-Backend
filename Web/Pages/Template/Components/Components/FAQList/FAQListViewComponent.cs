using Microsoft.AspNetCore.Mvc;
using Services.Services.CMS.Faq;
using Services.Services.CMS.Testimonial;
using SharedModels.Dtos.Shared;

namespace Web.Pages.Template.Components.Components.FAQList
{
    public class FAQListViewComponent:ViewComponent
    {
        private readonly IFaqService _service;

        public FAQListViewComponent(IFaqService service)
        {
            this._service = service;
        }
        public async Task<IViewComponentResult> InvokeAsync()

        {


            List<FaqSelectDto> model = new();
            var res = await _service.List(1, 12, null, true, HttpContext.RequestAborted);
            if (res.IsSuccess)
            {
                model = res.Model;
            }

            return View("/Pages/Template/Components/Components/FAQList/Index.cshtml", model);
        }
    }
}
