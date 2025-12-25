using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class resultatsRechercheFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
                string sexeChoisi = Request.QueryString["sexe"];
                string interetChoisi = Request.QueryString["interet"];
                string ag = Request.QueryString["age"];
                string eth = Request.QueryString["eth"];
                string rai = Request.QueryString["rai"];

                TableRow maligne = new TableRow();
                maligne.BackColor = Color.Maroon;
                maligne.ForeColor = Color.White;

                TableCell macell = new TableCell();
                macell.Text = "Username";
                maligne.Cells.Add(macell);

                macell = new TableCell();
                macell.Text = "Sexe";
                maligne.Cells.Add(macell);

                macell = new TableCell();
                macell.Text = "Intérêt";
                maligne.Cells.Add(macell);

                macell = new TableCell();
                macell.Text = "Action";
                maligne.Cells.Add(macell);

                tabResultats.Rows.Add(maligne);

                SqlConnection mycon = new SqlConnection(
                "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True");

                mycon.Open();

                string sql = "SELECT MembreID, Username, Sexe, Interet, Age, Ethnique, Raison FROM Membres WHERE 1=1 ";

                SqlCommand mycmd = new SqlCommand();
                mycmd.Connection = mycon;

                if (!string.IsNullOrEmpty(sexeChoisi))
                {
                    sql += " AND Sexe = @sx";
                    mycmd.Parameters.AddWithValue("@sx", sexeChoisi);
                }

                if (!string.IsNullOrEmpty(interetChoisi))
                {
                    sql += " AND Interet = @int";
                    mycmd.Parameters.AddWithValue("@int", interetChoisi);
                }

                if (!string.IsNullOrEmpty(ag))
                {
                    sql += " AND Age = @ag";
                    mycmd.Parameters.AddWithValue("@ag", ag);
                }

                if (!string.IsNullOrEmpty(eth))
                {
                    sql += " AND Ethnique = @eth";
                    mycmd.Parameters.AddWithValue("@eth", eth);
                }

                if (!string.IsNullOrEmpty(rai))
                {
                    sql += " AND Raison = @rai";
                    mycmd.Parameters.AddWithValue("@rai", rai);
                }

                mycmd.CommandText = sql;
                SqlDataReader myrder = mycmd.ExecuteReader();

                int nbTrouves = 0;

                while (myrder.Read())
                {
                    nbTrouves++;

                    maligne = new TableRow();

                    macell = new TableCell();
                    macell.Text = myrder["Username"].ToString();
                    maligne.Cells.Add(macell);

                    macell = new TableCell();
                    macell.Text = myrder["Sexe"].ToString();
                    maligne.Cells.Add(macell);

                    macell = new TableCell();
                    macell.Text = myrder["Interet"].ToString();
                    maligne.Cells.Add(macell);

                    int idTransfere = Convert.ToInt32(myrder["MembreID"]);

                    macell = new TableCell();
                    macell.Text = "<a href='detailsMembreFriendbook.aspx?IDtransfere=" + idTransfere + "&sexe=" + sexeChoisi + "&interet=" + interetChoisi  + "&age=" + ag + "&eth=" + eth + "&rai=" + rai + "'>Détails</a>";;
                    macell.Text += " | <a href='composerMessageFriendbook.aspx?IDtransfere=" + idTransfere + "'>Envoyer un message</a>";
                    maligne.Cells.Add(macell);

                    tabResultats.Rows.Add(maligne);
                }

                myrder.Close();
                mycon.Close();

                if (nbTrouves == 0)
                {
                    lblErreur.Text = "Aucun membre trouvé.";
                }
            }
        }

        protected void btnRetour_Click(object sender, EventArgs e)
        {
            Response.Redirect("rechercherFriendbook.aspx");
        }
    }
}