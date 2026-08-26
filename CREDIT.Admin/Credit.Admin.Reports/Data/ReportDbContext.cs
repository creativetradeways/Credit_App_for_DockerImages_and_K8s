using System.Linq;
using CREDIT.Core;
using Microsoft.EntityFrameworkCore;

namespace Credit.Admin.Reports.Data {
    public class SqlDataConnectionDescription : DataConnection { }
    public class JsonDataConnectionDescription : DataConnection { }
    public abstract class DataConnection {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string ConnectionString { get; set; }
    }

    public class ReportItem {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public byte[] LayoutData { get; set; }
    }

    public class ReportDbContext : DbContext {
        public AppSettingsConfiguration _config { get; }

        public DbSet<JsonDataConnectionDescription> JsonDataConnections { get; set; }
        public DbSet<SqlDataConnectionDescription> SqlDataConnections { get; set; }
        public DbSet<ReportItem> Reports { get; set; }

        public ReportDbContext
            (DbContextOptions<ReportDbContext> options,
            AppSettingsConfiguration config) : base(options) {
            _config = config;

        }
        public void InitializeDatabase() {
            Database.EnsureCreated();

            var reportsDataConnectionName = "NAQDIDB";
            SqlDataConnections.ExecuteDelete();
            if (!SqlDataConnections.Any(x => x.Name == reportsDataConnectionName))
            {
                var newData = new SqlDataConnectionDescription
                {
                    Name = reportsDataConnectionName,
                    DisplayName = "NAQDIDB",
                    ConnectionString = _config.ConnectionStrings.NAQDIDB
                };
                SqlDataConnections.Add(newData);
            }

                //}
                //var nwindJsonDataConnectionName = "NWindProductsJson";
                //if(!JsonDataConnections.Any(x => x.Name == nwindJsonDataConnectionName)) {
                //    var newData = new JsonDataConnectionDescription {
                //        Name = nwindJsonDataConnectionName,
                //        DisplayName = "Northwind Products (JSON)",
                //        ConnectionString = "Uri=Data/nwind.json"
                //    };
                //    JsonDataConnections.Add(newData);
                //}


                //var nwindSqlDataConnectionName = "NWindConnectionString";
                //if(!SqlDataConnections.Any(x => x.Name == nwindSqlDataConnectionName)) {
                //    var newData = new SqlDataConnectionDescription {
                //        Name = nwindSqlDataConnectionName,
                //        DisplayName = "Northwind Data Connection",
                //        ConnectionString = "XpoProvider=SQLite;Data Source=|DataDirectory|Data/nwind.db"
                //    };
                //    SqlDataConnections.Add(newData);
                //}

                //var reportsDataConnectionName = "ReportsDataSqlite";
                //if(!SqlDataConnections.Any(x => x.Name == reportsDataConnectionName)) {
                //    var newData = new SqlDataConnectionDescription {
                //        Name = reportsDataConnectionName,
                //        DisplayName = "Reports Data (Demo)",
                //        ConnectionString = "XpoProvider=SQLite;Data Source=|DataDirectory|Data/reportsData.db"
                //    };
                //    SqlDataConnections.Add(newData);
                //}
                SaveChanges();
        }
    }
}