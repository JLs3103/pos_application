using System.Windows;
using Microsoft.EntityFrameworkCore;
using pos_application.Data;

namespace pos_application;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        using (var context = new AppDbContext())
        {
            context.Database.EnsureCreated();
        }
    }
}