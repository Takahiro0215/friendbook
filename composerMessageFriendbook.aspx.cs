using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class composerMessageFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {

                if (Request.QueryString["IDtransfere"] != null)
                {
                    int destinataireID = int.Parse(Request.QueryString["IDtransfere"]);
                    Session["DestinataireFixe"] = destinataireID;

                    afficherDestinataireFixe(destinataireID);

                    cboDestinataire.Visible = false;
                }
                else
                {
                    Session["DestinataireFixe"] = null;

                    RemplirListeDestinataires();
                }
            }
        }

        private void afficherDestinataireFixe(int id)
        {
            SqlConnection mycon = new SqlConnection(
                "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True");

            mycon.Open();

            string sql = "SELECT Username FROM Membres WHERE MembreID=@id";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            mycmd.Parameters.AddWithValue("@id", id);

            SqlDataReader myrder = mycmd.ExecuteReader();

            if (myrder.Read())
            {
                Label lbl = new Label();
                lbl.Text = "<b>" + myrder["Username"].ToString() + "</b><br/><br/>";
                form1.Controls.AddAt(2, lbl);
            }

            myrder.Close();
            mycon.Close();
        }

        private void RemplirListeDestinataires()
        {
            cboDestinataire.Items.Add(new ListItem("Choisir un destinataire", "0"));

            SqlConnection mycon = new SqlConnection(
                "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True");

            mycon.Open();
            string sql = "SELECT MembreID, Username FROM Membres ORDER BY Username";

            SqlCommand mycmd = new SqlCommand(sql, mycon);
            SqlDataReader myreader = mycmd.ExecuteReader();

            while (myreader.Read())
            {
                string text = myreader["Username"].ToString();
                string value = myreader["MembreID"].ToString();

                cboDestinataire.Items.Add(new ListItem(text, value));
            }

            myreader.Close();
            mycon.Close();
        }

        protected void btnEnvoyer_Click(object sender, EventArgs e)
        {
            string sujet = txtSujet.Text.Trim();
            string contenu = txtMessage.Text.Trim();

            int envoyeur = int.Parse(Session["MembreID"].ToString());
            int receveur;

            if (Session["DestinataireFixe"] != null)
            {
                receveur = (int)Session["DestinataireFixe"];
            }
            else
            {

                receveur = int.Parse(cboDestinataire.SelectedValue);
            }

            SqlConnection mycon = new SqlConnection(
                "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True");

            mycon.Open();

            string sql = "INSERT INTO Messages (Titre, Contenu, Date, Envoyeur, Receveur, Nouveau) " +
                         "VALUES (@tit, @cont, @dat, @env, @rec, 'True')";

            SqlCommand mycmd = new SqlCommand(sql, mycon);
            mycmd.Parameters.AddWithValue("@tit", sujet);
            mycmd.Parameters.AddWithValue("@cont", contenu);
            mycmd.Parameters.AddWithValue("@dat", DateTime.Now);
            mycmd.Parameters.AddWithValue("@env", envoyeur);
            mycmd.Parameters.AddWithValue("@rec", receveur);

            mycmd.ExecuteNonQuery();
            mycon.Close();

            Response.Redirect("messagesFriendbook.aspx");
        }

        protected void btnAnnuler_Click(object sender, EventArgs e)
        {
            Response.Redirect("accueilFriendbook.aspx");
        }
    }
}
