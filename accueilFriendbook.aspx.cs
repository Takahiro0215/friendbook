using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class accueilFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMessage.Text = "Bienvenue " + Session["Username"].ToString();
        }

        protected void btnRechercher_Click(object sender, EventArgs e)
        {
            Response.Redirect("rechercherFriendbook.aspx");
        }

        protected void btnMessages_Click(object sender, EventArgs e)
        {
            Response.Redirect("messagesFriendbook.aspx");
        }

        protected void btnEnvoyer_Click(object sender, EventArgs e)
        {
            Response.Redirect("composerMessageFriendbook.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Response.Redirect("indexFriendbook.aspx");
        }
    }
}