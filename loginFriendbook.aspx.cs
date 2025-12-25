using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class loginFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string unSaisi = txtUsername.Text.Trim();
            string mdpSaisi = txtMotdepasse.Text.Trim();

            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True");
            mycon.Open();

            string sql = "SELECT MembreID, Username FROM Membres WHERE ";
            sql += "Username=@username AND Motdepasse=@mdp";
            SqlCommand mycmd = new SqlCommand(sql, mycon);

            mycmd.Parameters.AddWithValue("@username", unSaisi);
            mycmd.Parameters.AddWithValue("@mdp", mdpSaisi);

            SqlDataReader myrder = mycmd.ExecuteReader();

            if (myrder.Read() == true)
            {
                Session["Username"] = myrder["Username"];
                Session["MembreID"] = myrder["MembreID"];
                myrder.Close();
                mycon.Close();
                Response.Redirect("accueilFriendbook.aspx");
            }
            else
            {
                lblErreur.Text = "Username ou Mot de passe invalide, Essayez de nouveau";
                myrder.Close();
                mycon.Close();
            }
        }
    }
}