using Merkadin.Data;
using Merkadin.Screens;
using Microsoft.EntityFrameworkCore;

using var context = new DataContext();
context.Database.Migrate();

var app = new MainMenu();
await app.ExecuteAsync();