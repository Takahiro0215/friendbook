<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="rechercherFriendbook.aspx.cs" Inherits="Friendbook.rechercherFriendbook" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Recherche</title>
    <link rel="stylesheet" href="mescss/rechercher.css" type="text/css" />
</head>
<body>

<form id="form1" runat="server">

    <div class="search-container">

        <h1>Recherche de membres</h1>

        <div class="field">
            <label>Sexe :</label>
            <asp:DropDownList ID="lstSexe" runat="server"></asp:DropDownList>
        </div>

        <div class="field">
            <label>Intérêt :</label>
            <asp:DropDownList ID="lstInteret" runat="server"></asp:DropDownList>
        </div>

         <div class="field">
            <label>Catégorie d’âge :</label>
            <asp:DropDownList ID="lstAge" runat="server"></asp:DropDownList>
        </div>

        <div class="field">
            <label>Groupe ethnique :</label>
            <asp:DropDownList ID="lstEthnique" runat="server"></asp:DropDownList>
        </div>

        <div class="field">
            <label>Raison :</label>
            <asp:DropDownList ID="lstRaison" runat="server"></asp:DropDownList>
        </div>

        <asp:Button ID="btnRechercher" runat="server" Text="Rechercher" CssClass="btn" OnClick="btnRechercher_Click" />

        <asp:Label ID="lblErreur" runat="server" ForeColor="Red"></asp:Label>
    </div>

</form>

</body>
</html>
