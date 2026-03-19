using System;
using System.Collections.Generic;
using System.Configuration.Provider;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            using (CosmosContext db = new CosmosContext())
            {
                db.Database.EnsureCreated();
                var services = new ServiceCollection();
                var connString = "Host=localhost;Port=5432;Database=cosmos2;Username=postgres;Password=postgres";
                services.AddDbContextPool<CosmosContext>(opt => opt.UseNpgsql(connString).UseSnakeCaseNamingConvention());
                    //Team team1 = new Team {name = "Звезды", score = 50 };
                    //db.Teams.Add(team1);
                    //Stage stage1 = new Stage {title = "Космическая", speakers = "Иванов"};
                    //db.Stages.Add(stage1);
                db.SaveChanges();

                Console.WriteLine("Объекты успешно сохранены");

                var team = db.Teams;
                Console.WriteLine("Список команд:");
                foreach (Team t in team)
                {
                    Console.WriteLine($"{t.Id}.{t.Name} - {t.Score}");
                }

                var stage = db.Stages;
                Console.WriteLine("Список станций");
                foreach (Stage s in stage)
                {
                    Console.WriteLine($"{s.Id}.{s.Title} - {s.Speakers}");
                }

            }
            Console.Read();
        }
    }
}
