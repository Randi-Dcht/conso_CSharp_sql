using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Debug = System.Diagnostics.Debug;

namespace GEBD.MySql
{
    public partial class Db
    {

        public interface IRow
        {

            object GetValue(int index);

            object GetValue(string fieldName);

            string GetName(int index);

            int FieldCount { get; }
        }

        public interface IRowResult : IRow
        {

            bool IsSuccess { get; }

            string ErrorMessage { get; }
        }

        internal class RowResult : IRowResult
        {

            private readonly string[] _nomsChamps;

            private object[] _valeurs;

            public bool IsSuccess { get; private set; }

            public string ErrorMessage { get; private set; }

            public int FieldCount => _nomsChamps?.Length ?? 0;

            private RowResult(string[] nomsChamps)
            {
                _nomsChamps = nomsChamps;
                _valeurs = new object[nomsChamps?.Length ?? 0];
                IsSuccess = true;
                ErrorMessage = string.Empty;
            }

            public static RowResult Create(int recordsetIndex, string[] fieldNames)
            {
                return new RowResult(fieldNames ?? new string[0]);
            }

            public static RowResult Create(int recordsetIndex, string sqlQuery, object[] parameters, string errorMessage)
            {
                return new RowResult(new string[0])
                {
                    IsSuccess = false,
                    ErrorMessage = errorMessage ?? string.Empty
                };
            }

            public bool SetValues(MySqlDataReader reader)
            {
                try
                {
                    _valeurs = new object[_nomsChamps.Length];
                    for (int i = 0; i < _nomsChamps.Length; i++)
                    {

                        object val = reader[i];
                        _valeurs[i] = (val == DBNull.Value) ? null : val;
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public object GetValue(int index)
            {
                if (index < 0 || index >= _valeurs.Length) return null;
                return _valeurs[index];
            }

            public object GetValue(string fieldName)
            {
                if (_nomsChamps == null) return null;
                for (int i = 0; i < _nomsChamps.Length; i++)
                {
                    if (string.Equals(_nomsChamps[i], fieldName, StringComparison.OrdinalIgnoreCase))
                        return _valeurs[i];
                }
                return null;
            }

            public string GetName(int index)
            {
                if (_nomsChamps == null || index < 0 || index >= _nomsChamps.Length) return string.Empty;
                return _nomsChamps[index];
            }
        }

        public IEnumerable<IRow> GetRows(string sqlQuery, params object[] parameters)
        {
            var lignes = new List<IRow>();
            try
            {
                using (var commande = PrepareCommand(out QueryType typeRequete, QueryCategory.Reader, sqlQuery, parameters))
                {
                    using (var lecteur = commande.ExecuteReader())
                    {

                        var nomsChamps = new string[lecteur.FieldCount];
                        for (int i = 0; i < nomsChamps.Length; i++)
                            nomsChamps[i] = lecteur.GetName(i);

                        while (lecteur.Read())
                        {
                            var ligne = RowResult.Create(0, nomsChamps);
                            if (ligne.SetValues(lecteur))
                                lignes.Add(ligne);
                        }
                    }
                }
            }
            catch (Exception erreur)
            {
                Debug.WriteLine($"\nErreur GetRows pour la requête {sqlQuery} :\n{erreur.Message}\n");
            }
            return lignes;
        }

        public IEnumerable<IRowResult> GetRows(bool errorMustGenerateResult, string sqlQuery, params object[] parameters)
        {
            var lignes = new List<IRowResult>();
            try
            {
                using (var commande = PrepareCommand(out QueryType typeRequete, QueryCategory.Reader, sqlQuery, parameters))
                {
                    using (var lecteur = commande.ExecuteReader())
                    {
                        var nomsChamps = new string[lecteur.FieldCount];
                        for (int i = 0; i < nomsChamps.Length; i++)
                            nomsChamps[i] = lecteur.GetName(i);

                        while (lecteur.Read())
                        {
                            var ligne = RowResult.Create(0, nomsChamps);
                            if (ligne.SetValues(lecteur))
                                lignes.Add(ligne);
                        }
                    }
                }
            }
            catch (Exception erreur)
            {
                Debug.WriteLine($"\nErreur GetRows pour la requête {sqlQuery} :\n{erreur.Message}\n");
                if (errorMustGenerateResult)
                    lignes.Add(RowResult.Create(0, sqlQuery, parameters, erreur.Message));
            }
            return lignes;
        }
    }
}
