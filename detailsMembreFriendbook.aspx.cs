using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class detailsMembreFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(IsPostBack == false)
            {
                int idTransfere = Convert.ToInt32(Request.QueryString["IDtransfere"]);

                SqlConnection mycon = new SqlConnection(
                    "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True");
                mycon.Open();

                string sql = "SELECT Username, Sexe, Interet, Age, Ethnique, Raison " +
                             "FROM Membres WHERE MembreID=@id";

                SqlCommand mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@id", idTransfere);

                SqlDataReader myrder = mycmd.ExecuteReader();

                if (myrder.Read())
                {
                    lblUsername.Text = myrder["Username"].ToString();
                    lblSexe.Text = myrder["Sexe"].ToString();
                    lblInteret.Text = myrder["Interet"].ToString();
                    lblAge.Text = myrder["Age"].ToString();
                    lblEthnique.Text = myrder["Ethnique"].ToString();
                    lblRaison.Text = myrder["Raison"].ToString();
                }

                myrder.Close();
                mycon.Close();
            }
        }

        protected void btnMessage_Click(object sender, EventArgs e)
        {
            Response.Redirect("composerMessageFriendbook.aspx?IDtransfere=" + Request.QueryString["IDtransfere"]);

        }

        protected void btnRetour_Click(object sender, EventArgs e)
        {
            string sexe = Request.QueryString["sexe"];
            string interet = Request.QueryString["interet"];
            string ag = Request.QueryString["age"];
            string eth = Request.QueryString["eth"];
            string rai = Request.QueryString["rai"];

            Response.Redirect("resultatsRechercheFriendbook.aspx?sexe=" + sexe + "&interet=" + interet + "&age=" + ag + "&eth=" + eth + "&rai=" + rai);
        }
    }
}