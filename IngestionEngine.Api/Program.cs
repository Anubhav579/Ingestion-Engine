using IngestionEngine.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services
var uploadPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "uploads");
uploadPath = Path.GetFullPath(uploadPath); // Convert to absolute path
builder.Services.AddSingleton<IFileStorage>(new LocalFileStorage(uploadPath));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "IngestionEngine API V1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
