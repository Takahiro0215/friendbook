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
    public partial class messagesFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
                int membreID = int.Parse(Session["MembreID"].ToString());

                lblMessage.Text = "Messages reçus";

                TableRow header = new TableRow();
                header.BackColor = Color.FromArgb(74, 144, 164); ;
                header.ForeColor = Color.White;

                header.Cells.Add(new TableCell { Text = "Titre" });
                header.Cells.Add(new TableCell { Text = "Envoyeur" });
                header.Cells.Add(new TableCell { Text = "Actions" });

                tabMessages.Rows.Add(header);

                SqlConnection mycon = new SqlConnection(
                    "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;Integrated Security=True"
                );
                mycon.Open();

                string sql = "SELECT Messages.MessageID, Messages.Titre, Messages.Nouveau, " +
                             "Membres.Username AS Envoyeur " +
                             "FROM Messages INNER JOIN Membres " +
                             "ON Messages.Envoyeur = Membres.MembreID " +
                             "WHERE Messages.Receveur = @id";

                SqlCommand mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@id", membreID);

                SqlDataReader myrder = mycmd.ExecuteReader();

                int nbMessages = 0;

                while (myrder.Read())
                {
                    TableRow row = new TableRow();

                    if (myrder["Nouveau"].ToString() == "True")
                        row.CssClass = "new-msg";

                    row.Cells.Add(new TableCell { Text = myrder["Titre"].ToString() });
                    row.Cells.Add(new TableCell { Text = myrder["Envoyeur"].ToString() });

                    int msgID = Convert.ToInt32(myrder["MessageID"]);
                    string actions = $"<a href='lireMessageFriendbook.aspx?ID={msgID}'>Lire</a>" +
                                     $" | <a href='effacerMessageFriendbook.aspx?ID={msgID}'>Effacer</a>";

                    row.Cells.Add(new TableCell { Text = actions });

                    tabMessages.Rows.Add(row);
                    nbMessages++;
                }

                myrder.Close();
                mycon.Close();

                lblMessage.Text = $"Vous avez {nbMessages} message(s).";
            }
        }
    }
}