<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="resultatsRechercheFriendbook.aspx.cs" Inherits="Friendbook.resultatsRechercheFriendbook" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Résultats</title>
    <link rel="stylesheet" href="mescss/resultats.css" type="text/css" />
</head>
<body>

<form id="form1" runat="server">

    <div class="container">
        <h1>Résultats de recherche</h1>

        <asp:Table ID="tabResultats" runat="server" CssClass="table"></asp:Table>

        <asp:Button ID="btnRetour" runat="server" Text="← Retour" CssClass="btn" OnClick="btnRetour_Click" />

        <asp:Label ID="lblErreur" runat="server" ForeColor="Red"></asp:Label>
    </div>

</form>

</body>
</html>