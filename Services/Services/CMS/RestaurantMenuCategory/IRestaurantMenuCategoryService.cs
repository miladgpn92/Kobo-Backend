using Common;
using SharedModels.Dtos;
using SharedModels.Dtos.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.Services.CMS.RestaurantMenuCategory
{
    public interface IRestaurantMenuCategoryService
    {
        Task<ResponseModel<RestaurantMenuCategorySelectDto>> Get(string slug, CancellationToken cancellationToken);


       


        Task<ResponseModel<List<RestaurantMenuCategorySelectDto>>> List(int page, int pageSize, string query, bool? pin, CancellationToken cancellationToken);

    }
}
