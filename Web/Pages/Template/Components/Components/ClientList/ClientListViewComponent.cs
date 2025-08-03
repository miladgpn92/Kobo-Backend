using Microsoft.AspNetCore.Mvc;
using Services.Services.CMS.Client;
using SharedModels.Dtos.Shared;

namespace Web.Pages.Template.Components.Components.ClientList
{
    public class ClientListViewComponent:ViewComponent
    {
        private readonly IClientService _service;

        public ClientListViewComponent(IClientService service)
        {
            this._service = service;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ClientSelectDto> model = new();
            var res = await _service.List(1, 100, null, true, HttpContext.RequestAborted);
            if (res.IsSuccess)
            {
                model = res.Model;
            }

            return View("/Pages/Template/Components/Components/ClientList/Index.cshtml", model);
        }
    }
}
