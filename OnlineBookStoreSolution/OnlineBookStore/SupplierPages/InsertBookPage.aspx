<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InsertBookPage.aspx.cs" Inherits="OnlineBookStore.InsertBook" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Styles/style.css">
    <script src="../Scripts/jquery-3.6.0.min.js"></script>
    <script src="../Scripts/jquery.validate.min.js"></script>
    <script src="../Scripts/InsertBookValidation.js"></script>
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
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
                ADD BOOK DETIALS HERE
            </div>
            <div>
                <div class="form-group">
                    <asp:Label ID="lblSupplierID" runat="server" Text=""></asp:Label>
                </div>

                <div class="form-group">
                    <asp:DropDownList ID="ddlCategoryList" runat="server" DataSourceID="CategoryDataSource" DataTextField="CATEGORYNAME" DataValueField="CategoryID" OnSelectedIndexChanged="ddlCategoryList_SelectedIndexChanged"></asp:DropDownList>
                    <asp:SqlDataSource ID="CategoryDataSource" runat="server" ConnectionString="<%$ ConnectionStrings:OnlineBookStoreDBConnectionString %>" SelectCommand="SELECT [CATEGORYID], [CATEGORYNAME] FROM [CATEGORY]" OnSelecting="ddlCategoryList_SelectedIndexChanged"></asp:SqlDataSource>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtBookTitle" name="txtBookTitle" runat="server" placeholder="Enter Title" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtBookAuther" name="txtBookAuther" runat="server" placeholder="Enter Auther" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <textarea id="txtaBookDescription" name="txtaBookDescription" cols="20" rows="2" runat="server" placeholder="Enter Description" class="form-control"></textarea>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtBookPrice" name="txtBookPrice" runat="server" placeholder="Enter Price" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtBookStock" name="txtBookStock" runat="server" placeholder="Enter stock" class="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <asp:FileUpload ID="fuBookImage" name="fuBookImage" runat="server" accept="Image/*" />
                </div>

                <div class="form-group">
                    <asp:TextBox ID="txtBookISBN" name="txtBookISBN" runat="server" placeholder="Enter ISBN code" class="form-control"></asp:TextBox>
                </div>

                <div class="btn-holder mb-4">
                    <asp:Button ID="btnRegister" runat="server" Text="ADD BOOK" class="w-100 btn btn-primary" OnClick="btnRegister_Click1" />
                </div>
            </div>
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </div>
    </form>
</body>
</html>
