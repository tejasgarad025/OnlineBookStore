<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminLoginPage.aspx.cs" Inherits="OnlineBookStore.AdminPages.AdminLoginPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Styles/style.css">
</head>
<body>
    <form id="form1" runat="server">
    <div class="header-holder">
        <div class="header-content container">
            <div class="header-logo">
                <img src="/logo.jpg" />
            </div>     
                <div class="menu-item">
                    <asp:Button ID="btnSupplierRegistration" runat="server" Text="Supplier SIGNUP" class="btn btn-white" OnClick="btnSupplierRegistration_Click" />
                </div>                  
                <div class="menu-item">
                    <asp:Button ID="btnSupplierLogin" runat="server" Text="Supplier LOGIN" class="btn btn-white-outline" OnClick="btnSupplierLogin_Click"/>
                </div>
                <div class="menu-item">
                    <asp:Button ID="BtnCustomerLogin" runat="server" Text="Customer LOGIN" class="btn btn-white" OnClick="BtnCustomerLogin_Click"/>

                </div>
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
               ADMIN ACCOUNT
            </div>

                <div class="form-group">
                    <asp:TextBox ID="txtAdminName" runat="server" placeholder="Enter Name" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtAdminPassword" runat="server" TextMode="Password" placeholder="Enter Password" class="form-control"></asp:TextBox>
                </div>

                <div class="btn-holder mb-4">
                    <asp:Button ID="btnLogin" runat="server" Text="LOGIN" class="w-100 btn btn-primary" OnClick="btnLogin_Click" />
                </div>
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </div>
    </form>
</body>
</html>
