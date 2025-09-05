<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddClientForm.aspx.cs" Inherits="gridViewHandlingTask.NewPages.AddClientForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="/CssStyles/AddClientFormStyle.css" rel="stylesheet" type="text/css" />
      <script src="/scripts/PhoneNumberValidationScript.js" type="text/javascript"></script>
          <script src="/scripts/AddUserFormScript.js" type="text/javascript"></script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="AddOrEditMainContainer">
        <asp:Label ID="lblAddOrEdit"  style="font-weight: bold; font-size: 24px;" 
            runat="server"
            Text="<%$ Resources:AddClientForm, lblAddOrEdit %>"></asp:Label>
     <%--   <h3>Add Or Edit Spacific Client :- </h3>--%>
        <div class="formAddClientContainer">
            <%--Add Image For User --%>
            <div class="ImageContainer" style="display: flex; align-items: center; justify-content: space-between;"  >
                <div class="imageLabelAndUploadFileContainer">                           
                <asp:Label ID="lblImage" CssClass="lblImageContainer" runat="server" Text= "<%$ Resources:ClientPreview, lblImage %> " > </asp:Label>
                <asp:FileUpload ID="fuUploadImage" runat="server" onchange="PreviewImage(this)" />           
                </div>

                <div id="imageWithButtonsContainer"  class="imageWithButtonsContainer">
                      <asp:Image ID="imgUserImage" runat="server" 
                          CssClass="singleImage"
                          style=" width:100px; height: 100px;  display: none; margin-top: 10px; margin-right: 10px; "
                          ClientIDMode="Static" />
                </div>
            </div>


            <%--Add Client Name--%>
            <div class="NameFieldContainer">  

                <asp:Label runat="server" Text="<%$ Resources: ClientPreview, lblCpName %> " ></asp:Label> 
                <asp:TextBox ID="tbAddNewNameForUser" runat="server" MaxLength="250"></asp:TextBox>
                <br />
                <asp:RequiredFieldValidator  runat="server" ControlToValidate="tbAddNewNameForUser" 
                    ForeColor="Red" ErrorMessage="<%$ Resources:AddClientForm, lblMessageClientName %>"
                
                    ></asp:RequiredFieldValidator>
                         
            </div>
            <%--Add UserName--%>
            <div class="UserNameFieldContainer">
                <asp:Label runat="server" Text="<%$ Resources: ClientPreview, lblUserName %> "></asp:Label> 
                <asp:TextBox ID="tbAddUserNameForUser" runat="server" MaxLength="250" ></asp:TextBox>
                <br />
                <asp:RequiredFieldValidator  runat="server" 
                    ControlToValidate="tbAddUserNameForUser" ForeColor="Red" 
                    ErrorMessage="<%$ Resources:AddClientForm, lblMessageClientUserName %> "
              
                    ></asp:RequiredFieldValidator>                             
           <br />
                <asp:Label ID="lblMessageExistUserName" runat="server" ForeColor="Red" Visible="false"></asp:Label>
            </div>
            <%--Add Date Of Birth --%>
            <div class="dateOfBirthContainer">
                  <asp:Label runat="server" Text="<%$ Resources:ClientPreview, lblDateOfBirth %> " ></asp:Label> 
                <asp:TextBox ID="tbAddDateOfBirthForUser" MaxLength="250" runat="server" TextMode="Date" ></asp:TextBox>       
                <br />
              
                <asp:RequiredFieldValidator  runat="server" 
                    ControlToValidate="tbAddDateOfBirthForUser" ForeColor="Red" 
                    ErrorMessage="<%$ Resources:AddClientForm, lblReqDateOfBirth %>"
                 
                    ></asp:RequiredFieldValidator>
                <br />
                <asp:Label ID="lblMessageNewDateOfBirth" runat="server" ForeColor="Red" Visible="false"></asp:Label>
            </div>

            <%--Add GenderList--%>
            <div class="GenderListcontainer">
                 <asp:Label runat="server" Text="<%$ Resources:ClientPreview, lblGender %> "></asp:Label> 
                <asp:DropDownList ID="ddlAddGenderForUser" runat="server">                  
                </asp:DropDownList>
                <br />
                <asp:RequiredFieldValidator  runat="server" ControlToValidate="ddlAddGenderForUser" 
                    ForeColor="Red" ErrorMessage="<%$ Resources:AddClientForm, lblMustSelectGender %>"
                
                    ></asp:RequiredFieldValidator>
            </div>
            <%--Add Language From DropDown List--%>
            <div class="LanguageListContainer">
                <asp:Label runat="server" Text="<%$ Resources:ClientPreview, lblLanguage %> " ></asp:Label> 
                <asp:DropDownList ID="ddlAddLanguageForUser" runat="server">
                </asp:DropDownList>
                <br />
                <asp:RequiredFieldValidator  runat="server" ControlToValidate="ddlAddLanguageForUser" ForeColor="Red"
                    ErrorMessage="<%$ Resources:AddClientForm, lblMustSelectLanguage %>"
                    ></asp:RequiredFieldValidator>
            </div>
            <%--Add UserType from dropdown list--%>
            <div class="UserTypeListContainer">
                <asp:Label runat="server" Text="<%$ Resources:ClientPreview, lblUserType %>  " ></asp:Label> 
                <asp:DropDownList ID="ddlAddUserTypeForUser" runat="server"
                    DataValueField="UserTypeId"
                    DataTextField="UserTypeDescription">
                </asp:DropDownList>
                <br />
                <asp:RequiredFieldValidator  runat="server" 
                    ControlToValidate="ddlAddUserTypeForUser" 
                    ForeColor="Red" ErrorMessage="<%$ Resources:AddClientForm, lblMustSelectUserType %>"
                  ></asp:RequiredFieldValidator>
            </div>

            <%--Add Phone Number --%>
            <div class="AddPhoneNumberContainer">
                <asp:Label ID="lblPhoneNumber" runat="server" AssociatedControlID="tbNewPhoneNumber" 
                    Text="<%$ Resources:ClientPreview, lblPhoneNumer %>" ></asp:Label>

                <asp:TextBox ID="tbNewPhoneNumber" runat="server"  
                    MaxLength="50"
                    TextMode="Phone"
                    oninput="LimitLength(this,10);"
                    onkeypress="return allowOnlyNumbers(event);" 
                    onpaste="return false;"
                    >
                </asp:TextBox>
                <br />
                <asp:RequiredFieldValidator  runat="server"  
                    ControlToValidate="tbNewPhoneNumber"
                    ErrorMessage="<%$ Resources:AddClientForm, lblPhoneNumReq %>"
                    ForeColor="Red"
                
                    >
                </asp:RequiredFieldValidator>
                <br />

                <asp:RegularExpressionValidator ID="revPhoneNumber" 
                    runat="server"
                    ControlToValidate= "tbNewPhoneNumber"
                    ErrorMessage="<%$ Resources:AddClientForm, lblRegexPhone %>"
                    ForeColor="Red"
                    EnableClientScript="true"
                    Display="Dynamic"
                    ValidationExpression="^\+[1-9][0-9]{7,10}$"
                  
                    >

                </asp:RegularExpressionValidator>
            </div>
            <%--Add Password!--%>
            <div class="divNewPasswordField">
                <asp:PlaceHolder ID="phPassword" runat="server">
                    <asp:Label ID="lblNewPassword" runat="server" AssociatedControlID="tbNewPassword"
                        Text="<%$ Resources:demo, lblPassword %> "> 
                        </asp:Label>
                    <asp:TextBox ID="tbNewPassword" runat="server" TextMode="Password" >
                    </asp:TextBox>
                    <br />
                    <asp:RequiredFieldValidator runat="server" 
                        ControlToValidate="tbNewPassword" 
                        ErrorMessage="<%$ Resources:demo, EmptyPasswordMessage %>" 
                        ForeColor="Red"
               
                        ></asp:RequiredFieldValidator>
                    <br />
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" 
                        runat="server"
                        ControlToValidate="tbNewPassword"
                        ErrorMessage= "<%$ Resources:AddClientForm, lblRegexPassword %>"
                        ForeColor="Red"
                        EnableClientScript="true"
                         Display="Dynamic"
                    
                        ValidationExpression="^(?=.*?[A-Z])(?=.*?[a-z])(?=.*[0-9])(?=.*?[#?!@$ %^&*-_]).{8,}"
                        >
                    </asp:RegularExpressionValidator>
                </asp:PlaceHolder>

            </div>

            <div class="AddAndEditButtons">
                <asp:Button ID="btnAddUserButton" runat="server" 
                    Text="<%$ Resources:UserDetails, btnAddClient %>"  
                    OnClick="vAddNewClient"
               
                    />
                <asp:Button ID="btnUpdateUser" runat="server" 
                    Text="<%$ Resources:UserDetails, btnUpdate %>" Visible="true" 
                    OnClick="vUpdateClient"
                
                    />
            </div>
        </div>    

        <asp:Button ID="btnBack" runat="server" Text="<%$ Resources:UserDetails, btnGoBack %>" 
            onclick="vGoBack" 
            CausesValidation="false" 
          />

    </div>

</asp:Content>
