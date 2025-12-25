using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class lireMessageFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
                int messageID = Convert.ToInt32(Request.QueryString["ID"]);

                SqlConnection mycon = new SqlConnection(
                    "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True"
                );
                mycon.Open();

                string sql =
                    "SELECT Messages.*, Membres.Username AS EnvoyeurName " +
                    "FROM Messages INNER JOIN Membres " +
                    "ON Messages.Envoyeur = Membres.MembreID " +
                    "WHERE Messages.MessageID = @id";

                SqlCommand mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@id", messageID);

                SqlDataReader dr = mycmd.ExecuteReader();

                if (dr.Read())
                {
                    lblTitre.Text = dr["Titre"].ToString();
                    lblEnvoyeur.Text = dr["EnvoyeurName"].ToString();
                    lblContenu.Text = dr["Contenu"].ToString();
                    lblDate.Text = dr["Date"].ToString();
                }
                dr.Close();

                sql = "UPDATE Messages SET Nouveau='False' WHERE MessageID=@id";
                mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@id", messageID);
                mycmd.ExecuteNonQuery();

                mycon.Close();
            }
        }

        protected void btnRetour_Click1(object sender, EventArgs e)
        {
            Response.Redirect("messagesFriendbook.aspx");
        }
    }
}