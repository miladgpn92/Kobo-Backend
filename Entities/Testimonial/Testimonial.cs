using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Testimonial : BaseEntity
    {
        public string FullName { get; set; }
        public string Description { get; set; }

        public string Company { get; set; }

        public string PicUrl { get; set; }

        public bool IsPin { get; set; }
    }

    public class TestimonialConfig : IEntityTypeConfiguration<Testimonial>
    {
        public void Configure(EntityTypeBuilder<Testimonial> builder)
        {
            builder.Property(a => a.CreatorIP).HasMaxLength(45);
            builder.HasOne(m => m.ApplicationUser).WithMany().HasForeignKey(m => m.CreatorUserId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
