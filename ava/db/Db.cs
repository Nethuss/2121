using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ava.db
{
    internal static class Db
    {

        public static NpgsqlConnection getCn() {
            return new NpgsqlConnection("Host=localhost;Database=igora;Password=2121;Username=postgres");
        }
    }
}
