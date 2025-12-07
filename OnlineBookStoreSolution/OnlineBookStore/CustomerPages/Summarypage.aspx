<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Summarypage.aspx.cs" Inherits="OnlineBookStore.CustomerPages.Summarypage" %>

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
                    <a href="OrderSummaryPage.aspx">My Order</a>
                </div>                  
                <div class="menu-item">                    
                    <asp:Button ID="btnLogout" runat="server" Text="LOGOUT" class="btn btn-white" OnClick="btnLogout_Click"/>
                </div>
                
            </div>
        </div>
    </div>
    <div class="main-container form-holder">
        <div class="main-content container">
            <div class="form-heder">Summary Page</div>
            <div class="form-group">
                <div class="btn-holder mb-4">
                <asp:Button ID="btnRedirectHome" runat="server" Text="Continue shopping"  class="btn btn-white" OnClick="btnRedirectHome_Click"/><br />
                </div>
                <asp:Label ID="lblMessage" runat="server" class="form-heder" Text="Thank you for ordering:)"></asp:Label><br />
                <asp:Label ID="lblOrderID" runat="server" Text="OrderId :"></asp:Label><br />
                <asp:Label ID="lblOrderIDDisplay" runat="server" Text=""></asp:Label><br />
                <asp:Label ID="lblPrice" runat="server" Text="Total amount to be paid: "></asp:Label><br />
                <asp:Label ID="lblPriceDisplay" runat="server" Text=""></asp:Label><br />            
        </div>
    </div>
    </form>
</body>
</html>
