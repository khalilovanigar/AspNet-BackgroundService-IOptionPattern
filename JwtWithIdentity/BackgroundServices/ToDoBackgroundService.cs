using JwtWithIdentity.Datas;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.BackgroundServices
{
    public class ToDoBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ToDoBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var now = DateTime.Now;
                var oneDayLater = now.AddDays(1);

                var items = await context.ToDoItems
                    .Where(x => x.ExpireDate > now && x.ExpireDate <= oneDayLater)
                    .ToListAsync(stoppingToken);

                foreach (var item in items)
                {
                    Console.WriteLine($"XEBERDARLIQ: {item.Name} ucun vaxt bitmek uzredir. ExpireDate: {item.ExpireDate}");
                }

                await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
            }
        }
    }
}