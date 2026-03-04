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

        private static int s_Count = 0;

        public static int Count => s_Count;

        private bool m_Disposed;

        private DbSettings m_Settings;

        private MySqlConnection m_Connection;

        public DbSettings Settings
        {
            get
            {
                return m_Settings;
            }
            set
            {
                if (ReferenceEquals(value, m_Settings) || ((value != null) && value.Equals(m_Settings))) return;
                Disconnect();
                m_Settings = value;
            }
        }

        public Db()
        {
            s_Count++;
            m_Disposed = false;
            m_Settings = null;
            m_Connection = null;
        }

        public Db(DbSettings settings)
            : this()
        {
            m_Settings = settings;
        }

        private Db(Db source)
            : this()
        {
            m_Settings = source.m_Settings;
        }

        public void Dispose()
        {
            Disconnect();
            if (!m_Disposed)
            {
                m_Disposed = true;
                s_Count--;
            }
        }

        private bool TryConnect()
        {
            if (m_Connection != null) return true;
            try
            {
                if (m_Settings == null) throw new Exception("Aucun paramètre de connexion défini !");
                m_Connection = new MySqlConnection();
                m_Connection.ConnectionString = $"user={m_Settings.UserName};pwd={m_Settings.Password};server={m_Settings.ServerAddress};port={m_Settings.ServerPort}";
                m_Connection.Open();
                using (var command = new MySqlCommand($"USE `{m_Settings.DbName}`;", m_Connection))
                {
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception error)
            {
                Debug.WriteLine($"\nErreur de tentative de connexion au serveur {m_Settings.ServerAddress}, sur le port {m_Settings.ServerPort}, avec l'utilisateur {m_Settings.UserName} et son mot de passe {new string('*', m_Settings.Password.Length)} :\n{error.Message}\n");
                return false;
            }
            return true;
        }

        private bool Disconnect()
        {
            if (m_Connection == null) return true;
            try
            {
                m_Connection.Dispose();
                return true;
            }
            catch (Exception error)
            {
                Debug.WriteLine($"\nErreur de déconnexion du serveur {m_Settings.ServerAddress}, sur le port {m_Settings.ServerPort}, avec l'utilisateur {m_Settings.UserName} et son mot de passe {new string('*', m_Settings.Password.Length)} :\n{error.Message}\n");
                return false;
            }
            finally
            {
                m_Connection = null;
            }
        }
    }
}
