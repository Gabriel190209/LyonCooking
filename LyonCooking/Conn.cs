using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyonCooking
{
    public class Conn
    {

        private static string server = @"EDU914LAB2PC33\SQLSERVER";
        private static string database = "dbCooking";
        private static string user = "sa";
        private static string password = "sqlserver";

        public static string StrCon
        {
            get { return $"Data Source={server};Integrated Security=false;Initial Catalog={database};User ID={user};Password={password}"; }
        }

    }
}
