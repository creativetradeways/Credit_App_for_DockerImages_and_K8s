using Credit.Admin.Reports.Data;
//using Credit.Dashboard.Reports.Data;
using CREDIT.Core;
using DevExpress.Data.Entity;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Native;
using DevExpress.DataAccess.Sql;
using DevExpress.DataAccess.Web;
using DevExpress.DataAccess.Wizard.Services;
using System;
using System.Collections.Generic;
using System.Linq;
//using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Credit.Admin.Reports.Services
{
    public class CustomSqlDataConnectionProviderFactory : IConnectionProviderFactory {
        private readonly ReportDbContext reportDbContext;
        private readonly AppSettingsConfiguration _config;
        public CustomSqlDataConnectionProviderFactory(ReportDbContext reportDbContext,AppSettingsConfiguration config) {
            this.reportDbContext = reportDbContext;
            _config = config;
        }

        public IConnectionProviderService Create() {
            return new CustomSqlConnectionProviderService(reportDbContext.SqlDataConnections.ToList(),_config);
        }
    }

    public class CustomSqlConnectionProviderService : IConnectionProviderService {
        readonly IEnumerable<DataConnection> sqlDataConnections;
        private readonly AppSettingsConfiguration _config;
        public CustomSqlConnectionProviderService(IEnumerable<DataConnection> sqlDataConnections, AppSettingsConfiguration config) {
            this.sqlDataConnections = sqlDataConnections;
            _config = config;
        }
        public SqlDataConnection LoadConnection(string connectionName) {
            var sqlDataConnectionData = sqlDataConnections.FirstOrDefault(x => x.Name == connectionName);
            if(sqlDataConnectionData == null)
                throw new InvalidOperationException();

            if(string.IsNullOrEmpty(sqlDataConnectionData.ConnectionString))
                throw new KeyNotFoundException($"Connection string '{connectionName}' not found.");
            // var connectionParameters = new CustomStringConnectionParameters(sqlDataConnectionData.ConnectionString);
            var connectionParameters = new CustomStringConnectionParameters("XpoProvider=MSSqlServer;" + _config.ConnectionStrings.NAQDIDB);
            return new SqlDataConnection(connectionName, connectionParameters);
        }
    }
}