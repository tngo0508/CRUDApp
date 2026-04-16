using CRUDApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.Http.HttpResults;
namespace CRUDApp.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
    }


public static class AuthorEndpoints
{
	public static void MapAuthorEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Author").WithTags(nameof(Author));

        group.MapGet("/", async (ApplicationDbContext db) =>
        {
            return await db.Authors.ToListAsync();
        })
        .WithName("GetAllAuthors");

        group.MapGet("/{authorid}", async Task<Results<Ok<Author>, NotFound>> (int authorid, ApplicationDbContext db) =>
        {
            return await db.Authors.AsNoTracking()
                .FirstOrDefaultAsync(model => model.AuthorId == authorid)
                is Author model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetAuthorById");

        group.MapPut("/{authorid}", async Task<Results<Ok, NotFound>> (int authorid, Author author, ApplicationDbContext db) =>
        {
            var affected = await db.Authors
                .Where(model => model.AuthorId == authorid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.AuthorId, author.AuthorId)
                  .SetProperty(m => m.Name, author.Name)
                  );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateAuthor");

        group.MapPost("/", async (Author author, ApplicationDbContext db) =>
        {
            db.Authors.Add(author);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Author/{author.AuthorId}",author);
        })
        .WithName("CreateAuthor");

        group.MapDelete("/{authorid}", async Task<Results<Ok, NotFound>> (int authorid, ApplicationDbContext db) =>
        {
            var affected = await db.Authors
                .Where(model => model.AuthorId == authorid)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteAuthor");
    }
}}
