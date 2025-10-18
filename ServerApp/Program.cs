using Microsoft.Extensions.Caching.Memory;

// Create a WebApplication builder instance
var builder = WebApplication.CreateBuilder(args);

// Add CORS services to allow cross-origin requests from the Blazor client
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowBlazorClient",
        policy =>
        {
            policy
                //.WithOrigins("http://localhost:5257") // Blazor client URL (uncomment for production)
                .AllowAnyOrigin() // Allow any origin (for development purposes only)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    );
});
builder.Services.AddMemoryCache();

// Build the WebApplication
var app = builder.Build();

// Enable the CORS policy defined above
app.UseCors("AllowBlazorClient");

// Define a GET endpoint that returns a list of products as JSON
app.MapGet(
    "/api/productlist",
    static (IMemoryCache cache) =>
    {
        const string cacheKey = "productList";

        // Try to get the cached product list
        if (!cache.TryGetValue(cacheKey, out object? productList))
        {
            // If not cached, create the product list
            productList = new[]
            {
                new
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 1200.50,
                    Stock = 25,
                    Category = new { Id = 101, Name = "Electronics" },
                },
                new
                {
                    Id = 2,
                    Name = "Headphones",
                    Price = 50.00,
                    Stock = 100,
                    Category = new { Id = 102, Name = "Accessories" },
                },
            };

            // Set cache options
            var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(
                TimeSpan.FromMinutes(10)
            ); // Adjust as needed

            // Save data in cache
            cache.Set(cacheKey, productList, cacheEntryOptions);
        }

        return Results.Json(productList);
    }
);

// Start the application
app.Run();
