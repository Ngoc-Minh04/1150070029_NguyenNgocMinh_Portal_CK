document.addEventListener("DOMContentLoaded", async () => {
    try {
        const [featuredRes, newRes] = await Promise.all([
            api.get("/api/products/featured"),
            api.get("/api/products/new"),
        ]);

        renderProducts("featuredProducts", featuredRes.data);
        renderProducts("newProducts", newRes.data);
    } catch (error) {
        console.error(error);
    }
});

function renderProducts(containerId, products) {
    const container = document.getElementById(containerId);
    if (!container) return;

    container.innerHTML = products
        .map(
            (p) => `
        <div class="col-6 col-md-3">
            <div class="card card-product h-100 border-0 shadow-sm">
                <img src="${p.hinhAnh || "https://via.placeholder.com/300x200"}" class="card-img-top" alt="${p.tenSanPham}" />
                <div class="card-body d-flex flex-column">
                    <h5 class="card-title fs-6">${p.tenSanPham}</h5>
                    <p class="card-text text-primary fw-bold mb-1">
                        ${p.gia.toLocaleString("vi-VN")} đ
                    </p>
                    <button class="btn btn-sm btn-outline-primary mt-auto" onclick="addToCart(${p.id})">
                        Thêm vào giỏ
                    </button>
                </div>
            </div>
        </div>
    `
        )
        .join("");
}

async function addToCart(productId) {
    try {
        await api.post("/api/cart/add", { sanPhamId: productId, soLuong: 1 });
        alert("Đã thêm vào giỏ hàng");
    } catch (error) {
        if (error.response && error.response.status === 401) {
            alert("Vui lòng đăng nhập để thêm vào giỏ hàng");
            window.location.href = "login.html";
        } else {
            alert("Có lỗi xảy ra");
        }
    }
}


