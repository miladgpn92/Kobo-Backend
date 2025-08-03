using Entities;
using ResourceLibrary;
using ResourceLibrary.Resources.ErrorMsg;
using SharedModels.Api;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedModels.Dtos.Shared
{
    public class ServiceDto : BaseWithSeoDto<ServiceDto, Service>
    {
        public ServiceDto()
        {
            IsPin = false;
        }
        [Display(Name = "Title", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        [MaxLength(200, ErrorMessageResourceName = "MaxLenMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Title { get; set; }

        [Display(Name = "Description", ResourceType = typeof(MainRes))]
        public string Description { get; set; }

        [Display(Name = "ThumbPicUrl", ResourceType = typeof(MainRes))]
        public string ThumbPicUrl { get; set; }

        [Display(Name = "Order", ResourceType = typeof(MainRes))]
        public int Order { get; set; }


        [Display(Name = "Slug", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Slug { get; set; }

        [Display(Name = "ShortDesc", ResourceType = typeof(MainRes))]
        public string ShortDesc { get; set; }

        [Display(Name = "IsPin", ResourceType = typeof(MainRes))]
        public bool IsPin { get; set; }

        [Display(Name = "IconPicLight", ResourceType = typeof(MainRes))]
        public string IconPicLightUrl { get; set; }

        [Display(Name = "IconPicDark", ResourceType = typeof(MainRes))]
        public string IconPicDarkUrl { get; set; }

        [Display(Name = "PublishDate", ResourceType = typeof(MainRes))]
        public DateTime? PublishDate { get; set; }


    }

    public class ServiceSelectDto : BaseWithSeoDto<ServiceSelectDto, Service>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ThumbPicUrl { get; set; }
        public int Order { get; set; }
        public string Slug { get; set; }
        public string ShortDesc { get; set; }
        public string IconPicLightUrl { get; set; }

        public string IconPicDarkUrl { get; set; }
        public bool IsPin { get; set; }


        public string ApplicationUserName { get; set; }
        public string ApplicationUserFamily { get; set; }
        public DateTime? PublishDate { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
