using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace GEBD.MySql
{

    public enum QueryCategory
    {

        Reader,

        Writer
    }

    public enum QueryType
    {

        Select,

        Insert,

        Update,

        Delete,

        Other
    }

    public partial class Db
    {

        public static QueryCategory CategoryOf(QueryType queryType)
        {
            switch (queryType)
            {
                case QueryType.Insert:
                case QueryType.Update:
                case QueryType.Delete:
                    return QueryCategory.Writer;
                default:
                    return QueryCategory.Reader;
            }
        }

        private MySqlCommand PrepareCommand(out QueryType queryType, QueryCategory expectedCategory,
            string sqlQuery, params object[] parameters)
        {

            if (!TryConnect())
                throw new Exception("Impossible de se connecter au serveur MySQL !");

            string requeteTrimee = (sqlQuery ?? string.Empty).TrimStart().ToUpperInvariant();
            if (requeteTrimee.StartsWith("INSERT"))
                queryType = QueryType.Insert;
            else if (requeteTrimee.StartsWith("UPDATE"))
                queryType = QueryType.Update;
            else if (requeteTrimee.StartsWith("DELETE"))
                queryType = QueryType.Delete;
            else if (requeteTrimee.StartsWith("SELECT") || requeteTrimee.StartsWith("SHOW") || requeteTrimee.StartsWith("CALL"))
                queryType = QueryType.Select;
            else
                queryType = QueryType.Other;

            var commande = new MySqlCommand(sqlQuery, m_Connection);

            if (parameters != null && parameters.Length > 0)
            {

                bool estPaires = (parameters.Length % 2 == 0) && (parameters[0] is string);

                if (estPaires)
                {

                    for (int i = 0; i < parameters.Length; i += 2)
                    {
                        string nomParam = parameters[i] as string;
                        object valeurParam = parameters[i + 1];
                        commande.Parameters.AddWithValue(nomParam, valeurParam ?? DBNull.Value);
                    }
                }
                else
                {

                    for (int i = 0; i < parameters.Length; i++)
                    {
                        commande.Parameters.AddWithValue($"@p{i}", parameters[i] ?? DBNull.Value);
                    }
                }
            }

            return commande;
        }
    }
}
