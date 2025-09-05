<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ErrorPage.aspx.cs" Inherits="gridViewHandlingTask.NewPages.ErrorPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 
        <div style="margin: 50px; font-family: Arial;">
            <h2 style="color: red;">An unexpected error occurred.</h2>
            <p>
                We apologize for the inconvenience. Our technical team has been notified.
            </p>
        <asp:Button ID="btnBack" runat="server" Text="<%$ Resources:UserDetails, btnGoBack %>" 
           onClick="btnBack_Click"
            CausesValidation="false" 
          />
        </div>
</asp:Content>
