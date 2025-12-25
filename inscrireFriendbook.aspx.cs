using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class inscrireFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack == false)
            {
                RemplirListSexes();
                RemplirListInterets();
                RemplirListAge();
                RemplirListEthnique();
                RemplirListRaison();
            }
        }

        private void RemplirListRaison()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "Amour";
            elmt.Value = "Amour";
            lstRaison.Items.Add(elmt);

            lstRaison.Items.Add(new ListItem("Amitie", "Amitie"));
            lstRaison.Items.Add(new ListItem("Autres intérêts", "Autre"));
        }

        private void RemplirListEthnique()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "Asiatique";
            elmt.Value = "Asiatique";
            lstEthnique.Items.Add(elmt);

            lstEthnique.Items.Add(new ListItem("Europeen", "Europeen"));
            lstEthnique.Items.Add(new ListItem("Africain", "Africain"));
            lstEthnique.Items.Add(new ListItem("Latino", "Latino"));
            lstEthnique.Items.Add(new ListItem("Arabe", "Arabe"));
            lstEthnique.Items.Add(new ListItem("Autre", "Autre"));

        }

        private void RemplirListAge()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "18-25";
            elmt.Value = "18-25";
            lstAge.Items.Add(elmt);

            lstAge.Items.Add(new ListItem("26-35", "26-35"));
            lstAge.Items.Add(new ListItem("36-45", "36-45"));
            lstAge.Items.Add(new ListItem("46-55", "46-55"));
            lstAge.Items.Add(new ListItem("56+", "56+"));
        }

        private void RemplirListInterets()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "les hommes";
            elmt.Value = "H";
            lstInteret.Items.Add(elmt);

            lstInteret.Items.Add(new ListItem("les femmes", "F"));
            lstInteret.Items.Add(new ListItem("les hommes et femmes", "D"));
        }

        private void RemplirListSexes()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "Homme";
            elmt.Value = "H";
            lstSexe.Items.Add(elmt);

            lstSexe.Items.Add(new ListItem("Femme", "F"));
        }

        protected void btnInscrire_Click(object sender, EventArgs e)
        {
            string unSaisi = txtUsername.Text.Trim();
            string emailSaisi = txtEmail.Text.Trim();
            DateTime naisSaisi = Convert.ToDateTime(txtNaissance.Text.Trim());
            string mdpSaisi = txtMotdepasse.Text.Trim();
            string mdp2Saisi = txtMotdepasse2.Text.Trim();
            string sexeChoisi = lstSexe.SelectedValue;
            string interetChoisi = lstInteret.SelectedValue;
            string ageChoisi = lstAge.SelectedValue;
            string ethChoisi = lstEthnique.SelectedValue;
            string raisonChoisie = lstRaison.SelectedValue;

            if (mdpSaisi != mdp2Saisi)
            {
                lblErreur.Text = "Les mots de passe ne correspondent pas. Veuillez réessayer.";
                return;
            }

            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True");
            mycon.Open();

            string sql = "SELECT Email FROM Membres WHERE Email = @email";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            mycmd.Parameters.AddWithValue("@email", emailSaisi);

            SqlDataReader myrder = mycmd.ExecuteReader();

            if (myrder.Read() == true)
            {
                lblErreur.Text = "Cet email est deja utilise. Veuillez en choisir un autre.";
                myrder.Close();
                mycon.Close();
                return;
            } else
            {
                myrder.Close();

                sql = "INSERT INTO Membres (Username, Email, Motdepasse, Naissance, Sexe, Interet, Age, Ethnique, Raison) ";
                sql += "VALUES (@username, @email, @mdp, @nais, @sexe, @interet, @age, @eth, @rai)";
                mycmd = new SqlCommand(sql, mycon);

                mycmd.Parameters.AddWithValue("@username", unSaisi);
                mycmd.Parameters.AddWithValue("@email", emailSaisi);
                mycmd.Parameters.AddWithValue("@mdp", mdpSaisi);
                mycmd.Parameters.AddWithValue("@nais", naisSaisi);
                mycmd.Parameters.AddWithValue("@sexe", sexeChoisi);
                mycmd.Parameters.AddWithValue("@interet", interetChoisi);
                mycmd.Parameters.AddWithValue("@age", ageChoisi);
                mycmd.Parameters.AddWithValue("@eth", ethChoisi);
                mycmd.Parameters.AddWithValue("@rai", raisonChoisie);
                mycmd.ExecuteNonQuery();
                mycon.Close();

                Response.Redirect("indexFriendbook.aspx");
            }
        }

        protected void btnEffacer_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtEmail.Text = "";
            txtNaissance.Text = "";
            txtMotdepasse.Text = "";
            txtMotdepasse2.Text = "";
            lblErreur.Text = "";
            lstSexe.ClearSelection();
            lstInteret.ClearSelection();
            lstAge.ClearSelection();
            lstEthnique.ClearSelection();
            lstRaison.ClearSelection();
        }
    }
}