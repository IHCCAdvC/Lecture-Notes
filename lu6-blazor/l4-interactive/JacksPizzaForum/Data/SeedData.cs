using JacksPizzaForum.Model;
using Microsoft.EntityFrameworkCore;

namespace JacksPizzaForum.Data;

public abstract class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        //TODO move this to JSON file with better seeding data. Like funny posts
        using var context = new ForumContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<ForumContext>>());
        
        if (context.Forums.Any() || context.Posts.Any() )
        {
            return;
        }

        var forums = new List<Forum>
        {
            new()
            {
                Name = "Pizza Reviews",
                Description = "Share your pizza reviews!",
                Posts =
                [
                    new Post
                    {
                        Title = "Best Pepperoni Ever!",
                        Body = "Just had the pepperoni pizza and it's amazing! Perfect crispy crust.",
                        CreatedDate = DateTime.Now.AddDays(-3),
                        PosterName = "PizzaLover23",
                        ImageUrl = "/images/pizza1.jpg"
                    },

                    new Post
                    {
                        Title = "Great Value!",
                        Body = "Large pizza for $15 is unbeatable!",
                        CreatedDate = DateTime.Now.AddDays(-2),
                        PosterName = "DealHunter99",
                        ImageUrl = "/images/pizza2.jpg"
                    }
                ]
            },
            new()
            {
                Name = "Specialty Suggestions",
                Description = "Share your favorite specialty pizzas!",
                Posts =
                [
                    new Post
                    {
                        Title = "Meat Lover's Masterpiece",
                        Body = "The meat lover's pizza is loaded!",
                        CreatedDate = DateTime.Now.AddDays(-1),
                        PosterName = "MeatMaster",
                        ImageUrl = "/images/pizza3.jpg"
                    }
                ]
            },
            new()
            {
                Name = "Delivery Experiences",
                Description = "Share your delivery stories!",
                Posts =
                [
                    new Post
                    {
                        Title = "Quick Delivery!",
                        Body = "Got my pizza in 20 minutes!",
                        CreatedDate = DateTime.Now,
                        PosterName = "HappyCustomer",
                        ImageUrl = "/images/pizza4.jpg"
                    }
                ]
            },
            new()
            {
                Name = "Pizza Making Tips",
                Description = "Share your pizza making secrets!"
            }
        };

        //TODO do i need this?
        foreach (var forum in forums)
        {
            context.Entry(forum).State = EntityState.Added;
            foreach (var post in forum.Posts)
            {
                post.ForumId = forum.Id;
                context.Entry(post).State = EntityState.Added;
            }
        }

        context.SaveChangesAsync();
    }
}