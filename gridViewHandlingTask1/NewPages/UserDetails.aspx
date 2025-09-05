<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserDetails.aspx.cs" Inherits="gridViewHandlingTask.NewPages.UserDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link href="/CssStyles/UserDetailsAdminPageStyle.css" rel="stylesheet" type="text/css" />
       <link href="/CssStyles/mainClientDataStyle.css" rel="stylesheet" type="text/css" />
    <script src="/scripts/GeneralCheckBox.js" type="text/javascript"></script>
          <script src="/scripts/PhoneNumberValidationScript.js" type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />


    <div class="NavigateMainPageAfterLogIn">
    
        <%--Search Container--%>
        <div class="SearchContainer">

            <div class="paragraphAndButtonContainer">
                <asp:Label ID="lblForSearch" CssClass="paragraphSearch" runat="server" Text="<%$ Resources:UserDetails, lblSearch%>" ></asp:Label>
                <div class="buttonSubmitSearch">
                    <asp:Button ID="btnSearchButton" Text="<%$ Resources:UserDetails, btnSearch%>" runat="server" OnClick="vSearchButtonClick" />
                </div>
            </div>
                    
            <div class="SelectValuesForSearch">
              <div class="tb-userName">
                  <asp:TextBox ID="tbSearchUserName" runat="server" MaxLength="250"> </asp:TextBox>
              </div>

              <div class="ddlGenderListContainer">
                   <asp:DropDownList ID="ddlGender" runat ="server" CssClass="GenderDropDownSelect" >
                   </asp:DropDownList>      
              </div>               
            </div>
             <asp:Label ID="lblResultSearchMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>


       

        <%--GridView Container--%>
        <div class="MainUsersGrind">
            <div class="AddAndDeleteButtonsContainer">
           
                <%--trigger button to confirmation modal--%>
                   <asp:Label ID="lblNoUsersMessage" runat="server" Text= "<%$Resources: UserDetails,lblNoUsersMessage %>"
                       ForeColor="Red" style="display: none;" ClientIDMode="Static"></asp:Label>
                <asp:Button ID="btnTriggerButton" runat="server" Text="<%$Resources : UserDetails, btnDeleteUsers  %>" Visible="true" OnClientClick="SearchForDeleteUsers(); return false;"  />
                <br />
             

                <div class="AddNewClientContainer">
                    <asp:LinkButton ID="lbtnAddClientForm" runat="server"
                           Text="<%$ Resources: UserDetails, btnAddClient %>" 

                         OnClick="lbtnAddClientForm_Click"
                        >
                    </asp:LinkButton>
                </div>
                
            </div>
        </div>
      
            <div class ="SecondGridContainer">
                <asp:GridView ID="gvUserData" runat="server" CssClass="ChildUsersGrid" AutoGenerateColumns="False"    
                    DataKeyNames="nClientId"
                    OnRowDataBound="vUserDataRowDataBound"   
                    OnRowEditing ="vUserDataRowEditing"
                    OnRowUpdating="vUserDataRowUpdating" 
                    OnRowCancelingEdit="vUserDataRowCancelingEdit"
                    OnRowCommand="gvUserData_RowCommand"
                    AllowPaging="true"
                    PageSize="3"
                    OnPageIndexChanging="vUserDataPageIndexChanging"
                    AllowSorting="True"
                    OnSorting="gvUserData_Sorting"
                  
                    >
                    <Columns>
                        <%--First Template CheckBox(ID)--%>
                        <asp:TemplateField HeaderText=" <%$Resources : UserDetails, CheckBox%>" >
                                <HeaderTemplate>
                                    <asp:CheckBox ID="cbSelectAll"  runat="server" onclick="toggleSelectAll(this)" />
                                </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="cbUserIdCheckBox" CssClass="cbChild" runat="server" onclick ="updateSelectAll(this)"/>
                                <asp:HiddenField ID="hdnClientId" runat="server" Value='<%# Bind("nClientId") %>'/>
                            </ItemTemplate>
                        </asp:TemplateField>
   
                        <%--Second Template Field(Name)--%>
                        <asp:TemplateField HeaderText= "<%$Resources : demo, lblCpName%>"  SortExpression="ClientName" >
                            <ItemTemplate>
                                <asp:Label ID="lbl_ClientName" runat="server" Text='<%# Bind("sClientName") %>'></asp:Label>
                            </ItemTemplate>
                           
                                <EditItemTemplate>
                                     <div class="editContainer">
                                    <asp:TextBox ID="tbClientName"  style="max-width:100px"  MaxLength="250" runat="server" Text='<% # Bind("sClientName")  %>'></asp:TextBox>

                                    <asp:RequiredFieldValidator CssClass="rfvForInputs" runat="server" 
                                        ControlToValidate="tbClientName"  
                                        ForeColor="Red" 
                                        ErrorMessage="The ClientName Is Required!"
                                         ValidationGroup="UpdateUser"
                                        EnableClientScript="false"
                                   
                                        ></asp:RequiredFieldValidator>       
                                          </div>
                                </EditItemTemplate>                   
                            
                        </asp:TemplateField>
                        
                        <%--Third Template Field(ClientUserName)--%>                      
                        <asp:TemplateField HeaderText="<%$Resources : demo, lblUserName%>" SortExpression="ClientUserName"> 
                            <ItemTemplate>
                                <asp:Label ID="lbl_UserName" runat="server" Text='<%# Bind("sClientUserName") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <EditItemTemplate>
                                <div class="editContainer">
                                <asp:TextBox ID="tbClientUserName"  style="max-width:100px" MaxLength="250" runat="server" Text='<%# Bind("sClientUserName") %>'></asp:TextBox>
                                <asp:Label ID="lblMessageExistUserName" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator  runat="server" CssClass="rfvForInputs"  
                                    ControlToValidate="tbClientUserName" ForeColor="Red"
                                    ErrorMessage="The ClientUserName is Required!"
                                    ValidationGroup="UpdateUser"
                                    EnableClientScript="false"
                                    ></asp:RequiredFieldValidator>

                                    </div>
                            </EditItemTemplate>                        
                        </asp:TemplateField>
                        
                        <%--Fourth Template Field(DateOfBirth)--%>  
                        <asp:TemplateField HeaderText="<%$Resources : ClientPreview, lblDateOfBirth%>"  SortExpression="DateOfBirth"> 
                            <ItemTemplate>
                                <asp:Label ID="lblDateOfBirth" runat="server" Text='<%# Eval("dtDateOfBirth", "{0:yyyy-MM-dd}") %>'> </asp:Label>
                            </ItemTemplate>
                            
                            <EditItemTemplate>
                                <div class="editContainer">
                                <asp:TextBox ID="tbDateOfBirth" MaxLength="250"  style="max-width:100px"  runat="server" Text='<%# Eval("dtDateOfBirth", "{0:yyyy-MM-dd}") %>' TextMode="Date" ></asp:TextBox>
                                <asp:Label ID="lblMessagedateOfBirth" runat="server" ForeColor="Red" Visible="false"></asp:Label>

                                <asp:RequiredFieldValidator  runat="server" CssClass="rfvForInputs" 
                                    ControlToValidate="tbDateOfBirth" ForeColor="Red" 
                                    ErrorMessage="The DateOfBirth is Required!"
                                     ValidationGroup="UpdateUser"
                                    EnableClientScript="false"></asp:RequiredFieldValidator>                        
                                </div>
                            </EditItemTemplate>
                        </asp:TemplateField>
        
                        <%--Fifth Template Field(Genderddl)--%>
                        <asp:TemplateField HeaderText="<%$Resources : ClientPreview, lblGender%>"  SortExpression="GenderDescription">
                            <ItemTemplate>
                                <asp:Label ID="lblGender" runat="server" Text='<%# sTranslateGender(Eval("sGenderDescription")) %>' ></asp:Label>
                            </ItemTemplate>
                            
                            <EditItemTemplate>
                                <div class="editContainer">
                                <asp:DropDownList ID="ddlGender" runat="server"  style="max-width:100px" >                      
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator  runat="server" CssClass="rfvForInputs" 
                                    ControlToValidate="ddlGender" ForeColor="Red" 
                                    ErrorMessage="You Must Selecte the Gender!"
                                     ValidationGroup="UpdateUser"
                                    EnableClientScript="false"></asp:RequiredFieldValidator>
                                </div>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        
                        <%--sixth Template Field(Language)--%>
                        <asp:TemplateField HeaderText="<%$Resources : ClientPreview, lblLanguage%>"  SortExpression="LanguageDescription">
                            <ItemTemplate>
                                <asp:Label ID="lblLanguage" runat="server" Text='<%# sTranslateLanguage(Eval("sLanguageDescription")) %>'></asp:Label>
                            </ItemTemplate>
                            
                            <EditItemTemplate>
                                <div class="editContainer">
                                <asp:DropDownList ID="ddlLanguage" runat="server"  style="max-width:100px" >                  
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator  runat="server" CssClass="rfvForInputs"  
                                    ControlToValidate="ddlLanguage" ForeColor="Red" 
                                    ErrorMessage="You Must Selecte the Language!"
                                     ValidationGroup="UpdateUser" 
                                    EnableClientScript="false"></asp:RequiredFieldValidator>

                                </div>
                            </EditItemTemplate>                         
                        </asp:TemplateField>
                        
                        <%--seventh Template Field(UserType)--%>
                        <asp:TemplateField HeaderText="<%$Resources : ClientPreview, lblUserType%>"  SortExpression="UserTypeDescription" >
                            <ItemTemplate>
                                <asp:Label ID="lblUserType" runat="server" Text='<%# sTranslateUserType(Eval("sUserTypeDescription")) %>' ></asp:Label>
                            </ItemTemplate>
                            
                            <EditItemTemplate>
                                <div class="editContainer">
                                <asp:DropDownList ID="ddlUserType" runat="server"  style="max-width:100px">              
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator  runat="server" CssClass="rfvForInputs" 
                                    ControlToValidate="ddlUserType" ForeColor="Red" 
                                    ErrorMessage="You Must Selecte the UserType!"
                                     ValidationGroup="UpdateUser"
                                    EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                            </EditItemTemplate>           
                        </asp:TemplateField>

                        <%--eigth Template Field(PhoneNumber)--%>
                        <asp:TemplateField HeaderText="<%$Resources : ClientPreview, lblPhoneNumer%>"  SortExpression="PhoneNumber"  >
                            <ItemTemplate>
                                <asp:Label ID="lblPhoneNumber" runat="server" 
                                    Text='<%# Bind("sPhoneNumber") %>' 
                                    dir="ltr"
                                    ></asp:Label>
                            </ItemTemplate>    
                            
                            <EditItemTemplate>
                                <div class="editContainer">
                                    <asp:TextBox ID="tbPhoneNumber" TextMode="Phone" CssClass="tbPhone"  
                                        MaxLength="50" 
                                        oninput="LimitLength(this,10);"
                                        onkeypress="return allowOnlyNumbers(event);"
                                        onpaste="return false;"
                                        style="max-width:100px"
                                        runat="server" Text='<%# Bind("sPhoneNumber") %>'></asp:TextBox>
                                    <br />
                                       <asp:RequiredFieldValidator  runat="server"  
                                           ControlToValidate="tbPhoneNumber"
                                           ErrorMessage="The Phone client is a Requierd!"
                                           ForeColor="Red"
                                           ValidationGroup="UpdateUser"
                                           EnableClientScript="false"                                 
                                           >           

                                       </asp:RequiredFieldValidator>
                                    <br />
                                    <asp:RegularExpressionValidator ID="revPhoneNumber" 
                                        runat="server"
                                        ControlToValidate="tbPhoneNumber"
                                        ErrorMessage="Enter a valid number with country code!!"
                                        ForeColor="Red"
                                        ValidationGroup="UpdateUser"
                                        EnableClientScript="false"                                    
                                        ValidationExpression="^\+[1-9][0-9]{7,10}$"
                                        >
                                    </asp:RegularExpressionValidator>
                                </div>
                            </EditItemTemplate>           
                        </asp:TemplateField>


                        <%--nineth Template Field(Options)--%>
                        <asp:TemplateField HeaderText="<%$Resources : UserDetails, Options%>" >
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnEdit" runat="server"
                                    CausesValidation="false"
                                    CommandName="Edit"
                                    Text="<%$Resources : UserDetails, hlEdit%>"></asp:LinkButton>                 
                                <br />
                                

                               <asp:LinkButton ID="btnEditClientForm" runat="server"
                                   Text="<%$ Resources: UserDetails, hlEditPage %>"
                                   CommandName="EditPage"
                                   CommandArgument= '<%# Eval("nClientId") %>'
                                   >
                               </asp:LinkButton>
                                <br />
                                <asp:LinkButton ID="btnClientPreview" runat="server"
                                    Text="<%$ Resources: UserDetails, hlClientPreview %>"
                                    CommandName="ClientPreview"
                                    CommandArgument = '<%# Eval("nClientId") %>'
                                    >
                                </asp:LinkButton>

                                <br />
                                <%--Test Delete Button with navigation to confirmation modal --%>                    
                                <asp:LinkButton ID="lbtnDelete" runat="server"
                                    Text="<%$Resources : UserDetails, hlDelete%>"                                   
                                   OnClientClick="getClientIdFromRow(this); return false;"
                                    >
                                </asp:LinkButton>
                            </ItemTemplate>
                            
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbtnUpdate" runat="server" CausesValidation="True" 
                                    CommandName="Update" 
                                    Text="<%$Resources : UserDetails, btnUpdate%>"  
                                    ValidationGroup="UpdateUser"
                                     ></asp:LinkButton> 
                                <br />
                                <asp:LinkButton ID="lbtnCancel" runat="server" CausesValidation="False" CommandName="Cancel" 
                                    Text= "<%$Resources : UserDetails, btnCancel%>"  ></asp:LinkButton> 
                            </EditItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>     
        </div>
     <%--delete multible users --%>
 <div id="DeleteModal" class="modalContainer">
        <div class="modal-content">
                   <asp:Label ID="Label1" runat="server" 
           Text="<%$Resources : UserDetails, lblDeleteClient%>"
           style="font-size: 24px; font-weight: bold;"
           ></asp:Label>
            <br />
            <asp:Label ID="lblDeleteClientUser" runat="server" Text="<%$Resources : UserDetails, lblParagraphDeleteUser%>" ></asp:Label>

            <div class="clearFix">
                <asp:Button ID="lbtnCancelModal" runat="server"  
                    Text= "<%$Resources : UserDetails, btnCancel%>" 
                    CssClass="cancelbtn"
                    onClientClick="closeModal()  return false;" ></asp:Button>


                <asp:Button ID="btnConfirmDelete" runat="server" 
                    CssClass="deletebtn" Text="<%$Resources : UserDetails, hlDelete%>" 
                    OnClick="btnConfirmDelete_Click"/>
            </div>
        </div>
     
   </div>

    <%--delete single user --%>
     <div id="DeleteModalSingleUser" class="modalContainer">
        <div class="modal-content">
            <asp:Label ID="lblDeleteClient" runat="server" 
                Text="<%$Resources : UserDetails, lblDeleteClient%>"
                style="font-size: 24px; font-weight: bold;"
                ></asp:Label>

            <br />
            <asp:Label ID="lblParagraph" runat="server" Text="<%$Resources : UserDetails, lblParagraph%>" ></asp:Label>
            <div class="clearFix">
              
                <asp:Button ID="lbtnCloseModel" runat  ="server"
                    CssClass="cancelbtn"
                    onClientClick="closeModalSingleUser()  return false;"
                     Text= "<%$Resources : UserDetails, btnCancel%>"
                    ></asp:Button>

                <asp:HiddenField ID="hdnSelectedClientId" runat="server" ClientIDMode="Static" />
                <asp:Button ID="btnDelete" runat="server" CssClass="deletebtn" 
                    Text="<%$Resources : UserDetails, hlDelete%>" 
                    OnClick="btnDelete_Click1"/>
            </div>
        </div>
     
   </div>

</asp:Content>
