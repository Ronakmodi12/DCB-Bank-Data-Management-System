using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RBI_DataEntry
{
    internal class Manager
    {
        private SqlDataAdapter sqladt;

        private Connection conn;

        private DataSet ds;

        private SqlCommand cmd;

        private int x;
        
        public Manager()
        {
            conn = new Connection();

        }

        public DataSet ExecuteQuery(string sp, string table)
        {
             
             
            this.ds = new DataSet();
            
            this.sqladt = new SqlDataAdapter(sp, this.conn.Get);
            this.sqladt.Fill(this.ds, "table");
            this.conn.Closed();
            return this.ds;
        }

        public int ExecuteQueryCount(string sp, string table)
        {
            this.ds = new DataSet();
            //this.conn = new Connection();
            this.cmd = new SqlCommand(sp, this.conn.Get);
            this.x = this.cmd.ExecuteNonQuery();
            this.conn.Closed();
            return this.x;
        }
    }
}