document.addEventListener("DOMContentLoaded", async () => {
    await loadOrders();
});

async function loadOrders() {
    try {
        const res = await api.get("/api/orders");
        const tbody = document.getElementById("ordersBody");

        if (!res.data || res.data.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="5" class="text-center text-muted py-4">
                        Bạn chưa có đơn hàng nào.
                    </td>
                </tr>`;
            return;
        }

        tbody.innerHTML = res.data
            .map(
                (o, index) => `
            <tr>
                <td>${index + 1}</td>
                <td>${o.ngayDat ? new Date(o.ngayDat).toLocaleString("vi-VN") : ""}</td>
                <td>${o.trangThai}</td>
                <td>${(o.tongTien || 0).toLocaleString("vi-VN")} đ</td>
                <td>
                    <button class="btn btn-sm btn-outline-primary" onclick="payOrder(${o.id})">
                        Thanh toán COD
                    </button>
                </td>
            </tr>
        `
            )
            .join("");
    } catch (error) {
        console.error(error);
        if (error.response && error.response.status === 401) {
            alert("Vui lòng đăng nhập để xem đơn hàng");
            window.location.href = "login.html";
        }
    }
}

async function payOrder(orderId) {
    try {
        await api.post("/api/payments", { donHangId: orderId, phuongThuc: "COD" });
        alert("Đã tạo thanh toán COD cho đơn hàng.");
    } catch (error) {
        console.error(error);
        alert("Thanh toán thất bại.");
    }
}


