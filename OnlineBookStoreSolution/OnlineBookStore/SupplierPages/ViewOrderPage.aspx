<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewOrderPage.aspx.cs" Inherits="OnlineBookStore.SupplierPages.ViewOrderPage" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Styles/style.css">
</head>
<body>
    <form id="form1" runat="server"> 
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>   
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
                    <asp:Button ID="btnSupplierLogin" runat="server" Text="LOGOUT" class="btn btn-white" OnClick="btnSupplierLogin_Click"/>
                </div> 
                <div class="menu-item">
                    <asp:Button ID="btnsupplierRegistration" runat="server" Text="Registration" class="btn btn-white" OnClick="btnsupplierRegistration_Click"/>
                </div>  
             
            </div>
         </div>

    </div>
    <div class="main-container homepage-holder">
        <div class="main-content container">
            <asp:GridView ID="grdOrderDetails" class="table" runat="server" AutoGenerateColumns="False" DataKeyNames="OrderID">
                <Columns>
                    <asp:BoundField DataField="OrderID" HeaderText="OrderID" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Order Date" />
                    <asp:BoundField DataField="BookID" HeaderText="Book ID" />
                    <asp:BoundField DataField="BookTitle" HeaderText="Book Title" />
                    <asp:BoundField DataField="BookPrice" HeaderText="Price" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="Total" HeaderText="Total" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" />
                    <asp:BoundField DataField="CustomerPhone" HeaderText="Phone no." />
                    <asp:BoundField DataField="CustomerAddress" HeaderText="Address" />
                    <asp:BoundField DataField="OrderStatus" HeaderText="Status" />
                    <asp:TemplateField HeaderText="Update">
                        <ItemTemplate>
                            <asp:ImageButton ID="ibtnEditStatus" runat="server" Height="34px" ImageUrl="~/Assets/edit.jpg" Width="33px" OnCommand="ibtnEditStatus_Command" CommandArgument="<%#((GridViewRow)Container).RowIndex %>"/>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <div>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnShowpopup" PopupControlID="pnlUpdateBook"></ajaxToolkit:ModalPopupExtender>
                <asp:Button ID="btnShowpopup" runat="server" Text="" style="display:none"/>
                <asp:Panel ID="pnlUpdateBook" runat="server" Width="300px" Height="100px" style="display:none; background-color:white; padding:20px; border:5px solid black">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlStatus" runat="server">  
                                    <asp:ListItem Text="Pending"></asp:ListItem>  
                                    <asp:ListItem Text="Shipped"></asp:ListItem> 
                                    <asp:ListItem Text="Out for delivery"></asp:ListItem> 
                                    <asp:ListItem Text="Delivered"></asp:ListItem>                               
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hfOrderID" runat="server" />
                                <asp:HiddenField ID="hfBookID" runat="server" Value='<% %>'/>
                            </td>
                            <td>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnCommand="btnUpdate_Command" />        
                            </td>
                        </tr>
                    </table>
                </asp:Panel>            

            </div>         
        </div>
    </div>
        <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
    </form>
</body>
</html>
