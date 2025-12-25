<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="messagesFriendbook.aspx.cs" Inherits="Friendbook.messagesFriendbook" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta charset="utf-8" />
<title>Messages reçus</title>
<link rel="stylesheet" href="mescss/messages.css" type="text/css" />


</head>
<body>
    <form id="form1" runat="server">

        <h1 style="text-align:center;">Boîte de réception</h1>
        <h3 style="text-align:center;">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </h3>
        <div class="inbox-frame">
            <asp:Table ID="tabMessages" runat="server"></asp:Table>
        </div>

        <a href="accueilFriendbook.aspx" class="back">Retour à l'accueil</a>

    </form>
</body>
</html>
