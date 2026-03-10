using Microsoft.EntityFrameworkCore;
using TerminalDictionary.Data;
using TerminalDictionary.Services;

var builder = Host.CreateApplicationBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<DellinDictionaryDbContext>(opts =>
    opts.UseNpgsql(connectionString));

builder.Services.AddHostedService<TerminalImportService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DellinDictionaryDbContext>();
    db.Database.Migrate();
}

app.Run();
