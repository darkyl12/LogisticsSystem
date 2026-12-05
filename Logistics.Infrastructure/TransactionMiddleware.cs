using Logistics.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

public class TransactionMiddleware
{
    private readonly RequestDelegate _next;

    public TransactionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    // Inject your AppDbContext directly into InvokeAsync (since DbContext is Scoped)
    public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
    {
        // Optimization: Skip transactions for read-only HTTP methods
        if (HttpMethods.IsGet(context.Request.Method) ||
            HttpMethods.IsHead(context.Request.Method) ||
            HttpMethods.IsOptions(context.Request.Method))
        {
            await _next(context);
            return;
        }

        // Start a database transaction
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            // Execute the rest of the pipeline (Controllers, Services, Repositories)
            await _next(context);

            // Optional: Rollback if a controller returned a 4xx/5xx error status without throwing an exception
            if (context.Response.StatusCode >= 400)
            {
                await transaction.RollbackAsync();
                return;
            }

            // Everything succeeded — commit all changes to the database
            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            // An unhandled exception occurred — undo all database changes
            await transaction.RollbackAsync();
            throw; // Re-throw so your global exception handler can return a proper 500 response
        }
    }
}