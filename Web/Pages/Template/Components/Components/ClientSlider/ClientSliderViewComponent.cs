using Microsoft.AspNetCore.Mvc;
using Services.Services.CMS.Client;
using Services.Services.CMS.Testimonial;
using SharedModels.Dtos.Shared;

namespace Web.Pages.Template.Components.Components.ClientSlider
{
    public class ClientSliderViewComponent:ViewComponent
    {

        private readonly IClientService _service;

        public ClientSliderViewComponent(IClientService service)
        {
            this._service = service;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ClientSelectDto> model = new();
            var res = await _service.List(1, 12, null, true, HttpContext.RequestAborted);
            if (res.IsSuccess)
            {
                model = res.Model;
            }

            return View("/Pages/Template/Components/Components/ClientSlider/Index.cshtml", model);
        }
    }
}
