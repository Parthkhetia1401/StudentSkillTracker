<%@ Page Language="C#" 
    MasterPageFile="~/Site1.Master"
    AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="GandmaroKA.Login" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<h2>Login</h2>

<div class="card">

    Username:
    <asp:TextBox ID="txtUser" runat="server" />

    Password:
    <asp:TextBox ID="txtPass" runat="server" TextMode="Password" />

    <asp:Button ID="btnLogin"
        runat="server"
        Text="Login"
        OnClick="btnLogin_Click" />

    <asp:Label ID="lblMsg"
        runat="server"
        ForeColor="Red" />

</div>

</asp:Content>
