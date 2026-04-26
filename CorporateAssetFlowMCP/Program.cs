using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using CorporateAssetFlowMCP.MCP.Tools;
using ModelContextProtocol.Server;

var builder = WebApplication.CreateBuilder(args);

// =========================
// 🔵 DIAGNOSTICS (KEEP AS IS)
// =========================

AppDomain.CurrentDomain.UnhandledException += (s, e) =>
{
    try
    {
        var ex = e.ExceptionObject as Exception;
        File.AppendAllText(Path.Combine(Path.GetTempPath(), "MCP-diagnostics.log"),
            $"UnhandledException [{DateTime.UtcNow:O}]: {ex}\n");
    }
    catch { }
};

AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
{
    try
    {
        File.AppendAllText(Path.Combine(Path.GetTempPath(), "MCP-diagnostics.log"),
            $"FirstChanceException [{DateTime.UtcNow:O}]: {e.Exception}\n");
    }
    catch { }
};

AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    try
    {
        File.AppendAllText(Path.Combine(Path.GetTempPath(), "MCP-diagnostics.log"),
            $"AssemblyResolveAttempt [{DateTime.UtcNow:O}]: {name}\n");
    }
    catch { }

    return null;
};

// =========================
// 🔵 SERVICES
// =========================

builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =========================
// 🔥 IMPORTANT FIX (DI FOR MCP TOOLS)
// =========================

builder.Services.AddScoped<AssetTool>();
builder.Services.AddScoped<EmployeeTool>();
builder.Services.AddScoped<AssignmentTool>();

// =========================
// 🔥 MCP SERVER SETUP (IMPORTANT)
// =========================
builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.Stateless = true;
    })
    .WithToolsFromAssembly(typeof(AssetTool).Assembly);

// =========================
// 🔵 CORS
// =========================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// =========================
// 🔵 PIPELINE
// =========================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

//app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// 🔥 IMPORTANT
app.MapMcp("/mcp");

app.Run();