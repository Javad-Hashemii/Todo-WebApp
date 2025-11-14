using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Core.UserAgg.Entities;

namespace TodoApp.Infra.Data.Db.SqlServer.Ef.EntitiesConfigs
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u=>u.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(u => u.LastName).IsRequired().HasMaxLength(50);
            builder.Property(u=>u.Username).IsRequired().HasMaxLength(50);
            builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(15);
            builder.Property(u=>u.Email).IsRequired().HasMaxLength(50);

            builder.HasMany(u=>u.TodoItems)
                .WithOne(t=>t.User)
                .HasForeignKey(u=>u.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new User { Id = 1, FirstName = "userf1", LastName = "1", Username = "user1", PhoneNumber = "09211677151", Password = "123" },
                new User { Id = 2, FirstName = "userf2", LastName = "2", Username = "user2", PhoneNumber = "09311677141", Password = "123" },
                new User { Id = 3, FirstName = "userf3", LastName = "3", Username = "user3", PhoneNumber = "09111677151", Password = "123" }

                );



        }
    }
}
