<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="detailsMembreFriendbook.aspx.cs" Inherits="Friendbook.detailsMembreFriendbook" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Détails du membre</title>
    <link rel="stylesheet" href="mescss/detailsMembre.css" />
</head>
<body>
<form id="form1" runat="server">

<div class="container">
    <h1>Profil du membre</h1>

    <div class="table-box">
    <table>
        <tr>
            <td class="label">Nom d'utilisateur :</td>
            <td class="value"><asp:Label ID="lblUsername" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Sexe :</td>
            <td class="value"><asp:Label ID="lblSexe" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Intérêt :</td>
            <td class="value"><asp:Label ID="lblInteret" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Âge :</td>
            <td class="value"><asp:Label ID="lblAge" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Groupe ethnique :</td>
            <td class="value"><asp:Label ID="lblEthnique" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Raison :</td>
            <td class="value"><asp:Label ID="lblRaison" runat="server"></asp:Label></td>
        </tr>
    </table>
    </div>

    <div class="actions">
        <asp:Button ID="btnMessage" runat="server" Text="Envoyer un message"
                    CssClass="btn" OnClick="btnMessage_Click" />

        <asp:Button ID="btnRetour" runat="server" Text="Retour aux résultats"
                    CssClass="btn-secondary" OnClick="btnRetour_Click" />
    </div>
</div>

</form>
</body>
</html>
