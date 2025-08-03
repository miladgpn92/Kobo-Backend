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
    public class RestaurantMenuDto : BaseWithSeoDto<RestaurantMenuDto, RestaurantMenu>
    {

        [Display(Name = "Title", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        [MaxLength(200, ErrorMessageResourceName = "MaxLenMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Title { get; set; }

        [Display(Name = "Description", ResourceType = typeof(MainRes))]
        public string Description { get; set; }


        [Display(Name = "قیمت")]
        public string Price { get; set; }


        [Display(Name = "PicUrl", ResourceType = typeof(MainRes))]
        public string PicUrl { get; set; }

        [Display(Name = "Slug", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Slug { get; set; }

        [Display(Name = "اولویت")]
        public int Order { get; set; }

 


        [Display(Name = "دسته بندی")]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public int? RestaurantMenuCategoryId { get; set; }


        [Display(Name = "دسته بندی")]
        public string RestaurantMenuCategoryTitle { get; set; }



    }

    public class RestaurantMenuSelectDto : BaseWithSeoDto<RestaurantMenuSelectDto, RestaurantMenu>
    {
        public string Title { get; set; }
 

        public string Description { get; set; }

        public string Price { get; set; }

        public string PicUrl { get; set; }

        public string Slug { get; set; }

        public int Order { get; set; }
        public DateTime CreateDate { get; set; }
        public string RestaurantMenuCategoryTitle { get; set; }
        public string RestaurantMenuCategorySlug { get; set; }
        public int RestaurantMenuCategoryId { get; set; }
       

        public string ApplicationUserName { get; set; }
        public string ApplicationUserFamily { get; set; }
    }
}
