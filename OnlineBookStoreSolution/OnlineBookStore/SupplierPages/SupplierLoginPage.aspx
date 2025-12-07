<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SupplierLoginPage.aspx.cs" Inherits="OnlineBookStore.SupplierPages.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Styles/style.css">
    <script src="../Scripts/jquery-3.6.0.min.js"></script>
    <script src="../Scripts/jquery.validate.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="header-holder">
        <div class="header-content container">
            <div class="header-logo">
                <img src="/logo.jpg" />
            </div> 
                <div class="menu-item">
                    <asp:Button ID="btnCustomerLogin" runat="server" Text="Customer LOGIN" class="btn btn-white" OnClick="btnCustomerLogin_Click"/>
                </div> 
                <div class="menu-item">
                    <asp:Button ID="btnsupplierRegistration" runat="server" Text="Supplier Registration" class="btn btn-white" OnClick="btnsupplierRegistration_Click"/>
                </div> 
                <div class="menu-item">
                    <asp:Button ID="BtnAdminLogin" runat="server" Text="ADMIN LOGIN" class="btn btn-white" OnClick="BtnAdminLogin_Click"/>
                </div>
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
                SUPPLIER LOGIN
            </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierEmail" runat="server" placeholder="Enter Email" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierPassword" runat="server" TextMode="Password" placeholder="Enter password" class="form-control"></asp:TextBox>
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
