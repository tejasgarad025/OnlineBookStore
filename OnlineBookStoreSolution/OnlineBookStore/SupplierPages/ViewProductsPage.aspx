<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewProductsPage.aspx.cs" Inherits="OnlineBookStore.SupplierPages.ViewProductsPage" %>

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
            <div class="search-holder">
                <div class="form-group">
                    <input type="text" placeholder="Search for products" class="form-control" />

                    <div class="btn-discover"">
                        <svg xmlns=" http://www.w3.org/2000/svg" height="136pt" version="1.1"
                        viewBox="-1 0 136 136.21852" width="136pt">
                        <g id="surface1">
                            <path
                                d="M 93.148438 80.832031 C 109.5 57.742188 104.03125 25.769531 80.941406 9.421875 C 57.851562 -6.925781 25.878906 -1.460938 9.53125 21.632812 C -6.816406 44.722656 -1.351562 76.691406 21.742188 93.039062 C 38.222656 104.707031 60.011719 105.605469 77.394531 95.339844 L 115.164062 132.882812 C 119.242188 137.175781 126.027344 137.347656 130.320312 133.269531 C 134.613281 129.195312 134.785156 122.410156 130.710938 118.117188 C 130.582031 117.980469 130.457031 117.855469 130.320312 117.726562 Z M 51.308594 84.332031 C 33.0625 84.335938 18.269531 69.554688 18.257812 51.308594 C 18.253906 33.0625 33.035156 18.269531 51.285156 18.261719 C 69.507812 18.253906 84.292969 33.011719 84.328125 51.234375 C 84.359375 69.484375 69.585938 84.300781 51.332031 84.332031 C 51.324219 84.332031 51.320312 84.332031 51.308594 84.332031 Z M 51.308594 84.332031 "
                                style=" stroke:none;fill-rule:nonzero;fill:#fff;fill-opacity:1;" />
                        </g>
                        </svg>
                    </div>
                </div>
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
            
            </div>
            <br />

            <div class="tab-content-holder overflow-auto">
                <asp:GridView ID="grdBookDetails" runat="server" class="table" AutoGenerateColumns="False" DataKeyNames="BookID">
                    <Columns>
                        <asp:BoundField DataField="BookTitle" HeaderText="Book Title" />
                        <asp:BoundField DataField="BookAuthor" HeaderText="Book Author" />
                        <asp:BoundField DataField="BookPrice" HeaderText="Price" />
                        <asp:BoundField DataField="BookStock" HeaderText="Stock" />
                        <asp:BoundField DataField="BookDescription" HeaderText="Description" />
                        <asp:ImageField DataImageUrlField="BookCoverImage" HeaderText="Book Image">
                            <ControlStyle Height="100px" Width="100px" />
                        </asp:ImageField>
                        <asp:BoundField DataField="BookISBN" HeaderText="ISBN" />
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:ImageButton ID="ibtnEdit" runat="server" Height="30px" ImageUrl="~/Assets/edit.jpg" Width="30px" OnCommand="ibtnEdit_Command" CommandArgument="<%#((GridViewRow)Container).RowIndex %>"/>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="ibtnDelete" runat="server" Height="30px" ImageUrl="~/Assets/delete new.png" Width="30px" OnCommand="ibtnDelete_Command" CommandArgument="<%#((GridViewRow)Container).RowIndex %>"/>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView> 
                <div>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="pnlUpdateBook" TargetControlID="btnShowpopup"></ajaxToolkit:ModalPopupExtender> 
                    <asp:Button ID="btnShowpopup" runat="server" Text="" style="display:none"/>
                    <asp:Panel ID="pnlUpdateBook" runat="server" Width="400px" Height="250px" style="display:none; background-color:white; padding:20px; border:5px solid black">
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBookTitle" runat="server" Text="Title"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBookTitle" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBookAuthor" runat="server" Text="Author"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBookAuthor" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBookPrice" runat="server" Text="Price"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBookPrice" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBookStock" runat="server" Text="Stock"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBookStock" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBookCoverImage" runat="server" Text="Cover Image"></asp:Label>
                                </td>
                                <td>
                                    <asp:FileUpload ID="fuBookCoverImage" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBookISBN" runat="server" Text="ISBN"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBookISBN" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:HiddenField ID="hfBookID" runat="server" />
                                    <asp:HiddenField ID="hfBookURL" runat="server" />
                                </td>
                                <td>
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" />
                                </td>
                            </tr>                        
                        </table>
                    </asp:Panel>             
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
