<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerCartPage.aspx.cs" Inherits="OnlineBookStore.Cart.WebForm1" %>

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
            <div class="search-holder">
                <div class="form-group">
                    <input type="text" placeholder="Search for products" class="form-control" />

                    <div class="btn-discover"">
                        <svg xmlns=" http://www.w3.org/2000/svg" height="136pt" version="1.1"
                        viewBox="-1 0 136 136.21852" width="136pt">
                        <g id="surface1">
                            <path
                                d="M 93.148438 80.832031 C 109.5 57.742188 104.03125 25.769531 80.941406 9.421875 C 57.851562 -6.925781 25.878906 -1.460938 9.53125 21.632812 C -6.816406 44.722656 -1.351562 76.691406 21.742188 93.039062 C 38.222656 104.707031 60.011719 105.605469 77.394531 95.339844 L 115.164062 132.882812 C 119.242188 137.175781 126.027344 137.347656 130.320312 133.269531 C 134.613281 129.195312 134.785156 122.410156 130.710938 118.117188 C 130.582031 117.980469 130.457031 117.855469 130.320312 117.726562 Z M 51.308594 84.332031 C 33.0625 84.335938 18.269531 69.554688 18.257812 51.308594 C 18.253906 33.0625 33.035156 18.269531 51.285156 18.261719 C 69.507812 18.253906 84.292969 33.011719 84.328125 51.234375 C 84.359375 69.484375 69.585938 84.300781 51.332031 84.332031 C 51.324219 84.332031 51.320312 84.332031 51.308594 84.332031 Z M 51.308594 84.332031 "
                                style=" stroke:none;fill-rule:nonzero;fill:#5bd0e6;fill-opacity:1;" />
                        </g>
                        </svg>
                    </div>
                </div>
            </div>
            <div class="header-menu d-flex">
                <div class="menu-item">
                    <a href="CustomerHomePage.aspx">Home</a>
                </div>
                <div class="menu-item">
                    <a href="OrderSummaryPage.aspx">My Orders</a>
                </div>                
                <div class="menu-item">
                    <asp:Button ID="btnLogout" runat="server" Text="Logout" class="btn btn-white" OnClick="btnLogout_Click"/>
                </div>
                <div class="menu-item">
                    <asp:Button ID="btnRegister" runat="server" Text="Signup" class="btn btn-white-outline" OnClick="btnRegister_Click"/>
                </div>
                
            </div>
        </div>
    </div>
    <div class="main-container cart-holder">
        <div class="main-content container">
            <div class="page-header-text">Shopping Cart</div>
            <asp:Button ID="btnRedirectHome" runat="server" Text="Continue shopping" class="btn btn-primary" OnClick="btnRedirectHome_Click1"/>
            <div class="cart-product-detials-holder d-flex mx--15">

                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                <asp:DataList ID="dlCartProducts" runat="server">
                    <ItemTemplate>
                        <table style="width: 100%; height: 202px;">
                            <tr>
                                <td rowspan="4">
                                    <asp:Image ID="imgBookCoverImage" runat="server" ImageUrl='<%#Eval("BookcoverImage") %>' width=" 100px" Height="100px"/>
                                </td>
                                <td>
                                    <span>Book title:</span>
                                    <asp:Label ID="lblBookTitle" runat="server" Text='<%#Eval("BookTitle") %>'></asp:Label>
                                    <asp:Button ID="btnDelete" runat="server" Text="X" commandArgument="<%#((DataListItem)Container).ItemIndex %>" OnCommand="btnDelete_Command"/>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <span>Quantity:</span>
                                    <asp:Button ID="btnDecrement" runat="server" Text="-" CommandName="Decrement" CommandArgument="<%#((DataListItem)Container).ItemIndex %>" OnCommand="btnDecrement_Command"/>                               
                                    <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("Quantity") %>'></asp:Label>
                                    <asp:Button ID="btnIncrement" runat="server" Text="+" CommandName="Increment" CommandArgument="<%#((DataListItem)Container).ItemIndex %>" OnCommand="btnIncrement_Command"/>
                                    <asp:TextBox ID="txtQuantity" runat="server" Text='<%# Eval("Quantity") %>'></asp:TextBox>
                                    <asp:Button ID="btnUpdateQuantity" runat="server" Text="Update"  CommandArgument="<%#((DataListItem)Container).ItemIndex%>" OnCommand="btnUpdateQuantity_Command"/>                                    
                                    <asp:HiddenField ID="hfBookID" runat="server" Value='<%#Eval("BookID") %>'/>
                                    <asp:HiddenField ID="hfCartID" runat="server" Value='<%#Eval("CartID") %>'/>

                                </td>
                                <td>&nbsp;</td>                   
                            </tr>
                            <tr>
                                <td>
                                    <span>Supplier Name:</span>
                                    <asp:Label ID="lblSupplierID" runat="server" Text='<%#Eval("SupplierName") %>'></asp:Label>    
                                </td>
                                <caption>
                                    <tr>
                                        <td>&nbsp;</td>
                                    </tr>
                                </caption>
                            </tr>
                            <tr>
                                <td>
                                    <span>Total:</span>
                                    <asp:Label ID="lblTotal" runat="server" Text='<%#Eval("Total")%>'></asp:Label>
                                </td>
                                <td>&nbsp;</td>                        
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:DataList>

                <div class="car-detials-holder w-30 px-15">
                    <div class="px-15 car-detials box-shadow">
                        <div class="sub-header-text p-10">
                            Price Details
                        </div>
                        <div class="d-flex align-items-center justify-content-between f-15 p-10">
                            <div class="primary-color">Price (1 item)</div>
                            <div class="d-flex align-items-center">
                                <span class="icon icon-rupee">
                                    <svg version="1.1" id="Capa_1" xmlns="http://www.w3.org/2000/svg"
                                        xmlns:xlink="http://www.w3.org/1999/xlink" x="0px" y="0px" width="401.998px"
                                        height="401.998px" viewBox="0 0 401.998 401.998"
                                        style="enable-background:new 0 0 401.998 401.998;" xml:space="preserve">
                                        <g>
                                            <path
                                                d="M326.62,91.076c-1.711-1.713-3.901-2.568-6.563-2.568h-48.82c-3.238-15.793-9.329-29.502-18.274-41.112h66.52
                                                c2.669,0,4.853-0.856,6.57-2.565c1.704-1.712,2.56-3.903,2.56-6.567V9.136c0-2.666-0.855-4.853-2.56-6.567
                                                C324.334,0.859,322.15,0,319.481,0H81.941c-2.666,0-4.853,0.859-6.567,2.568c-1.709,1.714-2.568,3.901-2.568,6.567v37.972
                                                c0,2.474,0.904,4.615,2.712,6.423s3.949,2.712,6.423,2.712h41.399c40.159,0,65.665,10.751,76.513,32.261H81.941
                                                c-2.666,0-4.856,0.855-6.567,2.568c-1.709,1.715-2.568,3.901-2.568,6.567v29.124c0,2.664,0.855,4.854,2.568,6.563
                                                c1.714,1.715,3.905,2.568,6.567,2.568h121.915c-4.188,15.612-13.944,27.506-29.268,35.691
                                                c-15.325,8.186-35.544,12.279-60.67,12.279H81.941c-2.474,0-4.615,0.905-6.423,2.712c-1.809,1.809-2.712,3.951-2.712,6.423v36.263
                                                c0,2.478,0.855,4.571,2.568,6.282c36.543,38.828,83.939,93.165,142.182,163.025c1.715,2.286,4.093,3.426,7.139,3.426h55.672
                                                c4.001,0,6.763-1.708,8.281-5.141c1.903-3.426,1.53-6.662-1.143-9.708c-55.572-68.143-99.258-119.153-131.045-153.032
                                                c32.358-3.806,58.625-14.277,78.802-31.404c20.174-17.129,32.449-39.403,36.83-66.811h47.965c2.662,0,4.853-0.854,6.563-2.568
                                                c1.715-1.709,2.573-3.899,2.573-6.563V97.646C329.193,94.977,328.335,92.79,326.62,91.076z" />
                                        </g>
                                    </svg>
                                </span>               
                                <asp:Label ID="lblGrandTotal" runat="server" Text=""></asp:Label>
                            </div>
                        </div>

                        <div class="d-flex align-items-center justify-content-between f-15 p-10">
                            <div class="primary-color">Delivery Charges</div>
                            <div class="d-flex align-items-center">
                                <span>free</span>
                            </div>
                        </div>
                        <div class="btn-holder p-10">                         
                            <asp:Button ID="btnCheckout" runat="server" Text="Proceed to Checkout" class="btn btn-primary w-100" OnClick="btnCheckout_Click"/>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
