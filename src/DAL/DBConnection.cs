using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.Win32;

namespace DAL
{
    public static class DBConnection
    {
        private static string _resolvedConnectionString;
        private static readonly object _lockObj = new object();

        public static string GetConnectionString()
        {
            if (!string.IsNullOrEmpty(_resolvedConnectionString))
                return _resolvedConnectionString;

            lock (_lockObj)
            {
                if (!string.IsNullOrEmpty(_resolvedConnectionString))
                    return _resolvedConnectionString;

                string configured = ConfigurationManager.ConnectionStrings["BilliardsDB"]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(configured) && CanOpenConnection(configured))
                {
                    _resolvedConnectionString = configured;
                    return _resolvedConnectionString;
                }

                var candidateServers = new List<string>
                {
                    @".\MSSQLSERVER09",
                    ".",
                    "localhost",
                    @".\SQLEXPRESS",
                    @".\TIEN",
                    @"(localdb)\MSSQLLocalDB"
                };

                try
                {
                    using (RegistryKey servicesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services"))
                    {
                        if (servicesKey != null)
                        {
                            foreach (string subName in servicesKey.GetSubKeyNames())
                            {
                                if (subName.StartsWith("MSSQL$", StringComparison.OrdinalIgnoreCase))
                                {
                                    string inst = @".\" + subName.Substring(6);
                                    if (!candidateServers.Contains(inst))
                                        candidateServers.Add(inst);
                                }
                            }
                        }
                    }
                }
                catch
                {
                    // Ignore registry read issues
                }

                foreach (string server in candidateServers)
                {
                    string candidate = $"Data Source={server};Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True";
                    if (CanOpenConnection(candidate))
                    {
                        _resolvedConnectionString = candidate;
                        return _resolvedConnectionString;
                    }
                }

                return !string.IsNullOrWhiteSpace(configured)
                    ? configured
                    : @"Data Source=.\MSSQLSERVER09;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True";
            }
        }

        private static bool CanOpenConnection(string connectionString)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString)
                {
                    ConnectTimeout = 2
                };
                using (var conn = new SqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(GetConnectionString());
        }
    }
}
