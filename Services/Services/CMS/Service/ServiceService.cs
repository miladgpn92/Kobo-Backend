using AutoMapper;
using AutoMapper.QueryableExtensions;
using Common;
using Common.Utilities;
using DariaCMS.Common;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using SharedModels.Dtos;
using SharedModels.Dtos.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Services.Services.CMS.Service
{
    public class ServiceService : IScopedDependency, IServiceService
    {

        private readonly IRepository<Entities.Service> _serviceRepository;
        private readonly IMapper _mapper;

        public ServiceService(IRepository<Entities.Service> serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<ServiceSelectDto>> Get(string slug, CancellationToken cancellationToken)
        {
            var data = await _serviceRepository.TableNoTracking
             .Where(a => a.Slug == slug)
             .ProjectTo<ServiceSelectDto>(_mapper.ConfigurationProvider)
             .FirstOrDefaultAsync(cancellationToken);

            if (data.PublishDate != null && data.PublishDate > DateTime.Now)
            {
                data = null;
            }


            return data == null
                ? new ResponseModel<ServiceSelectDto>(false, null, "Data not found.")
                : new ResponseModel<ServiceSelectDto>(true, data);
        }

        public async Task<ResponseModel<List<ServiceSelectDto>>> List(int page, int pageSize, string query, bool? pin, CancellationToken cancellationToken)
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
            var mainQuery = _serviceRepository.TableNoTracking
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
                .ProjectTo<ServiceSelectDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return new ResponseModel<List<ServiceSelectDto>>(true, datas);
        }
    }
}
