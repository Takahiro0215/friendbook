using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class indexFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("loginFriendbook.aspx");
        }

        protected void btnInscrire_Click(object sender, EventArgs e)
        {
            Response.Redirect("inscrireFriendbook.aspx");
        }
    }
}