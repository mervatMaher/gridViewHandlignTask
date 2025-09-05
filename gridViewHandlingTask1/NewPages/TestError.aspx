<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TestError.aspx.cs" Inherits="gridViewHandlingTask.NewPages.TestError" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
         <asp:Button ID="btnThrowError" runat="server" Text="Throw Error" OnClick="btnThrowError_Click" />
    </div>

</asp:Content>
