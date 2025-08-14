<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietSanPham.aspx.cs" Inherits="DoAnCDIO3.page.ChiTietSanPham" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css">
    <div>
        <h1>Thông tin sản phẩm</h1>
    </div>


    <link href="../Content/ChiTietSanPham.css" rel="stylesheet" />
    <asp:DetailsView ID="dvChiTiet" runat="server" AutoGenerateRows="False" CssClass="product-details-view">

        <Fields>
            <asp:TemplateField>
                <ItemTemplate>
                    <div class="product-detail-container">
                        <div class="product-image">
                            <asp:Image ID="imgSanPham" runat="server" ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>' Width="300px" />
                        </div>
                        <div class="product-info">
                            <h2><%# Eval("TenSP") %></h2>
                            <p><strong>Mô tả:</strong> <%# Eval("MoTa") %></p>
                            <p><strong>Giá:</strong> <%# String.Format("{0:N0} VNĐ", Eval("Gia")) %></p>
                            <p><strong>Size:</strong> <%# Eval("Size") %></p>
                            <p><strong>Màu sắc:</strong> <%# Eval("MauSac") %></p>
                            <div class="shop-card__qty"> Số lượng:
                        <button type="button" class="qty-btn" onclick="decreaseQty(this)">-</button>
                        <asp:TextBox ID="txtSoLuong" runat="server" Text="1" CssClass="shop-card__input" />
                        <button type="button" class="qty-btn" onclick="increaseQty(this)">+</button>
                    </div>
                            <asp:LinkButton ID="btnThemVaoGio" runat="server" CssClass="shop-card__add-button" CommandArgument='<%# Eval("MaSP") %>' CommandName="ThemVaoGio" OnCommand="ThemVaoGio_Command">
                          <i class="fas fa-cart-plus"></i> Thêm vào giỏ
                    </asp:LinkButton>
                        </div>
                         <script src="../Scripts/DSSanPham.js"></script>
                    </div>
                </ItemTemplate>
            </asp:TemplateField>
        </Fields>
    </asp:DetailsView>


</asp:Content>
