<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LogInPage.aspx.cs" Inherits="gridViewHandlingTask.NewPages.LogInPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="/CssStyles/LogInStyle.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="LogInMainContainer">
         <div class="logInHeader">

             <asp:Label ID="lblHello" CssClass="helloLogIn" runat="server" Text="<%$ Resources:demo, lblHello%>" ></asp:Label>

             <asp:Label ID="lblHead" CssClass="headLogIn" runat="server" Text="<%$ Resources:demo, PLogIn%>" ></asp:Label>
         </div>
        
        <div class="LogInFormContainer">
     <%--UserNameField--%>
     <div class="userNameField">
         <asp:Label ID="lblUserNameLabelId" runat="server" 
             AssociatedControlID="tbUserName"     
           Text=" <%$ Resources:demo, lblUserName %>  "         
             >

         </asp:Label>

         <div class="userNameTextBox">
              <%--MaxLength="250"--%>
             <asp:TextBox ID="tbUserName" runat="server" />
             <asp:RequiredFieldValidator runat="server" ControlToValidate="tbUserName" 
                 ErrorMessage="<%$ Resources:demo, EmptyUserNameMessage %> " 
                 ForeColor="Red" ></asp:RequiredFieldValidator
                 >
         </div>
     </div>
      <%--PasswordField--%>
     <div class="passwordField">
         <asp:Label ID="lblPasswordLabelId" runat="server" 
             AssociatedControlID="tbPassword"
         Text=" <%$ Resources:demo, lblPassword %> "
             >
         </asp:Label>

         <div class="PasswordTextBox">
             <asp:TextBox ID="tbPassword" runat="server" TextMode="Password" >
             </asp:TextBox>
             <asp:RequiredFieldValidator runat="server" ControlToValidate="tbPassword" ErrorMessage="<%$ Resources:demo, EmptyPasswordMessage %>" ForeColor="Red"></asp:RequiredFieldValidator>
         </div>
     </div>

     <%--ButtonClick--%>
     <div class="clickButtonLogIn">
         <asp:Label ID="lblResultMessage" runat="server" ForeColor="Red" Visible="false" Text="<%$ Resources:demo, lblResultMessage %>" CssClass="result-Message"></asp:Label>
         <asp:Button ID="btnLoginButton" runat="server" OnClick="vLogIn" Text="<%$ Resources:demo, btnlogin %>" CssClass="Login-Button" />

     </div>

 </div>
    </div>
   
  
</asp:Content>
