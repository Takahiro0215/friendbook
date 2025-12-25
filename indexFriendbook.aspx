<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="indexFriendbook.aspx.cs" Inherits="Friendbook.indexFriendbook" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Main</title>
    <link rel="stylesheet" href="mescss/index.css" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <h1>Kizuna Match</h1>
        </header>

        <div class="main-content">


            <div class="content-box">
                <h2>Vous êtes membre?</h2>
                <asp:Button ID="btnLogin" runat="server" OnClick="btnLogin_Click" Text="Login" />

                <div class="separator">ou</div>

                <h2>Créer un compte</h2>
                <asp:Button ID="btnInscrire" runat="server" OnClick="btnInscrire_Click" Text="S'inscrire" />
            </div>

        </div>

    </form>
</body>
</html>
