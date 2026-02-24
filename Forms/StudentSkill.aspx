<%@ Page Language="C#" 
    MasterPageFile="~/Site1.Master"
    AutoEventWireup="true"
    CodeBehind="StudentSkill.aspx.cs"
    Inherits="GandmaroKA.StudentSkill" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<h2>Assign Skill to Student</h2>

<div class="card">

    Student:
    <asp:DropDownList ID="ddlStudent" runat="server" />

    Skill:
    <asp:DropDownList ID="ddlSkill" runat="server" />

    Level:
    <asp:DropDownList ID="ddlLevel" runat="server">
        <asp:ListItem>Beginner</asp:ListItem>
        <asp:ListItem>Intermediate</asp:ListItem>
        <asp:ListItem>Advanced</asp:ListItem>
    </asp:DropDownList>

    <asp:Button ID="btnAssign"
        runat="server"
        Text="Assign Skill"
        OnClick="btnAssign_Click" />

</div>

<asp:GridView ID="GridView1"
    runat="server"
    AutoGenerateColumns="true">
</asp:GridView>

</asp:Content>
