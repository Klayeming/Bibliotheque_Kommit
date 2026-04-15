using Bibliotheque_Kommit.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Bibliotheque_Kommit.Modele.Penalite;

namespace Bibliotheque_Kommit.DAO
{
    public class PenaliteDao: Dao<Penalite>
    {
        public PenaliteDao(MySqlConnection connection) :
            base(connection)
        {

        }
        public override int Add(Penalite penalite)
        {
            try
            {
                var sql = $"INSERT INTO penalite (id_retour, montant, raison)" +
                    $" VALUES ('{penalite.Retour}', '{penalite.Montant}','{penalite.Raison}');";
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
        public override int Update(Penalite penalite)
        {
            try
            {
                var sql = $"UPDATE penalite SET montant = '{penalite.Montant}', raison = '{penalite.Raison}', date_penalite = '{penalite.Date_penalite}, statut = '{penalite.Statut}' WHERE id_penalite = {penalite.Id_penalite};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Penalite penalite)
        {
            try
            {
                var sql = $"DELETE FROM penalite WHERE id_retour = {penalite.Id_penalite};";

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
            var sql = "SELECT COUNT(*) FROM penalite;";
            Requete.CommandText = sql;
            // ExecuteScalar retourne un object → on le convertit en int
            count = Convert.ToInt32(Requete.ExecuteScalar());

            return count;
            // count;
        }
        public override Penalite Get(object id)
        {
            try
            {
                Penalite penalite = new Penalite();

                var sql = $"SELECT * FROM penalite WHERE id_retour = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {

                    penalite.Id_penalite = int.Parse(Reader["id_penalite"].ToString());
                    penalite.Retour.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    penalite.Montant = decimal.Parse(Reader["montant"].ToString());
                    penalite.Raison = Reader["raison"].ToString();
                    penalite.Date_penalite = DateTime.Parse(Reader["date_penalite"].ToString());
                    penalite.Statut = (StatutPenalie)Enum.Parse(typeof(StatutPenalie), Reader.GetString("statut"));

                    break;
                }
                Reader.Close();

                return penalite;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }

        public override List<Penalite> GetAll()
        {
            try
            {
                List<Penalite> penalites = new List<Penalite>();

                var sql = "SELECT * FROM retour;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var penalite = new Penalite();
                    penalite.Id_penalite = int.Parse(Reader["id_penalite"].ToString());
                    penalite.Retour.Id_retour = int.Parse(Reader["id_retour"].ToString());
                    penalite.Montant = decimal.Parse(Reader["montant"].ToString());
                    penalite.Raison = Reader["raison"].ToString();
                    penalite.Date_penalite = DateTime.Parse(Reader["date_penalite"].ToString());
                    penalite.Statut = (StatutPenalie)Enum.Parse(typeof(StatutPenalie), Reader.GetString("statut"));
                    penalites.Add(penalite);

                }

                Reader.Close();

                return penalites;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
