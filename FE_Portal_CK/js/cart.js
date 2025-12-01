document.addEventListener("DOMContentLoaded", async () => {
    await loadCart();

    document.getElementById("btnClearCart").onclick = clearCart;
    document.getElementById("btnCheckout").onclick = checkout;
});

async function loadCart() {
    try {
        const res = await api.get("/api/cart");
        const tbody = document.getElementById("cartBody");
        const totalEl = document.getElementById("cartTotal");

        if (!res.data.items || res.data.items.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="5" class="text-center text-muted py-4">
                        Giỏ hàng trống
                    </td>
                </tr>`;
            totalEl.textContent = "0";
            return;
        }

        tbody.innerHTML = res.data.items
            .map(
                (item) => `
            <tr>
                <td>${item.tenSanPham}</td>
                <td>${item.gia.toLocaleString("vi-VN")} đ</td>
                <td>
                    <input type="number" min="1" value="${item.soLuong}" class="form-control form-control-sm"
                        onchange="updateQuantity(${item.sanPhamId}, this.value)" />
                </td>
                <td>${item.thanhTien.toLocaleString("vi-VN")} đ</td>
                <td>
                    <button class="btn btn-sm btn-outline-danger" onclick="removeItem(${item.sanPhamId})">
                        Xóa
                    </button>
                </td>
            </tr>
        `
            )
            .join("");

        totalEl.textContent = res.data.total.toLocaleString("vi-VN");
    } catch (error) {
        console.error(error);
        if (error.response && error.response.status === 401) {
            alert("Vui lòng đăng nhập để xem giỏ hàng");
            window.location.href = "login.html";
        }
    }
}

async function updateQuantity(sanPhamId, soLuong) {
    try {
        await api.put("/api/cart/update", { sanPhamId, soLuong: Number(soLuong) });
        await loadCart();
    } catch (error) {
        console.error(error);
    }
}

async function removeItem(sanPhamId) {
    try {
        await api.delete(`/api/cart/remove/${sanPhamId}`);
        await loadCart();
    } catch (error) {
        console.error(error);
    }
}

async function clearCart() {
    try {
        await api.delete("/api/cart/clear");
        await loadCart();
    } catch (error) {
        console.error(error);
    }
}

async function checkout() {
    try {
        await api.post("/api/orders");
        alert("Đặt hàng thành công!");
        await loadCart();
    } catch (error) {
        console.error(error);
        alert("Đặt hàng thất bại");
    }
}


