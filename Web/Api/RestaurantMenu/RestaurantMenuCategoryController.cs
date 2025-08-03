using AutoMapper;
using Common.Consts;
using Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Services.CMS;
using Shared.Api;
using SharedModels.Dtos;
using SharedModels.Dtos.Shared;

namespace Web.Api.RestaurantMenu
{

    [ApiVersion("1")]
    [Authorize(Roles = RoleConsts.Admin)]
    public class RestaurantMenuCategoryController : SEOCrudController<RestaurantMenuCategoryDto, RestaurantMenuCategorySelectDto, Entities.RestaurantMenuCategory>
    {

        private readonly ISlugService<Entities.RestaurantMenuCategory> _slugService;

        public RestaurantMenuCategoryController(IRepository<Entities.RestaurantMenuCategory> repository, IMapper mapper, ISlugService<Entities.RestaurantMenuCategory> slugService) : base(repository, mapper)
        {

            _slugService = slugService;
        }


        public override Task<ApiResult<RestaurantMenuCategorySelectDto>> Create(RestaurantMenuCategoryDto dto, CancellationToken cancellationToken)
        {

            ////Check Slug
            dto.Slug = _slugService.CheckSlug(dto.Slug, cancellationToken);
            return base.Create(dto, cancellationToken);
        }
    }
}
