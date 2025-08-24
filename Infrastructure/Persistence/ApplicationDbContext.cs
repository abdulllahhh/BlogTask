using System;
using System.Collections.Generic;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Blog>()
                .HasMany(o => o.Posts)
                .WithOne(o => o.Blog)
                .HasForeignKey(o => o.BlogId)
                .OnDelete(DeleteBehavior.Cascade);   // keep cascade

            modelBuilder.Entity<Blog>()
                .HasOne(o => o.Author)
                .WithMany(o => o.Blogs)
                .HasForeignKey(o => o.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);  // prevent cycles

            modelBuilder.Entity<Author>()
                .HasMany(o => o.Posts)
                .WithOne(o => o.Author)
                .HasForeignKey(o => o.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);  // prevent cycles

            modelBuilder.Entity<Author>()
                .HasMany(o => o.comments)
                .WithOne(o => o.Author)
                .HasForeignKey(o => o.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);  // safe

            modelBuilder.Entity<Post>()
                .HasMany(p => p.Comments)
                .WithOne(c => c.Post)
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade);   // cascade makes sense


        }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Comment> Comments { get; set; }
    }
}
