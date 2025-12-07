<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrderSummaryPage.aspx.cs" Inherits="OnlineBookStore.CustomerPages.OrderSummaryPage" %>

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
            <div class="header-menu d-flex">
                <div class="menu-item">
                    <a href="CustomerHomePage.aspx">Home</a>
                </div>                
                <div class="menu-item">
                    <asp:Button ID="btnLogin" runat="server" Text="Logout" class="btn btn-white" OnClick="btnLogin_Click"/>
                </div>
                <div class="menu-item">
                    <asp:Button ID="btnSignup" runat="server" Text="Signup" class="btn btn-white-outline" OnClick="btnSignup_Click"/>
                </div>
                <div class="menu-item cart">
                    <asp:Button ID="btnCart" runat="server" Text="Cart" class="btn btn-white" OnClick="btnCart_Click"/>                   
                </div>
            </div>
        </div>
    </div>
    <div class="main-container homepage-holder">
        <div class="main-content container">
            <asp:GridView ID="grdOrders" runat="server" class="table" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="OrderID" HeaderText="Order ID"></asp:BoundField>
                    <asp:BoundField DataField="OrderDate" HeaderText="Order Date" />
                    <asp:BoundField DataField="BookTitle" HeaderText="Book Title" />
                    <asp:BoundField DataField="BookPrice" HeaderText="Book Price" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity Ordered" />
                    <asp:BoundField DataField="Total" HeaderText="Total Amount" />
                    <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name" />
                    <asp:BoundField DataField="OrderStatus" HeaderText="Order Status" />
                </Columns>
            </asp:GridView>  
        </div>
    </div>
        <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
    </form>
</body>
</html>
