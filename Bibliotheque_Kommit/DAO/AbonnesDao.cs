using Bibliotheque_Kommit.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Bibliotheque_Kommit.Modele.Abonnes;

namespace Bibliotheque_Kommit.DAO
{
    public class AbonnesDao: Dao<Abonnes>
    {
        public AbonnesDao(MySqlConnection connection) :
            base(connection)
        {

        }
        public override int Add(Abonnes abonnes)
        {
            try
            {
                var sql = $"INSERT INTO abonnes (nom, prenom, telephone, adresse, date_naissance, " +
                    $"email) VALUES ('{abonnes.Nom}', '{abonnes.Prenom}', '{abonnes.Tel}', " +
                    $"'{abonnes.Adresse}', '{abonnes.Date_Naissance:yyyy-MM-dd}','{abonnes.Email}');";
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
        public override int Update(Abonnes abonnes)
        {
            try
            {
                var sql = $"UPDATE abonnes SET nom = '{abonnes.Nom}', prenom = '{abonnes.Prenom}' , telephone = '{abonnes.Tel}' , adresse ='{abonnes.Adresse}', " +
                    $"date_naissance = '{abonnes.Date_Naissance:yyyy-MM-dd}', statuts = '{abonnes.Etat}', email = '{abonnes.Email}'  WHERE id_abonne = {abonnes.Id_abonnes};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Abonnes abonnes)
        {
            try
            {
                var sql = $"DELETE FROM abonnes WHERE id_abonne = {abonnes.Id_abonnes};";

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
            var sql = "SELECT COUNT(*) FROM abonnes;";
            Requete.CommandText = sql;
            // ExecuteScalar retourne un object → on le convertit en int
            count = Convert.ToInt32(Requete.ExecuteScalar());

            return count;
            // count;
        }
        public override Abonnes Get(object id)
        {
            try
            {
                Abonnes abonnes = new Abonnes();

                var sql = $"SELECT * FROM abonnes WHERE id_abonne = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {
                    //pool.Id = reader.GetInt32("id");
                    abonnes.Id_abonnes = int.Parse(Reader["id_abonne"].ToString());
                    //pool.Id = Convert.ToInt32(reader["id"]);
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Creation = DateTime.Parse(Reader["date_creation"].ToString());
                    // Conversion directe
                    abonnes.Etat = (StatutAbonne)Enum.Parse(typeof(StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();
                    break;
                }
                Reader.Close();

                return abonnes;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }
        public Abonnes GetByNom(String nom)
        {
            try
            {
                Abonnes abonnes = new Abonnes();

                var sql = $"SELECT * FROM abonnes WHERE nom = '{nom}';";

                Requete.CommandText = sql;

                while (Reader.Read())
                {
                    //pool.Id = reader.GetInt32("id");
                    abonnes.Id_abonnes = int.Parse(Reader["id_abonne"].ToString());
                    //pool.Id = Convert.ToInt32(reader["id"]);
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Creation = DateTime.Parse(Reader["date_creation"].ToString());
                    // Conversion directe
                    abonnes.Etat = (StatutAbonne)Enum.Parse(typeof(StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();

                    break;
                }
                Reader.Close();

                return abonnes;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }
        public Abonnes GetByDateCreation(object date_creation)
        {
            try
            {
                Abonnes abonnes = new Abonnes();

                var sql = $"SELECT * FROM abonnes WHERE = '{date_creation:yyyy-MM-dd}';";

                Requete.CommandText = sql;

                while (Reader.Read())
                {
                    //pool.Id = reader.GetInt32("id");
                    abonnes.Id_abonnes = int.Parse(Reader["id_abonne"].ToString());
                    //pool.Id = Convert.ToInt32(reader["id"]);
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Creation = DateTime.Parse(Reader["date_creation"].ToString());
                    // Conversion directe
                    abonnes.Etat = (StatutAbonne)Enum.Parse(typeof(StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();
                    break;
                }
                Reader.Close();

                return abonnes;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }
        public override List<Abonnes> GetAll()
        {
            try
            {
                List<Abonnes> abonness = new List<Abonnes>();

                var sql = "SELECT * FROM abonnes;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var abonnes = new Abonnes();
                    //pool.Id = reader.GetInt32("id");
                    abonnes.Id_abonnes = Convert.ToInt32(Reader["id_abonne"]);
                    //pool.Id = Convert.ToInt32(reader["id"]);
                    abonnes.Nom = Reader["nom"].ToString();
                    abonnes.Prenom = Reader["prenom"].ToString();
                    abonnes.Tel = Reader["telephone"].ToString();
                    abonnes.Adresse = Reader["adresse"].ToString();
                    abonnes.Date_Naissance = DateTime.Parse(Reader["date_naissance"].ToString());
                    abonnes.Date_Creation = DateTime.Parse(Reader["date_creation"].ToString());
                    // Conversion directe
                    abonnes.Etat = (StatutAbonne)Enum.Parse(typeof(StatutAbonne), Reader.GetString("statuts"));
                    abonnes.Email = Reader["email"].ToString();
                    abonness.Add(abonnes);
                }

                Reader.Close();

                return abonness;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
