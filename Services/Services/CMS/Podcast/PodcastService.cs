using AutoMapper;
using AutoMapper.QueryableExtensions;
using Common;
using Common.Utilities;
using DariaCMS.Common;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SharedModels.Dtos.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.Services.CMS.Podcast
{
    public class PodcastService : IScopedDependency, IPodcastService
    {

        private readonly IRepository<Entities.Podcast> _mainRepository;
        private readonly IMapper _mapper;

        public PodcastService(IRepository<Entities.Podcast> mainRepository, IMapper mapper)
        {
            _mainRepository = mainRepository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<PodcastSelectDto>> Get(string slug, CancellationToken cancellationToken)
        {
            var data = await _mainRepository.TableNoTracking
            .Where(a => a.Slug == slug)
            .ProjectTo<PodcastSelectDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);

            if (data.PublishDate != null && data.PublishDate > DateTime.Now)
            {
                data = null;
            }


            return data == null
                ? new ResponseModel<PodcastSelectDto>(false, null, "Data not found.")
                : new ResponseModel<PodcastSelectDto>(true, data);
        }

        public async Task<ResponseModel<List<PodcastSelectDto>>> List(int page, int pageSize, string query, bool? pin, CancellationToken cancellationToken)
        {
            // Validate pagination info
            var validatedPageInfo = PaginationValidation.Validate(page, pageSize);

            // Create a Pageres instance
            var paginationInfo = new Pageres
            {
                PageNumber = validatedPageInfo.Page,
                PageSize = validatedPageInfo.PageSize
            };

            // Query
            var mainQuery = _mainRepository.TableNoTracking
                .Where(a => a.CmsLanguage == CmsEx.GetCurrentLanguage());


            // Order
            if (pin != null)
            {
                mainQuery = mainQuery.OrderByDescending(a => a.IsPin)
                .ThenByDescending(a => a.Id);
            }
            else
            {
                mainQuery = mainQuery.OrderByDescending(a => a.Id);
            }

            // Search


            if (!string.IsNullOrWhiteSpace(query))
            {
                mainQuery = mainQuery.Where(a => EF.Functions.Like(a.Title, $"%{query}%"));
            }

            // Paginate, project, and retrieve the results
            var datas = await mainQuery
                .Paginate(paginationInfo)
                .ProjectTo<PodcastSelectDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return new ResponseModel<List<PodcastSelectDto>>(true, datas);
        }
    }
}
