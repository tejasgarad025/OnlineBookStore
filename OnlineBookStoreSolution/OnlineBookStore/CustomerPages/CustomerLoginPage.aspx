<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerLoginPage.aspx.cs" Inherits="OnlineBookStore.CustomerPages.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>customer login</title>
    <link rel="stylesheet" href="../Styles/style.css">
    <script src="../Scripts/jquery-3.6.0.min.js"></script>
    <script src="../Scripts/jquery.validate.min.js"></script>
    <script src="../Scripts/CustomerLoginValidation.js"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="header-holder">
        <div class="header-content container">
            <div class="header-logo">
                <img src="/logo.jpg" />
            </div>                         
                <div class="menu-item">
                    <asp:Button ID="btnSignUp" runat="server" Text="SIGNUP"  class="btn btn-white" OnClick="btnSignUp_Click" />
                </div>
                <div class="menu-item">
                    <asp:Button ID="btnSupplierLogin" runat="server" Text="Supplier LOGIN" class="btn btn-white-outline" OnClick="btnSupplierLogin_Click"/>
                </div>
                <div class="menu-item">
                    <asp:Button ID="BtnAdminLogin" runat="server" Text="Admin LOGIN" class="btn btn-white" OnClick="BtnAdminLogin_Click"/>
                </div>
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
                lOGIN TO YOUR ACCOUNT
            </div>

                <div class="form-group">
                    <asp:TextBox ID="txtCustomerEmail" name="txtCustomerEmail" runat="server" placeholder="Enter Email" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtCustomerPassword" name="txtCustomerPassword" TextMode="Password" runat="server" placeholder="Enter password" class="form-control"></asp:TextBox>
                </div>

                <div class="btn-holder mb-4">
                    <asp:Button ID="btnCustomerLogin" runat="server" Text="LOGIN" class="w-100 btn btn-primary" OnClick="btnCustomerLogin_Click"/>
                </div>
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </div>
    </form>
</body>
</html>
