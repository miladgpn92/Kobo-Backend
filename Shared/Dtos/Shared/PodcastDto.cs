using Entities;
using ResourceLibrary.Resources.ErrorMsg;
using ResourceLibrary;
using SharedModels.Api;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedModels.Dtos.Shared
{
    public class PodcastDto : BaseWithSeoDto<PodcastDto, Podcast>
    {
        public PodcastDto()
        {
            IsPin = false;
        }

        [Display(Name = "ThumbPicUrl", ResourceType = typeof(MainRes))]
        public string ThumbPicUrl { get; set; }

        [Display(Name = "Title", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        [MaxLength(200, ErrorMessageResourceName = "MaxLenMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Title { get; set; }

        [Display(Name = "Description", ResourceType = typeof(MainRes))]
        public string Description { get; set; }

        [Display(Name = "فایل پادکست")]
        public string GalleryFilesUrl { get; set; }

        [Display(Name = "Slug", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Slug { get; set; }

        [Display(Name = "IsPin", ResourceType = typeof(MainRes))]
        public bool IsPin { get; set; }

        [Display(Name = "PublishDate", ResourceType = typeof(MainRes))]
        public DateTime PublishDate { get; set; }
    }

    public class PodcastSelectDto : BaseWithSeoDto<PodcastSelectDto, Podcast>
    {
        public string ThumbPicUrl { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string GalleryFilesUrl { get; set; }
        public string Slug { get; set; }
        public bool IsPin { get; set; }
        public DateTime? PublishDate { get; set; }
        public DateTime CreateDate { get; set; }

        public string ApplicationUserName { get; set; }
        public string ApplicationUserFamily { get; set; }
    }
}
