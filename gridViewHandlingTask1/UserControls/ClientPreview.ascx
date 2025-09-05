<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ClientPreview.ascx.cs" Inherits="gridViewHandlingTask.UserControls.ClientPreview" %>
<div class="GlobaClientDataContainer">
    
    <asp:Label ID="lblDetails" runat="server" 
        Text="<%$ Resources:ClientPreview, lblDetails%>"
        style="font-weight: bold; font-size: 24px;" 
        ></asp:Label>

    <div class="mainClientData">
        <div class="cpPerviewClientData">
            <div clss="cpNameContainer" style="margin-bottom : 10px;">
                <asp:Label ID="lblCpName" runat="server" CssClass="header" Text="<%$ Resources:ClientPreview, lblCpName%>" ></asp:Label>
                <asp:Label ID="lblCpClientName" runat="server" CssClass="cClientName" ></asp:Label>
            </div>       
           <div class="cpUserNameContainer">
               <asp:Label ID="lblCpUserName" runat="server" CssClass="header" Text="<%$ Resources:ClientPreview, lblUserName%>" ></asp:Label>
               <asp:Label ID="lblCpClientUserName" runat="server" CssClass="cClientUserName" ></asp:Label>
           </div>
            <div class="DateOfBirthCpConatainer">
                <asp:Label ID="lblCpDateOfBirth" runat="server" CssClass="header" Text="<%$ Resources:ClientPreview, lblDateOfBirth%>" ></asp:Label>
                <asp:Label ID="lblClientDateOfBirth" runat="server" CssClass="cClientDateOfBirth"></asp:Label>
            </div>         
           <div class="lblCpPhoneNumberContainer">
               <asp:Label ID="lblCpPnone" runat="server" CssClass="header" Text="<%$ Resources:ClientPreview, lblPhoneNumer%>" ></asp:Label>
               <asp:Label ID="lblClientPhoneNumber" runat="server" CssClass="cClientPhoneNum" ></asp:Label>
           </div>
            <div class="lblCpClientGenderContainer">
                <asp:Label ID="lblCpGender" runat="server" CssClass="header" Text="<%$ Resources:ClientPreview, lblGender%>" ></asp:Label>
                <asp:Label ID="lblClientGender" runat="server" CssClass="cClientGender" ></asp:Label>
            </div>

            <div class="lblCpClientTypeContainer">
                <asp:Label ID="lblCpType" runat="server" CssClass="header" Text="<%$ Resources:ClientPreview, lblUserType%>"   ></asp:Label>
                <asp:Label ID="lblClientType" runat="server" CssClass="cClientUserType" ></asp:Label>
            </div>
            <div class="lblCpLanguageContainer">
                <asp:Label ID="lblCpLanguage" runat="server" CssClass="header" Text="<%$ Resources:ClientPreview, lblLanguage%>"   ></asp:Label>
                <asp:Label ID="lblClientLanguage" runat="server" CssClass="cClientLanguage" ></asp:Label>
            </div>

        </div>


           <div class="ImageContainer">
               <div class="imageLabelAndUploadFileContainer">
                   <asp:Label ID="lblImage" runat="server" CssStyle="lblImage" Style="font-weight: bold;" Text="<%$ Resources:ClientPreview, lblImage%>" ></asp:Label>
                   <asp:FileUpload ID="fuUploadImage" runat="server" 
                       onchange="PreviewImageInCustomerUserPage(this)"
                       Text="<%$ Resources:ClientPreview, btnChooseFile%>" 
                       Visible="false"
                       />
               </div>
               
               <div class="imageWithButtonsContainer">
                   <asp:Image ID="imgUserImagePreview" runat="server"             
                       ClientIDMode="Static"
                       CssClass="singleImage"
                       style="width:70px; height: 70px; display: none;"
                       />
                   
                   <asp:Button ID="btnUpdateImage" runat="server" OnClick="vUpdateUserImage" 
                       Visible ="false" 
                       Text="<%$ Resources:ClientPreview, btnUpdateImage%>"  />
                   <asp:Button ID="btnDeleteImage" runat="server" OnClick="vDeleteUserImage" 
                       Visible ="false" Text="<%$ Resources:ClientPreview, btnDeleteImage%>" />
     </div>
    <br />
 
</div>
        <asp:Label ID="lblMessageNoImage" runat="server" Visible="false" ForeColor="Red"></asp:Label> 

        <asp:Label ID="lblNoUserMessage" runat="server" Visible="false"></asp:Label>

        <asp:Button ID="btnBack" runat="server" Text="Back" 
            Visible="false"
             OnClick="btnBack_Click"
              />
    </div>    
</div>





