using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Service:BaseWithSeoEntity
    {
        public Service()
        {
            Order = 0;
        }
        public string Title { get; set; }
        public string ShortDesc { get; set; }
        public string Description { get; set; }
        public string ThumbPicUrl { get; set; }

        public string IconPicLightUrl { get; set; }
        public string IconPicDarkUrl { get; set; }

        public int Order { get; set; }

        public bool IsPin { get; set; }

        public string Slug { get; set; }
    
      
    }

    public class ServiceConfig : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.Property(a => a.CreatorIP).HasMaxLength(45);
      
            builder.HasIndex(a => a.Slug).IsUnique();
            builder.Property(a => a.Slug).HasMaxLength(200).IsRequired();
            builder.HasOne(m => m.ApplicationUser).WithMany().HasForeignKey(m => m.CreatorUserId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
