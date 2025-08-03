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
    public class ClientDto :BaseDto<ClientDto , Client>
    {
        public ClientDto()
        {
            IsPin = false;
        }
        [Display(Name = "Title", ResourceType = typeof(MainRes))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "RequierdMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        [MaxLength(200, ErrorMessageResourceName = "MaxLenMsg", ErrorMessageResourceType = typeof(ErrorMsg))]
        public string Title { get; set; }

        [Display(Name = "PicUrlLight", ResourceType = typeof(MainRes))]
        public string PicUrlLight { get; set; }

        [Display(Name = "PicUrlDark", ResourceType = typeof(MainRes))]
        public string PicUrlDark { get; set; }


        [Display(Name = "IsPin", ResourceType = typeof(MainRes))]
        public bool IsPin { get; set; }

        [Display(Name = "Link", ResourceType = typeof(MainRes))]

        public string Link { get; set; }
    }

    public class ClientSelectDto : BaseDto<ClientSelectDto, Client>
    {
        public string PicUrlLight { get; set; }

        public string PicUrlDark { get; set; }

        public string Title { get; set; }

        public bool IsPin { get; set; }

        public string Link { get; set; }

        public DateTime? CreateDate { get; set; }

        public string ApplicationUserName { get; set; }
        public string ApplicationUserFamily { get; set; }
    }
}
