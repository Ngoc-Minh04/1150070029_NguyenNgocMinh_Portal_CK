document.addEventListener("DOMContentLoaded", async () => {
    await loadCategories();
    await loadProducts();

    const form = document.getElementById("searchForm");
    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        await loadProducts();
    });

    const categorySelect = document.getElementById("categorySelect");
    categorySelect.addEventListener("change", loadProducts);
});

async function loadCategories() {
    try {
        const res = await api.get("/api/categories");
        const select = document.getElementById("categorySelect");
        res.data.forEach((c) => {
            const opt = document.createElement("option");
            opt.value = c.id;
            opt.textContent = c.tenDanhMuc;
            select.appendChild(opt);
        });
    } catch (error) {
        console.error(error);
    }
}

async function loadProducts() {
    const search = document.getElementById("searchInput").value;
    const categoryId = document.getElementById("categorySelect").value;

    try {
        const res = await api.get("/api/products", {
            params: {
                search: search || undefined,
                categoryId: categoryId || undefined,
            },
        });

        const list = document.getElementById("productList");
        list.innerHTML = res.data.items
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
    } catch (error) {
        console.error(error);
    }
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


