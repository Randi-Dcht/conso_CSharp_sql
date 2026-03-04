using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Debug = System.Diagnostics.Debug;

namespace GEBD.MySql
{

    public partial class Db : IDisposable
    {

        public IRowResult GetRow(string sqlQuery, params object[] parameters)
        {
            try
            {
                using (var command = PrepareCommand(out QueryType queryType, QueryCategory.Reader, sqlQuery, parameters))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var fieldNames = new string[reader.FieldCount];
                            for (int i = 0; i < fieldNames.Length; i++)
                            {
                                fieldNames[i] = reader.GetName(i);
                            }
                            var row = RowResult.Create(0, fieldNames);
                            if (row.SetValues(reader))
                            {
                                return row;
                            }
                            else
                            {
                                throw new Exception("Erreur interne lors de la méthode SetValues() !");
                            }
                        }
                        else
                        {
                            throw new Exception("Aucun enregistrement récupérable !");
                        }
                    }
                }
            }
            catch (Exception error)
            {
                Debug.WriteLine($"\nErreur de récupération du premier enregistrement pour la requête {sqlQuery} :\n{error.Message}\n");
                return RowResult.Create(0, sqlQuery, parameters, error.Message);
            }
        }
    }
}
