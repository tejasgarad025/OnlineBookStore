<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerHomePage.aspx.cs" Inherits="OnlineBookStore.CustomerPages.CustomerHomePage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Customer Home Page</title>
    <link rel="stylesheet" href="../Styles/style.css">
</head>
<body>
    <form id="form1" runat="server">
    <div class="header-holder">
        <div class="header-content container">
            <div class="header-logo">
                <img src="/logo.jpg" />
            </div>
            <div class="search-holder">
                <div class="form-group">
                    <asp:TextBox ID="txtsearch" runat="server" placeholder="Search for products" class="form-control"></asp:TextBox>
                    <div class="btn-discover"">
                        <asp:ImageButton ID="ibtnSearch" runat="server" Height="28px" ImageUrl="~/Assets/Search.png" Width="39px" OnClick="ibtnSearch_Click"/>     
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
                    <a href="OrderSummaryPage.aspx">My Order</a>
                </div>                
                <div class="menu-item">
                    <asp:Button ID="btnLogin" runat="server" Text="Logout" class="btn btn-white" OnClick="btnLogin_Click" />
                </div>
                <div class="menu-item">
                    <asp:Button ID="btnSignup" runat="server" Text="Signup" class="btn btn-white-outline" OnClick="btnSignup_Click"/>
                </div>
                <div class="menu-item cart" onclick="Redirect_to_CartPage_click">
                    <asp:Button ID="btnCart" runat="server" Text="Cart" OnClick="btnCart_Click" class="btn btn-white"/>
                </div>
            </div>
        </div>
    </div>
    <div class="main-container homepage-holder">
        <div class="main-content container">
            <div class="tabs-holder">
                <asp:Button ID="btnAllCategory" class="btn btn-white" runat="server" Text="All" OnClick="btnAllCategory_Click" />
                <asp:DataList ID="dlCategories" runat="server" RepeatDirection="Horizontal" DataSourceID="sqlDatasourceCategories">
                    <ItemTemplate>
                        <asp:Button ID="btnCategories" class="btn btn-white" runat="server" Text='<%# Eval("CATEGORYNAME") %>' Height="35px" Width="140px" CommandArgument='<%#Eval("CategoryID") %>' OnCommand="btnCategories_Command"/>
                    </ItemTemplate>
                </asp:DataList>   
                <asp:SqlDataSource ID="sqlDatasourceCategories" runat="server" ConnectionString="<%$ ConnectionStrings:OnlineBookStoreDBConnectionString %>" SelectCommand="SELECT * FROM [CATEGORY]"></asp:SqlDataSource>
            </div>

            <div class="product-card-holder">
                <asp:DataList ID="dlBookDetails" runat="server" RepeatColumns="4" RepeatDirection="Horizontal" OnSelectedIndexChanged="dlBookDetails_SelectedIndexChanged">
                    <ItemTemplate>
                        <table style="width: 100%;height:100%; text-align: center; font-weight: bold; font-size: medium">
                                <tr>
                                <td>
                                <asp:Image ID="imgProdView" class="product-details-img" runat="server" Width="200" Height="250" ImageUrl='<%#Eval("BookCoverImage")%>' />
                                </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                </tr>
                                <tr>
                                <td>
                                <asp:Label ID="lblName" runat="server" Text="ProductName: "></asp:Label>
                                <asp:Label ID="lblProdName" runat="server" Text='<%#Eval("BookTitle")%>'></asp:Label>
                                </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                </tr>
                                <tr>
                                <td>
                                <asp:Label ID="lblPrice" runat="server" Text="Price: "></asp:Label>
                                <asp:Label ID="lblProdPrice" runat="server" Text='<%#Eval("BookPrice")%>'></asp:Label>
                                </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                </tr>
                                <tr>
                                <td>
                                <asp:Label ID="Label1" runat="server" Text="Available Stock: "></asp:Label>
                                <asp:Label ID="Label2" runat="server" Text='<%#Eval("BookStock")%>'></asp:Label>
                                </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                </tr>
                                <tr>
                                <td>
                                <asp:LinkButton ID="lbtnProdView" runat="server" Commandname="AddtoView" CommandArgument='<%#Eval("BookID") %>' OnCommand="lbtnProdView_Command">View</asp:LinkButton>
                                </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                </tr>
                                <tr>
                                <td>
                                    <asp:LinkButton ID="lbtnAddToCart" runat="server" OnCommand="lbtnAddToCart_Command" CommandName="AddToCart" CommandArgument='<%#Eval("BookID")%>'>ADD TO CART</asp:LinkButton>
                                </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                </tr>
                                </table>
                    </ItemTemplate>
                </asp:DataList>
            </div>
        </div>
    </div>
        <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
    </form>
</body>
</html>
