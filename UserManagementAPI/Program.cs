var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseMiddleware<ErrorHandlingMiddleware>();       // 🔴 First
app.UseMiddleware<AuthenticationMiddleware>();      // 🟡 Second
app.UseMiddleware<LoggingMiddleware>();             // 🟢 Last


app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllers(); // 👈 This activates your controller endpoints

// Optional health check
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

app.Run();