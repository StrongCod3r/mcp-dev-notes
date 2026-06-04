using ModelContextProtocol.Server;
using NotesBackend.Mcp;
using NotesBackend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<INoteRepository, FileNoteRepository>();

builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services
    .AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<NoteMcpTools>()
    .WithResources<NoteMcpResources>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=WebNotes}/{action=Index}/{id?}");
app.MapMcp("/mcp");

app.Run();
