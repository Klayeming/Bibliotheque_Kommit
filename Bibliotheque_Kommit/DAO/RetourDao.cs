using Bibliotheque_Kommit.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Bibliotheque_Kommit.DAO;
using static Bibliotheque_Kommit.Modele.Retour;

namespace Bibliotheque_Kommit.DAO
{
    public class RetourDao: Dao<Retour>
    {
        public RetourDao(MySqlConnection connection) :
           base(connection)
        {

        }
        public override int Add(Retour retour)
        {
            try
            {
                var sql = $"INSERT INTO retour (id_emprunt)" +
                    $" VALUES ('{retour.Emprunt.Id_emprunt}');";
                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();
                if (feed > 0)
                    return 1;
                else
                    return 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Update(Retour retour)
        {
            try
            {
                var sql = $"UPDATE retour SET etat_livre = '{retour.Etat}', WHERE id_retour = {retour.Id_retour};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Retour retour)
        {
            try
            {
                var sql = $"DELETE FROM retour WHERE id_retour = {retour.Id_retour};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();
                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }
        }
        // Elle retourne le nombre de lignes se trouvant
        // dans la table phase (dans le cas d'espece)
        public override int Count()
        {
            int count = 0;
            // Lire dans la base puis modifier count
            var sql = "SELECT COUNT(*) FROM retour;";
            Requete.CommandText = sql;
            // ExecuteScalar retourne un object → on le convertit en int
            count = Convert.ToInt32(Requete.ExecuteScalar());

            return count;
            // count;
        }
        public override Retour Get(object id)
        {
            try
            {
                Retour retour = new Retour();

                var sql = $"SELECT * FROM retour WHERE id_retour = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {

                    retour.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    retour.Date_retour = DateTime.Parse(Reader["date_retour_effectuer"].ToString());
                    retour.Etat = (EtatLivre)Enum.Parse(typeof(EtatLivre), Reader.GetString("etat_livre"));

                    break;
                }
                Reader.Close();

                return retour;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }

        public override List<Retour> GetAll()
        {
            try
            {
                List<Retour> retours = new List<Retour>();

                var sql = "SELECT * FROM retour;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var retour = new Retour();
                    retour.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    retour.Date_retour = DateTime.Parse(Reader["date_retour_effectuer"].ToString());
                    retour.Etat = (EtatLivre)Enum.Parse(typeof(EtatLivre), Reader.GetString("etat_livre"));
                    retours.Add(retour);

                }

                Reader.Close();

                return retours;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
