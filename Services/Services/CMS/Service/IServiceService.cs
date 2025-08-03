using Common;
using SharedModels.Dtos;
using SharedModels.Dtos.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.Services.CMS.Service
{
    public interface IServiceService
    {
        Task<ResponseModel<ServiceSelectDto>> Get(string slug, CancellationToken cancellationToken);

        Task<ResponseModel<List<ServiceSelectDto>>> List(int page, int pageSize, string query, bool? pin, CancellationToken cancellationToken);
    }
}
