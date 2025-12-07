<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SupplierHomePage.aspx.cs" Inherits="OnlineBookStore.SupplierPages.WebForm2" %>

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
                    <asp:Button ID="btnSupplierLogin" runat="server" Text="LOGOUT" class="btn btn-white" OnClick="btnSupplierLogin_Click"/>
                </div> 
                <div class="menu-item">
                    <asp:Button ID="btnsupplierRegistration" runat="server" Text="Registration" class="btn btn-white" OnClick="btnsupplierRegistration_Click"/>
                </div>  
             
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
                SUPPLIER HOME
            </div>
                <div class="btn-holder mb-4">
                    <asp:Button ID="btnAddCategory" runat="server" Text="ADD CATEGORY" class="w-100 btn btn-primary" OnClick="btnAddCategory_Click"/>
                </div><br />
                <div class="btn-holder mb-4">
                    <asp:Button ID="btnAddBook" runat="server" Text="ADD BOOK" class="w-100 btn btn-primary" OnClick="btnAddBook_Click"/>
                </div><br />
                <div class="btn-holder mb-4">
                    <asp:Button ID="btnViewCategories" runat="server" Text="VIEW  Categories" class="w-100 btn btn-primary" OnClick="btnViewCategories_Click"/>
                </div><br />
                <div class="btn-holder mb-4">
                    <asp:Button ID="btnViewProducts" runat="server" Text="VIEW ADDED BOOK" class="w-100 btn btn-primary" OnClick="btnViewProducts_Click"/>
                </div><br />
                <div class="btn-holder mb-4">
                    <asp:Button ID="btnAllOrders" runat="server" Text="VIEW ORDERS" class="w-100 btn btn-primary" OnClick="btnAllOrders_Click"/>
                </div><br />
                <div class="btn-holder mb-4">
                    <asp:Button ID="btnLogout" runat="server" Text="LOGOUT" class="w-100 btn btn-primary" OnClick="btnLogout_Click"/>
                </div><br />
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </div>
    </form>
</body>
</html>
