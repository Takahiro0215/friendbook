<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="lireMessageFriendbook.aspx.cs" Inherits="Friendbook.lireMessageFriendbook" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Lire le message</title>
    <link rel="stylesheet" href="mescss/lireMessage.css" type="text/css" />
</head>

<body>
<form id="form1" runat="server">

<div class="container">
    <h1>Message reçu</h1>

    <table>
        <tr>
            <td class="label">Envoyeur :</td>
            <td class="value"><asp:Label ID="lblEnvoyeur" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Date :</td>
            <td class="value"><asp:Label ID="lblDate" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Titre :</td>
            <td class="value"><asp:Label ID="lblTitre" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="label">Message :</td>
            <td class="value"><asp:Label ID="lblContenu" runat="server"></asp:Label></td>
        </tr>
    </table>
</div>
    <div class="btn-wrapper">
        <asp:Button ID="btnRetour" CssClass="btn" runat="server" 
        Text="← Retour à la boîte de réception" 
        OnClick="btnRetour_Click1" />\
    </div>

</form>
</body>
</html>