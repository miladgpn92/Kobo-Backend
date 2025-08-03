using ResourceLibrary.Resources.ErrorMsg;
using ResourceLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedModels.Api;
using Entities;


namespace SharedModels.Dtos.Shared
{
    public class RestaurantMenuCategoryDto : BaseWithSeoDto<RestaurantMenuCategoryDto,  RestaurantMenuCategory>
    {

        [Display(Name = "Title", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        [MaxLength(250, ErrorMessageResourceName = "MaxLenMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Title { get; set; }


        [Display(Name = "زیر عنوان")]
        public string SubTitle { get; set; }


        [Display(Name = "Slug", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        [MaxLength(300, ErrorMessageResourceName = "MaxLenMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Slug { get; set; }


        [Display(Name = " توضیحات")]
        public string Description { get; set; }


        [Display(Name = " تصویر شاخص")]
        public string PicUrl { get; set; }



        [Display(Name = " اولویت")]
        public int Order { get; set; }
    }


    public class RestaurantMenuCategorySelectDto : BaseWithSeoDto<RestaurantMenuCategorySelectDto, RestaurantMenuCategory>
    {
        public string Title { get; set; }

        public string SubTitle { get; set; }

        public string Slug { get; set; }

        public string Description { get; set; }

        public string PicUrl { get; set; }

        public int Order { get; set; }

        public DateTime CreateDate { get; set; }
        public string ApplicationUserName { get; set; }
        public string ApplicationUserFamily { get; set; }

    }
}
