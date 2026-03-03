using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DbLayer
{
   public class TSQLAccess
    {
       
            private SqlConnection _con = null;
            private SqlCommand _cmd = null;
            string _constr;
             SqlTransaction _tran;

       
            public TSQLAccess(string constr)
            {
                _constr = constr;
            }

            public bool Open()
            {
                try
                {
                    _con = new SqlConnection(_constr);
                    _con.Open();
                    _tran = _con.BeginTransaction();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }

            public bool Close()
            {
                if (_tran != null)
                {
                    _tran.Commit();
                }
                if (_con != null && _con.State == ConnectionState.Open)
                {
                    _con.Close();
                }
                return true;
            }

            public bool Abort()
            {
                if (_tran != null)
                {
                    _tran.Rollback();
                }
                if (_con != null && _con.State == ConnectionState.Open)
                {
                    _con.Close();
                }
                return true;
            }

            public DataSet Execute(string SQL)
            {
                
                _cmd = new SqlCommand(SQL, _con);
                _cmd.Transaction = _tran;
                SqlDataAdapter da = new SqlDataAdapter(_cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                
                return ds;
            }

            public SqlDataReader ExecuteQuery(string SQL)
            {
                _cmd = new SqlCommand(SQL, _con);
                _cmd.Transaction = _tran;
                SqlDataReader rs = _cmd.ExecuteReader(CommandBehavior.CloseConnection);
                return rs;
            }

            public bool ExecuteNonQuery(string SQL)
            {
                try
                {
                    
                    _cmd = new SqlCommand(SQL, _con);
                    _cmd.Transaction = _tran;
                    _cmd.ExecuteNonQuery();
                    
                    return true;
                }
                catch (Exception e)
                {
                    System.Diagnostics.Debug.WriteLine("ExecuteNonQuery Error: " + e.Message);
                    return false;
                }
            }
        }
    }

