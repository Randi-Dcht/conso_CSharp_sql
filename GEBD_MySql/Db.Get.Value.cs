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

        public object GetValue(string sqlQuery, params object[] parameters)
        {
            return GetValueOrDefault(null, sqlQuery, parameters);
        }

        public object GetValueOrDefault(object defaultValue, string sqlQuery, params object[] parameters)
        {
            try
            {
                using (var command = PrepareCommand(out QueryType queryType, QueryCategory.Reader, sqlQuery, parameters))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader[0];
                        }
                        else
                        {
                            return defaultValue;
                        }
                    }
                }
            }
            catch (Exception error)
            {
                Debug.WriteLine($"\nErreur de récupération de la valeur du premier champ du premier enregistrement pour la requête {sqlQuery} :\n{error.Message}\n");
                return defaultValue;
            }
        }

        public string GetString(string sqlQuery, params object[] parameters)
        {
            return GetStringOrDefault(null, sqlQuery, parameters);
        }

        public string GetStringOrDefault(string defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return ((value is string) || (value == null)) ? (string)value : defaultValue;
        }

        public sbyte GetSByte(string sqlQuery, params object[] parameters)
        {
            return GetSByteOrDefault(0, sqlQuery, parameters);
        }

        public sbyte GetSByteOrDefault(sbyte defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is sbyte) ? (sbyte)value : defaultValue;
        }

        public byte GetByte(string sqlQuery, params object[] parameters)
        {
            return GetByteOrDefault(0, sqlQuery, parameters);
        }

        public byte GetByteOrDefault(byte defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is byte) ? (byte)value : defaultValue;
        }

        public short GetShort(string sqlQuery, params object[] parameters)
        {
            return GetShortOrDefault(0, sqlQuery, parameters);
        }

        public short GetShortOrDefault(short defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is short) ? (short)value : defaultValue;
        }

        public ushort GetUShort(string sqlQuery, params object[] parameters)
        {
            return GetUShortOrDefault(0, sqlQuery, parameters);
        }

        public ushort GetUShortOrDefault(ushort defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is ushort) ? (ushort)value : defaultValue;
        }

        public int GetInt(string sqlQuery, params object[] parameters)
        {
            return GetIntOrDefault(0, sqlQuery, parameters);
        }

        public int GetIntOrDefault(int defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is int) ? (int)value : defaultValue;
        }

        public uint GetUInt(string sqlQuery, params object[] parameters)
        {
            return GetUIntOrDefault(0, sqlQuery, parameters);
        }

        public uint GetUIntOrDefault(uint defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is uint) ? (uint)value : defaultValue;
        }

        public long GetLong(string sqlQuery, params object[] parameters)
        {
            return GetLongOrDefault(0, sqlQuery, parameters);
        }

        public long GetLongOrDefault(long defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is long) ? (long)value : defaultValue;
        }

        public ulong GetULong(string sqlQuery, params object[] parameters)
        {
            return GetULongOrDefault(0, sqlQuery, parameters);
        }

        public ulong GetULongOrDefault(ulong defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is ulong) ? (ulong)value : defaultValue;
        }

        public float GetFloat(string sqlQuery, params object[] parameters)
        {
            return GetFloatOrDefault(0, sqlQuery, parameters);
        }

        public float GetFloatOrDefault(float defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is float) ? (float)value : defaultValue;
        }

        public double GetDouble(string sqlQuery, params object[] parameters)
        {
            return GetDoubleOrDefault(0, sqlQuery, parameters);
        }

        public double GetDoubleOrDefault(double defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is double) ? (double)value : defaultValue;
        }

        public decimal GetDecimal(string sqlQuery, params object[] parameters)
        {
            return GetDecimalOrDefault(0, sqlQuery, parameters);
        }

        public decimal GetDecimalOrDefault(decimal defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is decimal) ? (decimal)value : defaultValue;
        }

        public bool GetBool(string sqlQuery, params object[] parameters)
        {
            return GetBoolOrDefault(false, sqlQuery, parameters);
        }

        public bool GetBoolOrDefault(bool defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            if (value is sbyte) return ((sbyte)value != 0);
            if (value is byte) return ((byte)value != 0);
            if (value is short) return ((short)value != 0);
            if (value is ushort) return ((ushort)value != 0);
            if (value is int) return ((int)value != 0);
            if (value is uint) return ((uint)value != 0);
            if (value is long) return ((long)value != 0);
            if (value is ulong) return ((ulong)value != 0);
            return defaultValue;
        }

        public DateTime GetDateTime(string sqlQuery, params object[] parameters)
        {
            return GetDateTimeOrDefault(DateTime.MinValue, sqlQuery, parameters);
        }

        public DateTime GetDateTimeOrDefault(DateTime defaultValue, string sqlQuery, params object[] parameters)
        {
            object value = GetValueOrDefault(defaultValue, sqlQuery, parameters);
            return (value is DateTime) ? (DateTime)value : defaultValue;
        }
    }
}
