<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminHomePage.aspx.cs" Inherits="OnlineBookStore.AdminPages.AdminHomePage" %>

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
                    <asp:Button ID="btnCustomerLogin" runat="server" Text="LOGOUT" class="btn btn-white" OnClick="btnCustomerLogin_Click"/>
                </div>                 
             
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">
                ADMIN HOME <br />
              <asp:DropDownList ID="ddlOptions" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlOptions_SelectedIndexChanged" class="btn btn-white">
                <asp:ListItem Value="Customer">Customer</asp:ListItem>
                <asp:ListItem Value="Supplier">Supplier</asp:ListItem>
                <asp:ListItem Value="Order">Order</asp:ListItem>
              </asp:DropDownList>               
            </div>
            
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div><br />
        <div>
            <asp:GridView ID="grdCustomer" runat="server" class="table" Visible="False" AutoGenerateColumns="False" DataKeyNames="CustomerID">
                <Columns>
                    <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Name" />
                    <asp:BoundField DataField="CustomerEmail" HeaderText="Email" />
                    <asp:BoundField DataField="CustomerPhoneNo" HeaderText="Phone number" />
                    <asp:BoundField DataField="CustomerAddress" HeaderText="Address" />
                    <asp:BoundField DataField="CustomerIsActive" HeaderText="Status" />
                    <asp:TemplateField HeaderText="Restrictions">
                        <ItemTemplate>
                            <asp:Button ID="btnActivateUser" runat="server" Text="Active" Width="91px" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" OnCommand="btnActivateUser_Command" />
                            <asp:Button ID="btnblockUser" runat="server" Text="Block" Width="97px" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" OnCommand="btnblockUser_Command"/>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        <div>

            </div>
        </div>
        <br /><br />
        <div>
            <asp:GridView ID="grdSupplier" runat="server" class="table" Visible="False" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="SupplierID" HeaderText="Supplier ID" />
                    <asp:BoundField DataField="SupplierName" HeaderText="Name" />
                    <asp:BoundField DataField="SupplierEmail" HeaderText="Email" />
                    <asp:BoundField DataField="SupplierPhoneNo" HeaderText="Phone no." />
                    <asp:BoundField DataField="SupplierAddress" HeaderText="Address" />
                    <asp:BoundField DataField="SupplierIsActive" HeaderText="Status" />
                    <asp:TemplateField HeaderText="Restriction">
                        <ItemTemplate>
                            <asp:Button ID="btnActiveSupplier" runat="server" Text="Active" Width="86px" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" OnCommand="btnActiveSupplier_Command" />
                            <asp:Button ID="btnBlockSupplier" runat="server" Text="Block" Width="93px" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" OnCommand="btnBlockSupplier_Command"/>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>                
            </asp:GridView>
        </div>
         <br /><br />
        <div>
            <asp:GridView ID="grdOrder" runat="server" class="table" Visible="False" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="OrderID" HeaderText="Order ID" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Date" />
                    <asp:BoundField DataField="BookTitle" HeaderText="Book Title" />
                    <asp:BoundField DataField="BookPrice" HeaderText="Price" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="Total" HeaderText="Total" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                    <asp:BoundField DataField="CustomerPhone" HeaderText="Phone no" />
                    <asp:BoundField DataField="CustomerAddress" HeaderText="Address" />
                    <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />
                    <asp:BoundField DataField="OrderStatus" HeaderText="Status" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
    </form>
</body>
</html>
