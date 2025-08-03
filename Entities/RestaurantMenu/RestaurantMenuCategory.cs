using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class RestaurantMenuCategory : BaseWithSeoEntity
    {

        public string Title { get; set; }

        public string SubTitle { get; set; }

        public string Slug { get; set; }

        public string Description { get; set; }

        public string PicUrl { get; set; }

        public int Order { get; set; }

        public virtual ICollection<RestaurantMenu> RestaurantMenus { get; set; }

    }

    public class RestaurantMenuCategoryConfiguration : IEntityTypeConfiguration<RestaurantMenuCategory>
    {
        public void Configure(EntityTypeBuilder<RestaurantMenuCategory> builder)
        {
            builder.Property(a => a.Title).HasMaxLength(150);
            builder.Property(a => a.CreatorIP).HasMaxLength(45);
            builder.Property(a => a.SeoTitle).HasMaxLength(150);
            builder.HasIndex(a => a.Slug).IsUnique();
            builder.Property(a => a.Slug).HasMaxLength(150);
            builder.HasOne(m => m.ApplicationUser).WithMany().HasForeignKey(m => m.CreatorUserId).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
