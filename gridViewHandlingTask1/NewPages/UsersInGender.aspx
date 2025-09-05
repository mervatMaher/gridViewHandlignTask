<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UsersInGender.aspx.cs" Inherits="gridViewHandlingTask.NewPages.UsersInGender" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

    <script type="text/javascript">
        const sGenderChartTitle = "<%= Resources.UsersInGender.lblGender %>";
        const sMale = "<%= Resources.UsersInGender.lblMale %>";
        const sFemale = "<%= Resources.UsersInGender.lblFemale %>";

        var sApisUrl = '<%= ConfigurationManager.AppSettings["ApisUrl"] %>';
    </script>

     <script src="/scripts/UsersInGender.js" type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%--Test Exeption --%>
    <asp:Label ID="lblGender" runat="server" />    
    <div>
          <canvas id="cGenderChart" width="400" height="400"></canvas>
         <asp:Button ID="btnBack" runat="server" onClick="btnBack_Click" Text="<%$ Resources:UserDetails, btnGoBack %>"/>

    </div>
  
</asp:Content>

