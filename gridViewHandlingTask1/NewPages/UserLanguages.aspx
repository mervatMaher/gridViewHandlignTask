<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserLanguages.aspx.cs" Inherits="gridViewHandlingTask.NewPages.UserLanguages" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

        <script type="text/javascript">
        const sLanguageChartTitle = "<%= Resources.UserLanguages.btnLanguage %>";
            const sUserLanguage = "<%= Resources.UserLanguages.lblLanguage %>";

            const sArabicLang = "<%= Resources.ClientPreview.lblClientLanguageArabic %>"; 
            const sEnglishLang = "<%= Resources.ClientPreview.lblClientLanguageEnglish %>";
            const sMathLang = "<%= Resources.ClientPreview.lblClientLanguageMath %>";

            var sApisUrl = '<%= ConfigurationManager.AppSettings["ApisUrl"] %>';
        </script>
    <script src="/scripts/UsersLanguages.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <div class="chartContainer">
         <canvas id="userLanguageChart" width="400" height="400"></canvas>
         <asp:Button ID="btnBack" runat="server" onClick="btnBack_Click" Text="<%$ Resources:UserDetails, btnGoBack %>" />
       </div>
       

</asp:Content>
