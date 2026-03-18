using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Price = 7.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Price = 9.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Price = 3.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Wall-E",
                    ReleaseDate = DateTime.Parse("2008-6-27"),
                    Genre = "Sci-Fi",
                    Price = 8.99M,
                    Rating = "G"
                },
                new Movie
                {
                    Title = "A Bugs Life",
                    ReleaseDate = DateTime.Parse("1998-11-14"),
                    Genre = "Kids",
                    Price = 3.99M,
                    Rating = "G"
                },
                new Movie
                {
                    Title = "Captain America: Civil War",
                    ReleaseDate = DateTime.Parse("2016-5-6"),
                    Genre = "Action",
                    Price = 14.99M,
                    Rating = "PG13"
                }
            );
            context.SaveChanges();
        }
    }
}