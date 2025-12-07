<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BookDetailsPage.aspx.cs" Inherits="OnlineBookStore.CustomerPages.ProductDetailsPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Styles/style.css">
    <script src="../Scripts/jquery-3.6.0.min.js"></script>
    <script src="../Scripts/jquery.validate.min.js"></script>
    <script src="../Scripts/BookQuantityValidation.js"></script>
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
                    <a href="OrderSummaryPage.aspx">My Orders</a>
                </div>
                <div class="menu-item">
                    <a href="CustomerHomePage.aspx">Home</a>
                </div>
                <div class="menu-item cart">
                    <asp:Button ID="btnCart" runat="server" Text="Cart" OnClick="btnCart_Click" class="btn btn-white-outline"/>
                </div>
            </div>
        </div>
    </div>
    <div class="main-container product-details-holder">
        <div class="main-content container">
            <div class="product-details-content d-flex">
                <div class="product-img w-40 px-15">
                    <asp:Image ID="imgBookCoverImage" runat="server"/>
                </div>
                <div class="product-details w-60 px-15">
                    <div class="h-50">
                        <asp:Label ID="lblBookTitle" runat="server" Text="Book Name" class="product-name f-18 font-medium"></asp:Label>
                        <div class="product-owner mt-10">
                            <span class="by-text primary-color">by</span>
                            <span class="owner-name secondary-color">
                                <asp:Label ID="lblAuthorName" runat="server" Text="Author"></asp:Label>
                            </span>
                        </div>
                        <div class="product-ratings mt-10">
                            <div class="ratings "></div>
                            <div class="rating-count f-14 font-color-light">
                                <asp:Label ID="lblBookCategory" runat="server" Text="Category"></asp:Label>
                            </div>
                        </div>
                        <div class="product-price mt-10">
                            <span class="icon"></span>
                            <span class="price primary-color f-18 font-bold">
                                <asp:Label ID="lblBookPrice" runat="server" Text="price"></asp:Label>
                            <span class="f-14">00</span></span>
                        </div>
                        <div class="product-availability mt-10">
                            <span class="accent-color f-15">Availability: </span>
                            <span class="primary-color f-16 font-medium">
                                <asp:Label ID="lblBookStock" runat="server" Text="stock"></asp:Label>
                            </span>
                        </div>
                        <div class="product-quantity form-group mt-10">
                            <label class="accent-color mr-5">Quantity:</label>
                            <asp:TextBox ID="txtBookQuantity" name="txtBookQuantity" runat="server"></asp:TextBox>
                            <asp:Label ID="lblInsertMessage" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="product-delivery-date mt-10">
                            <span class="accent-color f-15">ISBN: </span>
                            <span class="primary-color f-16 font-medium">
                                <asp:Label ID="lblBookISBN" runat="server" Text="ISBN"></asp:Label>
                            </span>
                        </div>
                    </div>
                    <div class="product-owner mt-10">
                            <span class="by-text primary-color">Sold by</span>
                            <span class="owner-name secondary-color">
                                <asp:Label ID="lblSupplierName" runat="server" Text="supplier"></asp:Label>
                            </span>
                        </div>
                    <div class="product-desc-btn-holder">
                        <div class="product-description mt-10">
                            <asp:Label ID="lblBookDescription" runat="server" Text="Description....."></asp:Label>
                        </div>
                        <div class="btn-holder mt-10">
                            <asp:Button ID="btnAddToCart" class="btn btn-primary" runat="server" Text="Add to Cart" OnClick="btnAddToCart_Click" />    
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
