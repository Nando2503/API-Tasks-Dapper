using APITasksDapper.EndPoints;
using APITasksDapper.Extentions;

var builder = WebApplication.CreateBuilder(args);

builder.AddPersistence();

var app = builder.Build();

app.MapTarefasEndpoints();

app.Run();
