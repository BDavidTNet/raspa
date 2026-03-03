using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ScratchManager.Infrastructure.Models;

namespace ScratchManager.Tests.Services
{


    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DBContext>();
                services.RemoveAll<DbContextOptions<DBContext>>();

                services.AddDbContext<DBContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb");
                });
            });
        }
    }




}

