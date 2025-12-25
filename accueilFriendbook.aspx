<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="accueilFriendbook.aspx.cs" Inherits="Friendbook.accueilFriendbook" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Accueil</title>
    <link rel="stylesheet" href="mescss/accueil.css" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="accueil-container">

            <asp:Label ID="lblMessage" CssClass="bienvenue" runat="server"></asp:Label>

            <div class="menu-box">

                <asp:Button ID="btnRechercher" CssClass="menu-btn btn-search" runat="server"
                    Text="🔍 Rechercher" OnClick="btnRechercher_Click" />
                
                <asp:Button ID="btnMessages" CssClass="menu-btn btn-messages" runat="server"
                    Text="✉️ Messages Reçus" OnClick="btnMessages_Click" />

                <asp:Button ID="btnEnvoyer" CssClass="menu-btn btn-newmessage" runat="server"
                    Text="📩 Envoyer un message" OnClick="btnEnvoyer_Click" />

                <asp:Button ID="btnLogout" CssClass="menu-btn logout" runat="server"
                    Text="🚪 Déconnexion" OnClick="btnLogout_Click" />

            </div>


        </div>

    </form>
</body>
</html>
