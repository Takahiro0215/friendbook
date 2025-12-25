<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="loginFriendbook.aspx.cs" Inherits="Friendbook.loginFriendbook" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Login</title>
    <link rel="stylesheet" href="mescss/login.css" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login">
    <div class="image-side">
    </div>

    <div class="form-side">
        <h1>Login</h1>

        <div>
            <asp:Label ID="lblUsername" runat="server" Text="Username : "></asp:Label>
            <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="lblMotdepasse" runat="server" Text="Mot de passe : "></asp:Label>
            <asp:TextBox ID="txtMotdepasse" runat="server" TextMode="Password"></asp:TextBox>
        </div>

        <div>
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
        </div>

        <div>
            <asp:Label ID="lblErreur" ForeColor="Red" runat="server"></asp:Label>
        </div>
    </div>
</div>

    </form>
</body>
</html>
