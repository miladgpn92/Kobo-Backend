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

namespace Services.Services.CMS.RestaurantMenuCategory
{
    public class RestaurantMenuCategoryService : IRestaurantMenuCategoryService , IScopedDependency
    {
        private readonly IRepository<Entities.RestaurantMenuCategory> _Repository;
        private readonly IMapper _mapper;

        public RestaurantMenuCategoryService(IRepository<Entities.RestaurantMenuCategory> Repository, IMapper mapper)
        {
            _Repository = Repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<RestaurantMenuCategorySelectDto>> Get(string slug, CancellationToken cancellationToken)
        {
            var resCat = await _Repository.TableNoTracking
               .Where(a => a.Slug == slug)
               .ProjectTo<RestaurantMenuCategorySelectDto>(_mapper.ConfigurationProvider)
               .FirstOrDefaultAsync(cancellationToken);
          

            return resCat == null
                ? new ResponseModel<RestaurantMenuCategorySelectDto>(false, null, " not found.")
                : new ResponseModel<RestaurantMenuCategorySelectDto>(true, resCat); throw new NotImplementedException();
        }

        public async Task<ResponseModel<List<RestaurantMenuCategorySelectDto>>> List(int page, int pageSize, string query, bool? pin, CancellationToken cancellationToken)
        {
            // Validate pagination info
            var validatedPageInfo = PaginationValidation.Validate(page, pageSize);

            // Create a Pageres instance
            var paginationInfo = new Pageres
            {
                PageNumber = validatedPageInfo.Page,
                PageSize = validatedPageInfo.PageSize
            };

            // Query articles
            var articlesQuery = _Repository.TableNoTracking
                .Where(a => a.CmsLanguage == CmsEx.GetCurrentLanguage() &&
               (a.PublishDate == null || a.PublishDate < DateTime.Now));

            // Order
            if (pin != null)
            {
                articlesQuery = articlesQuery.OrderByDescending(a => a.Order)
                .ThenByDescending(a => a.Id);
            }
            else
            {
                articlesQuery = articlesQuery.OrderByDescending(a => a.Id);
            }

            // Search

            if (!string.IsNullOrWhiteSpace(query))
            {
                articlesQuery = articlesQuery.Where(a => EF.Functions.Like(a.Title, $"%{query}%"));
            }

            // Paginate, project, and retrieve the results
            var articles = await articlesQuery
                .Paginate(paginationInfo)
                .ProjectTo<RestaurantMenuCategorySelectDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return new ResponseModel<List<RestaurantMenuCategorySelectDto>>(true, articles);
        }

    }
}
