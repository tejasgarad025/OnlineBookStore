<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CategoryRegistrationPage.aspx.cs" Inherits="OnlineBookStore.SupplierPages.CategoryRegistrationPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Styles/style.css">
    <script src="../Scripts/jquery-3.6.0.min.js"></script>
    <script src="../Scripts/jquery.validate.min.js"></script>
<%--    <script src="../Scripts/InsertCategoryValidation.js"></script>--%>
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
                    <a href="SupplierHomePage.aspx">Home</a>
                </div>
                <div class="menu-item">
                    <asp:Button ID="btnLogout" runat="server" Text="LOGOUT" OnClick="btnLogout_Click"  class="btn btn-white"/>
                </div>                
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
                CREATE YOUR CATEGORY
            </div>
                <div class="form-group">
                    <asp:TextBox ID="txtCategoryName" name="txtCategoryName" runat="server" placeholder="Enter Category Name" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <textarea id="txtCategoryDescription" name="txtCategoryDescription" cols="20" rows="2" runat="server" placeholder="Enter Category Description" class="form-control"></textarea>
                </div>

                <div class="btn-holder mb-4">
                    <asp:Button ID="btnRegister" runat="server" Text="REGISTER" class="w-100 btn btn-primary" OnClick="btnRegister_Click"/>
                </div>
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
