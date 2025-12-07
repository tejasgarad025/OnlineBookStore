<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SupplierRegistrationPage.aspx.cs" Inherits="OnlineBookStore.SupplierPages.SupplierRegistrationPAge" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Styles/style.css">
    <script src="../Scripts/jquery-3.6.0.min.js"></script>
    <script src="../Scripts/jquery.validate.min.js"></script>
    <script src="../Scripts/SupplierRegistrationValidation.js"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="header-holder">
        <div class="header-content container">
            <div class="header-logo">
                <img src="/logo.jpg" />
            </div>
            
            <div class="header-menu d-flex">                
                <div class="menu-item">                 
                    <asp:Button ID="btnLogin" runat="server" Text="Login" class="btn btn-white" OnClick="btnLogin_Click" />
                </div>
                
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
                CREATE YOUR SUPPLIER ACCOUNT
            </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierName" name="txtSupplierName" runat="server" placeholder="Enter Full Name" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierEmail" name="txtSupplierEmail" runat="server" placeholder="Enter Email" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierPhoneNumber" name="txtSupplierPhoneNumber" runat="server" placeholder="Enter Phone number" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierPassword" name="txtSupplierPassword" runat="server" placeholder="Enter password" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierReenterPassword" name="txtSupplierReenterPassword" runat="server" placeholder="Re-enter password" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtSupplierAddress" name="txtSupplierAddress" runat="server" placeholder="Enter Address" class="form-control"></asp:TextBox>
                </div>

                <div class="btn-holder mb-4">
                    <asp:Button ID="btnRegister" runat="server" Text="REGISTER" class="w-100 btn btn-primary" OnClick="btnRegister_Click"/>
                </div>
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </div>
    </form>
</body>
</html>
