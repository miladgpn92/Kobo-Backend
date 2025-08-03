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
    public class TestimonialDto : BaseDto<TestimonialDto , Testimonial>
    {
        public TestimonialDto()
        {
            IsPin = false;
        }

        [Display(Name = "FullName", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        [MaxLength(200, ErrorMessageResourceName = "MaxLenMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string FullName { get; set; }


        [Display(Name = "Description", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Description { get; set; }

        [Display(Name = "PicUrl", ResourceType = typeof(MainRes))]
        public string PicUrl { get; set; }

        [Display(Name = "IsPin", ResourceType = typeof(MainRes))]
        public bool IsPin { get; set; }

        [Display(Name = "Company", ResourceType = typeof(MainRes))]
        public string Company { get; set; }

    }

    public class TestimonialSelectDto : BaseDto<TestimonialSelectDto, Testimonial>
    {
        public string FullName { get; set; }
        public string Description { get; set; }
        public string PicUrl { get; set; }
        public bool IsPin { get; set; }
        public DateTime CreateDate { get; set; }

        public string Company { get; set; }
        public string ApplicationUserName { get; set; }
        public string ApplicationUserFamily { get; set; }

    }
}
