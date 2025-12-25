<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="composerMessageFriendbook.aspx.cs" Inherits="Friendbook.composerMessageFriendbook" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Nouveau Message</title>
    <link rel="stylesheet" href="mescss/composerMessage.css" type="text/css" />


</head>
<body>
    <form id="form1" runat="server">

        <h1>Friendbook – Messagerie</h1>
        <h2>Nouveau Message</h2>
        <hr />

        <table>
            <tr>
                <td>Destinataire :</td>
                <td>
                    <asp:DropDownList ID="cboDestinataire" CssClass="boite" runat="server"></asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td>Sujet :</td>
                <td>
                    <asp:TextBox ID="txtSujet" CssClass="boite" runat="server"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td>Message :</td>
                <td>
                    <asp:TextBox ID="txtMessage" CssClass="zoneMessage" TextMode="MultiLine" runat="server"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td>
                    <asp:Button ID="btnEnvoyer" CssClass="bouton" Text="Envoyer" runat="server" OnClick="btnEnvoyer_Click" />
                </td>
                <td>
                    <asp:Button ID="btnAnnuler" CssClass="bouton" Text="Annuler" runat="server" OnClick="btnAnnuler_Click" />
                </td>
            </tr>
        </table>

    </form>
</body>
</html>
