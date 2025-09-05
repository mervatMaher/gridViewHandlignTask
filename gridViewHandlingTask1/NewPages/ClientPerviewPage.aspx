<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ClientPerviewPage.aspx.cs" Inherits="gridViewHandlingTask.NewPages.ClientPerviewPage" %>
<%@ Register Src="~/UserControls/ClientPreview.ascx" TagName="ClientPreview" TagPrefix="cb"%>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link href="/CssStyles/mainClientDataStyle.css" rel="stylesheet" type="text/css" />
      <script src="/scripts/PhoneNumberValidationScript.js" type="text/javascript"></script>
            <script src="/scripts/AddUserFormScript.js" type="text/javascript"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <cb:ClientPreview ID="ucClientPreviewControl" runat="server" />
</asp:Content>
