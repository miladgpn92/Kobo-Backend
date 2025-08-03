using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class RestaurantMenu : BaseWithSeoEntity
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Price { get; set; }

        public string PicUrl { get; set; }

        public string Slug { get; set; }

        public int Order { get; set; }

        public int? RestaurantMenuCategoryId { get; set; }
        public RestaurantMenuCategory RestaurantMenuCategory { get; set; }

    }


    public class RestaurantMenuConfiguration : IEntityTypeConfiguration<RestaurantMenu>
    {
        public void Configure(EntityTypeBuilder<RestaurantMenu> builder)
        {
            builder.Property(a => a.Title).HasMaxLength(150);
            builder.Property(a => a.CreatorIP).HasMaxLength(45);
            builder.Property(a => a.SeoTitle).HasMaxLength(150);
            builder.HasIndex(a => a.Slug).IsUnique();
            builder.Property(a => a.Slug).HasMaxLength(150);
            builder.HasOne(m => m.ApplicationUser).WithMany().HasForeignKey(m => m.CreatorUserId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(m => m.RestaurantMenuCategory).WithMany(m => m.RestaurantMenus).HasForeignKey(m => m.RestaurantMenuCategoryId).OnDelete(DeleteBehavior.SetNull);

        }
    }
}
