using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;

namespace EmployeeStatsViewer.DataAccess
{
    public static class SqlHelper
    {
        public static DataTable ToDataTable(this IEnumerable<int> ids)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            foreach (var id in ids ?? Enumerable.Empty<int>())
                dt.Rows.Add(id);
            return dt;
        }

        public static SqlParameter AsStructured(this DataTable table, string paramName, string typeName)
        {
            return new SqlParameter(paramName, SqlDbType.Structured)
            {
                TypeName = typeName,
                Value = table
            };
        }

    }
}
