using Bibliotheque_Kommit.Modele;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotheque_Kommit.DAO
{
    public class LivreDao: Dao<Livre>
    {
        public LivreDao(MySqlConnection connection) :
            base(connection)
        {

        }
        public override int Add(Livre livre)
        {
            try
            {
                var sql = $"INSERT INTO livre (titre , auteur , maison_edition , date_d_edition , categories ," +
                    $"quantite ) VALUES ('{livre.Titre}', '{livre.Auteur}', '{livre.Maison_edition}', '{livre.Date_d_edition}', '{livre.Categorie}'," +
                    $" '{livre.Quantite}');";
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
        public override int Update(Livre livre)
        {
            try
            {
                var sql = $"UPDATE livre SET quantite = '{livre.Quantite}', disponible = '{livre.Disponible}'  WHERE id_livre = {livre.Id_livre};";

                Requete.CommandText = sql;
                var feed = Requete.ExecuteNonQuery();

                return feed > 0 ? 1 : 0;
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public override int Delete(Livre livre)
        {
            try
            {
                var sql = $"DELETE FROM livre WHERE id_livre = {livre.Id_livre};";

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
            var sql = "SELECT COUNT(*) FROM livre;";
            Requete.CommandText = sql;
            // ExecuteScalar retourne un object → on le convertit en int
            count = Convert.ToInt32(Requete.ExecuteScalar());

            return count;
            // count;
        }
        public override Livre Get(object id)
        {
            try
            {
                Livre livre = new Livre();

                var sql = $"SELECT * FROM livre WHERE id_livre = {id};";
                Requete.CommandText = sql;

                while (Reader.Read())
                {
                    livre.Id_livre = int.Parse(Reader["id_livre"].ToString());
                    livre.Titre = Reader["titre"].ToString();
                    livre.Auteur = Reader["auteur"].ToString();
                    livre.Maison_edition = Reader["maison_edition"].ToString();
                    livre.Date_d_edition = DateTime.Parse(Reader["Date_d_edition"].ToString());
                    livre.Categorie = Reader["categories"].ToString();
                    livre.Disponible = bool.Parse(Reader["diponible"].ToString());
                    livre.Quantite = int.Parse(Reader["quantite"].ToString());
                    break;
                }
                Reader.Close();

                return livre;

            }
            catch (Exception wa)
            {
                Console.WriteLine("Une erreur est survenue : " + wa.Message);
                return null;

            }

        }

        public override List<Livre> GetAll()
        {
            try
            {
                List<Livre> livres = new List<Livre>();

                var sql = "SELECT * FROM livre;";
                Requete.CommandText = sql;
                Reader = Requete.ExecuteReader();

                while (Reader.Read())
                {
                    var livre = new Livre();
                    livre.Id_livre = int.Parse(Reader["id_livre"].ToString());

                    livre.Titre = Reader["titre"].ToString();
                    livre.Auteur = Reader["auteur"].ToString();
                    livre.Maison_edition = Reader["maison_edition"].ToString();
                    livre.Date_d_edition = DateTime.Parse(Reader["Date_d_edition"].ToString());
                    livre.Categorie = Reader["categories"].ToString();
                    livre.Disponible = bool.Parse(Reader["diponible"].ToString());
                    livre.Quantite = int.Parse(Reader["quantite"].ToString());
                    livres.Add(livre);

                }

                Reader.Close();

                return livres;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue : " + ex.Message);
                return null;
            }

        }
    }
}
