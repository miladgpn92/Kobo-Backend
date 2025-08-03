using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Client : BaseEntity
    {
        public string PicUrlLight { get; set; }

        public string PicUrlDark { get; set; }

        public string Title { get; set; }

        public bool IsPin { get; set; }

        public string Link { get; set; }
    }

    public class ClientConfig : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.Property(a => a.CreatorIP).HasMaxLength(15);
            builder.HasOne(m => m.ApplicationUser).WithMany().HasForeignKey(m => m.CreatorUserId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
