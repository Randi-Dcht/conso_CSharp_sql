using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEBD.MySql
{

    public class DbSettings : IEquatable<DbSettings>
    {

        public string ServerAddress { get; private set; }

        public int ServerPort { get; private set; }

        public string UserName { get; private set; }

        public string Password { get; private set; }

        public string DbName { get; private set; }

        public static DbSettings Create(string serverAddress, string userName, string password, string dbName)
        {
            return Create(serverAddress, 3306, userName, password, dbName);
        }

        public static DbSettings Create(string serverAddress, int serverPort, string userName, string password, string dbName)
        {
            if (string.IsNullOrWhiteSpace(serverAddress)) return null;
            if ((serverPort <= 0) || (serverPort > 65535)) return null;
            if (string.IsNullOrWhiteSpace(userName)) return null;
            if (password == null) password = string.Empty;
            if (string.IsNullOrWhiteSpace(dbName)) return null;
            return new DbSettings(serverAddress.Trim(), serverPort, userName.Trim(), password, dbName.Trim());
        }

        private DbSettings(string serverAddress, int serverPort, string userName, string password, string dbName)
        {
            ServerAddress = serverAddress;
            ServerPort = serverPort;
            UserName = userName;
            Password = password;
            DbName = dbName;
        }

        #region Implémentation de l'interface IEquatable<DbSettings>
        public bool Equals(DbSettings other)
        {
            return (other != null)
                && ServerAddress.Equals(other.ServerAddress, StringComparison.OrdinalIgnoreCase)
                && ServerPort.Equals(other.ServerPort)
                && UserName.Equals(other.UserName)
                && Password.Equals(other.Password)
                && DbName.Equals(other.DbName, StringComparison.OrdinalIgnoreCase);
        }
        #endregion
    }
}
