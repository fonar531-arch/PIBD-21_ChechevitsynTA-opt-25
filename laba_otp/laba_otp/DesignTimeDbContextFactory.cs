using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args)
        {
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(
    "Host=127.0.0.1;Port=5432;Database=otp_lab_25;Username=postgres;Password=postgres");
            var dataSource = dataSourceBuilder.Build();

            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
            optionsBuilder.UseNpgsql(dataSource);

            return new DataContext(optionsBuilder.Options);
        }
    }
}
