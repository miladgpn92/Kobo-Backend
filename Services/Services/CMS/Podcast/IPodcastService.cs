using Common;
using SharedModels.Dtos.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.Services.CMS.Podcast
{
    public interface IPodcastService
    {
        Task<ResponseModel<PodcastSelectDto>> Get(string slug, CancellationToken cancellationToken);

        Task<ResponseModel<List<PodcastSelectDto>>> List(int page, int pageSize, string query, bool? pin, CancellationToken cancellationToken);
    }
}
