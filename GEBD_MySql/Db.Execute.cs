using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using Debug = System.Diagnostics.Debug;

namespace GEBD.MySql
{

    public partial class Db : IDisposable
    {

        public interface IExecuteResult
        {

            bool IsSuccess { get; }

            int AffectedRowCount { get; }

            long NewId { get; }

            QueryType QueryType { get; }

            string SqlQuery { get; }

            object[] Parameters { get; }

            string ErrorMessage { get; }
        }

        private class ExecuteResult : IExecuteResult
        {

            private static readonly object[] c_NoneParameter = new object[0];

            public bool IsSuccess { get; }

            public int AffectedRowCount { get; }

            public long NewId { get; }

            public QueryType QueryType { get; }

            public string SqlQuery { get; }

            public object[] Parameters { get; }

            public string ErrorMessage { get; }

            public ExecuteResult(int affectedRowCount, long newId)
            {
                IsSuccess = true;
                AffectedRowCount = affectedRowCount;
                NewId = newId;
                SqlQuery = string.Empty;
                Parameters = c_NoneParameter;
                ErrorMessage = string.Empty;
            }

            public ExecuteResult(string sqlQuery, object[] parameters, string errorMessage)
            {
                IsSuccess = false;
                AffectedRowCount = 0;
                NewId = 0;
                SqlQuery = (sqlQuery == null) ? string.Empty : sqlQuery;
                Parameters = (parameters == null) ? c_NoneParameter : parameters;
                ErrorMessage = (errorMessage == null) ? string.Empty : errorMessage;
            }
        }

        public IExecuteResult Execute(string sqlQuery, params object[] parameters)
        {
            try
            {
                using (var command = PrepareCommand(out QueryType queryType, QueryCategory.Writer, sqlQuery, parameters))
                {
                    var affectedRowCount = command.ExecuteNonQuery();
                    var newId = (queryType == QueryType.Insert) && (affectedRowCount == 1) ? command.LastInsertedId : 0;
                    return new ExecuteResult(affectedRowCount, newId);
                }
            }
            catch (Exception error)
            {
                Debug.WriteLine($"\nErreur d'exécution de la requête {sqlQuery} :\n{error.Message}\n");
                return new ExecuteResult(sqlQuery, parameters, error.Message);
            }
        }
    }
}
