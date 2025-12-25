using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Friendbook
{
    public partial class rechercherFriendbook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false )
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
            elmt.Text = "-- Tous --";
            elmt.Value = "";
            elmt.Selected = true;
            lstRaison.Items.Add(elmt);

            lstRaison.Items.Add(new ListItem("Amour", "Amour"));
            lstRaison.Items.Add(new ListItem("Amitie", "Amitie"));
            lstRaison.Items.Add(new ListItem("Autres intérêts", "Autre"));
        }

        private void RemplirListEthnique()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "-- Tous --";
            elmt.Value = "";
            lstEthnique.Items.Add(elmt);

            lstEthnique.Items.Add(new ListItem("Asiatique", "Asiatique"));
            lstEthnique.Items.Add(new ListItem("Caucasien", "Caucasien"));
            lstEthnique.Items.Add(new ListItem("Africain", "Africain"));
            lstEthnique.Items.Add(new ListItem("Latino", "Latino"));
            lstEthnique.Items.Add(new ListItem("Arabe", "Arabe"));
            lstEthnique.Items.Add(new ListItem("Autre", "Autre"));
        }

        private void RemplirListAge()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "-- Tous --";
            elmt.Value = "";
            lstAge.Items.Add(elmt);

            lstAge.Items.Add(new ListItem("18-25", "18-25"));
            lstAge.Items.Add(new ListItem("26-35", "26-35"));
            lstAge.Items.Add(new ListItem("36-45", "36-45"));
            lstAge.Items.Add(new ListItem("46-55", "46-55"));
            lstAge.Items.Add(new ListItem("56+", "56+"));
        }

        private void RemplirListInterets()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "-- Tous --";
            elmt.Value = "";
            elmt.Selected = true;
            lstInteret.Items.Add(elmt);

            lstInteret.Items.Add(new ListItem("les hommes", "H"));
            lstInteret.Items.Add(new ListItem("les femmes", "F"));
            lstInteret.Items.Add(new ListItem("les hommes et femmes", "D"));
        }

        private void RemplirListSexes()
        {
            ListItem elmt = new ListItem();
            elmt.Text = "-- Tous --";
            elmt.Value = "";
            elmt.Selected = true;
            lstSexe.Items.Add(elmt);

            lstSexe.Items.Add(new ListItem("Homme", "H"));
            lstSexe.Items.Add(new ListItem("Femme", "F"));
        }

        protected void btnRechercher_Click(object sender, EventArgs e)
        {
            string sexe = lstSexe.SelectedValue;
            string interet = lstInteret.SelectedValue;
            string ag = lstAge.SelectedValue;
            string eth = lstEthnique.SelectedValue;
            string rai = lstRaison.SelectedValue;

            Response.Redirect("resultatsRechercheFriendbook.aspx?sexe=" + sexe + "&interet=" + interet + "&age=" + ag + "&eth=" + eth +  "&rai=" + rai);

        }
    }
}