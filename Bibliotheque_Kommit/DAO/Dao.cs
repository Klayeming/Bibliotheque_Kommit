using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotheque_Kommit.DAO
{
    public abstract class Dao<T>
    {
        public Dao(MySqlConnection connexion)
        {
            this.Connexion = connexion;

            try
            {
                Requete = connexion.CreateCommand();
            }
            catch (Exception)
            {
            }

        }
        protected MySqlConnection Connexion { get; set; }
        protected MySqlCommand Requete { get; set; }
        protected MySqlDataReader Reader { get; set; }

        public abstract int Add(T instance);

        public abstract int Update(T instance);

        public abstract int Delete(T instance);

        public abstract int Count();

        public abstract T Get(object id);

        public abstract List<T> GetAll();
    }
}
