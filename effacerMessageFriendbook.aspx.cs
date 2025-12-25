using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class effacerMessageFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int messageID = Convert.ToInt32(Request.QueryString["ID"]);

            SqlConnection mycon = new SqlConnection(
                "Data Source=(LocalDB)\\MSSQLLocalDB;" +
                "AttachDbFilename=C:\\Users\\takah\\source\\repos\\2025\\Automne\\420TW2TT\\Friendbook\\Friendbook\\App_Data\\FriendbookDB.mdf;" +
                "Integrated Security=True"
            );
            mycon.Open();

            string sql = "DELETE FROM Messages WHERE MessageID = @msgID";
            SqlCommand mycmd = new SqlCommand(sql, mycon);

            mycmd.Parameters.AddWithValue("@msgID", messageID);

            mycmd.ExecuteNonQuery();

            mycon.Close();

            Response.Redirect("messagesFriendbook.aspx");
        }
    }
}