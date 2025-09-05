using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace gridViewHandlingTask.DataAccessLayer
{
    public class DataAccess
    {
        private SqlConnection con = null;
        public DataAccess()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["GridViewHandlingTask"].ConnectionString);
        }

        #region
        /// <summary>
        /// Execute Select command without parameters and returns the result as a data table.
        /// </summary>
        /// <param name="sCommandName"> the name(query) of sql command or stored procedure to execute. </param>
        /// <param name="ctCommandType"> the type of the sql command (text, stored procedure). </param>
        /// <returns> A Datatable containing the result of the executed command.</returns> 
        public DataTable dtExecuteSelectWithoutParameter(string sCommandName, CommandType ctCommandType)
        {
            SqlCommand scCommand = null;
            DataTable dtDataTable = new DataTable();

            scCommand = con.CreateCommand();
            scCommand.CommandText = sCommandName;
            scCommand.CommandType = ctCommandType;

            try
            {
                con.Open();
                using (SqlDataAdapter sdaSqlData = new SqlDataAdapter(scCommand))
                {
                    sdaSqlData.Fill(dtDataTable);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                scCommand.Dispose();
                scCommand = null;
                con.Close();
            }
            return dtDataTable;
        }
        #endregion 
        #region
        /// <summary>
        /// Execute Select command with parameters and returns the result as a data table.
        /// </summary>
        /// <param name="sCommandName"> the name(query) of sql command or stored procedure to execute.  </param>
        /// <param name="ctCommandType"> the type of the sql command (text, stored procedure). </param>
        /// <param name="spArrParameters"> An Array of SqlParameters to be passed to the command </param>
        /// <returns> A DataTable containing the result of the executed command </returns>  
        public DataTable dtExecuteSelectWithParams(string sCommandName, CommandType ctCommandType, SqlParameter[] spArrParameters)
        {
            SqlCommand scCommand = null;
            DataTable dataTable = new DataTable();

            scCommand = con.CreateCommand();

            scCommand.CommandText = sCommandName;
            scCommand.CommandType = ctCommandType;
            scCommand.Parameters.AddRange(spArrParameters);

            try
            {
                con.Open();
                SqlDataAdapter sdaDataAdabter = null;
                using (sdaDataAdabter = new SqlDataAdapter(scCommand))
                {
                    sdaDataAdabter.Fill(dataTable);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                scCommand.Dispose();
                scCommand = null;
                con.Close();
            }
            return dataTable;
        }
        #endregion
        #region 
        /// <summary>
        /// Execute a non-query command without parameters.
        /// </summary>
        /// <param name="sCommandName">the name(query) of sql command or stored procedure to execute.</param>
        /// <param name="sCommandType"> the type of the sql command (text, stored procedure). </param>
        /// <returns> true if one or more rows were affected other wise false </returns>
        public bool bExecuteNonQuery(string sCommandName, CommandType sCommandType)
        {
            SqlCommand scCommand = null;
            int nResponse = 0;
            scCommand = con.CreateCommand();

            scCommand.CommandText = sCommandName;
            scCommand.CommandType = sCommandType;

            try
            {
                con.Open();
                nResponse = scCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Dispose();
                scCommand = null;
                con.Close();
            }
            if (nResponse > 1)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        #endregion
        #region
        /// <summary>
        /// Executes a non-query SQL command (such as INSERT, UPDATE, DELETE) with parameters.
        /// </summary>
        /// <param name="sCommandName">the name(query) of sql command or stored procedure to execute.</param>
        /// <param name="commandType"> the type of the sql command (text, stored procedure). </param>
        /// <param name="spArrParameters"> An Array of SqlParameters to be passed to the command.</param>
        /// <returns> The number of rows affected by the executed command. </returns>
        public int nExecuteNonQueryWithParams(string sCommandName, CommandType commandType, SqlParameter[] spArrParameters)
        {
            SqlCommand scCommand = null;
            int nResponse = 0;
            scCommand = con.CreateCommand();

            scCommand.CommandText = sCommandName;
            scCommand.CommandType = commandType;
            scCommand.Parameters.AddRange(spArrParameters);

            try
            {
                con.Open();
                nResponse = scCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Dispose();
                scCommand = null;
                con.Close();
            }
            return nResponse;

        }
        #endregion
        public int nExecuteScalarWithParams(string sCommandName, CommandType commandType, SqlParameter[] spArrParameters)
        {
            SqlCommand scCommand = null;
            int nResponse = 0;
            scCommand = con.CreateCommand();

            scCommand.CommandText = sCommandName;
            scCommand.CommandType = commandType;
            scCommand.Parameters.AddRange(spArrParameters);

            try
            {
                con.Open();
                nResponse = Convert.ToInt32(scCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Dispose();
                scCommand = null;
                con.Close();
            }
            return nResponse;
        }
        public string sExecuteScalarWithParams(string sCommandName, CommandType commandType, SqlParameter[] spArrParameters)
        {
            SqlCommand scCommand = null;
            string sResponse = string.Empty;
            scCommand = con.CreateCommand();

            scCommand.CommandText = sCommandName;
            scCommand.CommandType = commandType;
            scCommand.Parameters.AddRange(spArrParameters);

            try
            {
                con.Open();

                Object bResult = scCommand.ExecuteScalar();
                sResponse = bResult != null ? bResult.ToString() : string.Empty;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Dispose();
                scCommand = null;
                con.Close();
            }
            return sResponse;
        }
    }
}
