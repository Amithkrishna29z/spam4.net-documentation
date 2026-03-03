using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace ConfigLayer
{
    public class DbConfig
    {
        private static Hashtable _hash = null;

        static DbConfig()
        {
            _hash = new Hashtable();
            string con_str = @"Data Source=.\SQLEXPRESS;Initial Catalog=FA;Integrated Security=True";
            Add("MAINDB", con_str);

        }

        private static void Add(string symbolname, string connstr)
        {
            _hash.Add(symbolname, connstr);
        }

        public static string GetConStr(string key)
        {
            if (_hash.ContainsKey(key))
            {
                return (string)_hash[key];
            }
            throw new KeyNotFoundException("Connection string key not found: " + key);
        }

    }
}
