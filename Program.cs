var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS – לאפשר קריאות מהלקוח שרץ על פורט 58757
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost58757", policy =>
        policy.WithOrigins("http://localhost:58757")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (true)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// להפעיל את ה-CORS לפני ה-HTTPS וה-Controllers
app.UseCors("AllowLocalhost58757");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
