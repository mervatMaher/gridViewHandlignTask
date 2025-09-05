<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="gridViewHandlingTask._default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="defaultContainer">
        <h1>Hello From Default Page </h1>
        <a runat="server" href="~/NewPages/LogInPage.aspx">LogIn </a>
    </div>
      
</asp:Content>
