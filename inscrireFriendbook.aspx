<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="inscrireFriendbook.aspx.cs" Inherits="Friendbook.inscrireFriendbook" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>S'inscrire</title>
    <link rel="stylesheet" href="mescss/inscrire.css" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="content-box">
            <h1>S'inscrire</h1>

            <table>

                <tr>
                    <td>Username : </td>
                    <td>
                        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox></td>
                </tr>

                <tr>
                    <td>Email : </td>
                    <td>
                        <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox></td>
                </tr>

                <tr>
                    <td>Date de Naissance : </td>
                    <td>
                        <asp:TextBox ID="txtNaissance" TextMode="Date" runat="server"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td>Je suis : </td>
                    <td>
                        <asp:RadioButtonList ID="lstSexe" runat="server" RepeatDirection="Horizontal"></asp:RadioButtonList>
                    </td>
                </tr>

                <tr>
                    <td>Je suis intéressé(e) par : </td>
                    <td>
                        <asp:ListBox ID="lstInteret" runat="server" Height="55px"></asp:ListBox>
                    </td>
                </tr>

                <tr>
                    <td>Catégorie d’âge :</td>
                    <td>
                        <asp:DropDownList ID="lstAge" runat="server"></asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>Groupe ethnique :</td>
                    <td>
                        <asp:DropDownList ID="lstEthnique" runat="server"></asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>Raison :</td>
                    <td>
                        <asp:DropDownList ID="lstRaison" runat="server"></asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>Mot de passe : </td>
                    <td>
                        <asp:TextBox ID="txtMotdepasse" TextMode="Password" runat="server"></asp:TextBox>
                    </td>
                </tr>


                <tr>
                    <td>Confirmer Mot de passe : </td>
                    <td>
                        <asp:TextBox ID="txtMotdepasse2" TextMode="Password" runat="server"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Button ID="btnInscrire" OnClick="btnInscrire_Click" runat="server" Text="S'nscrire" />
                    </td>
                    <td>
                         <asp:Button ID="btnEffacer" OnClick="btnEffacer_Click" runat="server" Text="Recommencer" CssClass="bouton" />
                    </td>
                  </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblErreur" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label> 
                    </td>
                </tr>

            </table>
        </div>
    </form>
</body>
</html>
