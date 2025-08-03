using Microsoft.AspNetCore.Mvc;
using Services.Services.CMS.Client;
using Services.Services.CMS.Service;
using SharedModels.Dtos.Shared;

namespace Web.Pages.Template.Components.Components.ServiceList
{
    public class ServiceListViewComponent : ViewComponent
    {
        private readonly IServiceService _service;

        public ServiceListViewComponent(IServiceService service)
        {
            this._service = service;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ServiceSelectDto> model = new();
            var res = await _service.List(1, 30, null, true, HttpContext.RequestAborted);
            if (res.IsSuccess)
            {
                model = res.Model;
            }

            return View("/Pages/Template/Components/Components/ServiceList/Index.cshtml", model);
        }
    }
}
