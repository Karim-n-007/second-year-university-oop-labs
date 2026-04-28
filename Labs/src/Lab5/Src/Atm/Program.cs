using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Security;
using Atm.Application.Abstractions.Time;
using Atm.Application.Authorization;
using Atm.Application.Contracts.Accounts;
using Atm.Application.Contracts.Admin;
using Atm.Application.Contracts.Operations;
using Atm.Application.Contracts.Sessions;
using Atm.Application.Services;
using Atm.Infrastructure.Persistence;
using Atm.Infrastructure.Persistence.Clock;
using Atm.Infrastructure.Persistence.Security;
using Atm.Presentation.Https.Controllers;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddApplicationPart(typeof(SessionsController).Assembly);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IPersistenceContext, PersistenceContext>();
builder.Services.AddSingleton<IClock, SystemClock>();

string password =
    builder.Configuration["SystemPassword:Value"]
    ?? builder.Configuration["SystemPassword"]
    ?? "admin";

builder.Services.AddSingleton<ISystemPasswordProvider>(_ => new SystemPasswordProvider(password));

builder.Services.AddSingleton<SessionAuthorizer>();
builder.Services.AddSingleton<ISessionService, SessionService>();
builder.Services.AddSingleton<IAdminService, AdminService>();
builder.Services.AddSingleton<IAccountService, AccountService>();
builder.Services.AddSingleton<IOperationHistoryService, OperationHistoryService>();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapControllers();

app.Run();