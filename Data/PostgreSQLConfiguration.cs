using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class PostgreSQLConfiguration
    {
        public string ConnectionString { get; set; }

        public PostgreSQLConfiguration(string connectionString) => ConnectionString = connectionString;
    }
}
