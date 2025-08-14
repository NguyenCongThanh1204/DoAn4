<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DonHang.aspx.cs" Inherits="DoAnCDIO3.page.DonHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="../Content/DonHang.css" rel="stylesheet" />
    <h2>Xác nhận mua hàng</h2>
    <asp:GridView ID="gvXacNhan" runat="server" AutoGenerateColumns="False" CssClass="cart-table" DataKeyNames="Gia">
        <Columns>
            <asp:BoundField DataField="TenSP" HeaderText="Tên sản phẩm" />
            <asp:BoundField DataField="Gia" HeaderText="Đơn giá" DataFormatString="{0:N0}" />
            <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
            <asp:TemplateField HeaderText="Thành tiền">
                <ItemTemplate>
                    <%# (Convert.ToDecimal(Eval("Gia")) * Convert.ToInt32(Eval("SoLuong"))).ToString("N0") %>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <div class="cart-actions">
        <asp:Label ID="lblTongTien" runat="server" CssClass="total-price" />
        <br />        
        <asp:Button ID="btnHuy" runat="server" CssClass="btn-action btn-delete" Text="Hủy" PostBackUrl="~/page/GioHang.aspx" />
        <asp:Button ID="btnXacNhan" runat="server" CssClass="btn-action btn-buy" Text="Xác nhận mua hàng" OnClick="btnXacNhan_Click" />
    </div>
</asp:Content>
