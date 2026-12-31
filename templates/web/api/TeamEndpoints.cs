using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Vela.Admin.Data;

internal static class TeamEndpoints
{
    internal static void MapTeam(this WebApplication app)
    {
        var team = app.MapGroup("/api/team").RequireAuthorization();
        team.MapGet("", (HttpContext context, IMemoryCache cache, IAntiforgery antiforgery) =>
            Snapshot(context, DemoWorkspace.Open(cache, context.User), antiforgery));

        var edits = team.MapGroup("").RequireAuthorization(policy => policy.RequireRole(Team.Admin));
        edits.AddEndpointFilter(async (invocation, next) =>
        {
            var context = invocation.HttpContext;
            var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
            if (!await antiforgery.IsRequestValidAsync(context)) return Results.BadRequest();
            return await next(invocation);
        });

        edits.MapPost("/save", async (HttpContext context, IMemoryCache cache, IAntiforgery antiforgery, EditMember edit) =>
        {
            if (edit.Draft is null) return Results.BadRequest();
            var store = DemoWorkspace.Open(cache, context.User);
            var error = await store.SaveAsync(edit.Id, edit.Draft);
            return Snapshot(context, store, antiforgery, error);
        });
        edits.MapPost("/remove", async (HttpContext context, IMemoryCache cache, IAntiforgery antiforgery, [FromBody] int id) =>
        {
            var store = DemoWorkspace.Open(cache, context.User);
            await store.RemoveAsync(id);
            return Snapshot(context, store, antiforgery);
        });
        edits.MapPost("/settings", async (HttpContext context, IMemoryCache cache, IAntiforgery antiforgery, Preferences options) =>
        {
            if (!Validator.TryValidateObject(options, new(options), null, true) || !Team.Roles.Contains(options.DefaultRole))
                return Results.BadRequest();
            var store = DemoWorkspace.Open(cache, context.User);
            await store.ConfigureAsync(options);
            return Snapshot(context, store, antiforgery);
        });
    }

    private static IResult Snapshot(HttpContext context, Team store, IAntiforgery antiforgery, string? error = null)
    {
        var token = antiforgery.GetAndStoreTokens(context).RequestToken!;
        return Results.Ok(new TeamResponse(TeamSnapshot.From(store), token, error));
    }
}
