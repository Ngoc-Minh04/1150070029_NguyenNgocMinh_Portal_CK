document.addEventListener("DOMContentLoaded", async () => {
    await loadStats();
    await loadTopProducts();
});

async function loadStats() {
    try {
        const res = await api.get("/api/dashboard/stats");
        document.getElementById("statOrders").textContent = res.data.totalOrders;
        document.getElementById("statRevenue").textContent =
            res.data.totalRevenue.toLocaleString("vi-VN") + " đ";
        document.getElementById("statProducts").textContent = res.data.totalProducts;
    } catch (error) {
        console.error(error);
        if (error.response && error.response.status === 403) {
            alert("Bạn không có quyền truy cập trang này (chỉ Admin/Seller).");
            window.location.href = "index.html";
        }
    }
}

async function loadTopProducts() {
    try {
        const res = await api.get("/api/dashboard/top-products");
        const tbody = document.getElementById("topProductsBody");
        tbody.innerHTML = res.data
            .map(
                (p, index) => `
            <tr>
                <td>${index + 1}</td>
                <td>${p.tenSanPham}</td>
                <td>${p.soLuongBan}</td>
                <td>${p.doanhThu.toLocaleString("vi-VN")} đ</td>
            </tr>
        `
            )
            .join("");
    } catch (error) {
        console.error(error);
    }
}


