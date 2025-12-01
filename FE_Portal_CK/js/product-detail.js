function getQueryParam(name) {
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get(name);
}

let currentProductId = 0;

document.addEventListener("DOMContentLoaded", async () => {
    const id = getQueryParam("id");
    if (!id) {
        alert("Không tìm thấy sản phẩm");
        return;
    }
    currentProductId = Number(id);

    await Promise.all([loadProduct(id), loadReviews(id)]);

    document.getElementById("btnAddToCart").onclick = () => addToCart(id);

    const form = document.getElementById("reviewForm");
    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        await submitReview();
    });
});

async function loadProduct(id) {
    try {
        const res = await api.get(`/api/products/${id}`);
        const p = res.data;
        document.getElementById("productImage").src =
            p.hinhAnh || "https://via.placeholder.com/400x300";
        document.getElementById("productName").textContent = p.tenSanPham;
        document.getElementById("productPrice").textContent =
            p.gia.toLocaleString("vi-VN") + " đ";
        document.getElementById("productDesc").textContent = p.moTa || "";
    } catch (error) {
        console.error(error);
        alert("Không tải được thông tin sản phẩm");
    }
}

async function loadReviews(id) {
    try {
        const res = await api.get(`/api/reviews/product/${id}`);
        const list = document.getElementById("reviewsList");
        if (!res.data || res.data.length === 0) {
            list.innerHTML = `<li class="list-group-item text-muted">Chưa có đánh giá nào.</li>`;
            return;
        }

        list.innerHTML = res.data
            .map(
                (r) => `
            <li class="list-group-item">
                <div class="d-flex justify-content-between">
                    <strong>${r.tenNguoiDung || "Người dùng"}</strong>
                    <span class="badge bg-warning text-dark">${r.diem}/5</span>
                </div>
                <div class="small text-muted mb-1">
                    ${r.ngayDanhGia ? new Date(r.ngayDanhGia).toLocaleString("vi-VN") : ""}
                </div>
                <div>${r.noiDung || ""}</div>
            </li>
        `
            )
            .join("");
    } catch (error) {
        console.error(error);
    }
}

async function addToCart(id) {
    try {
        await api.post("/api/cart/add", { sanPhamId: Number(id), soLuong: 1 });
        alert("Đã thêm vào giỏ hàng");
    } catch (error) {
        console.error(error);
        if (error.response && error.response.status === 401) {
            alert("Vui lòng đăng nhập để thêm vào giỏ hàng");
            window.location.href = "login.html";
        }
    }
}

async function submitReview() {
    const msg = document.getElementById("reviewMsg");
    msg.classList.add("d-none");

    const payload = {
        sanPhamId: currentProductId,
        diem: Number(document.getElementById("reviewScore").value),
        noiDung: document.getElementById("reviewContent").value,
    };

    try {
        await api.post("/api/reviews", payload);
        msg.textContent = "Gửi đánh giá thành công.";
        msg.className = "alert alert-success mt-3";
        await loadReviews(currentProductId);
        document.getElementById("reviewForm").reset();
    } catch (error) {
        console.error(error);
        msg.textContent =
            error.response?.data?.message || "Gửi đánh giá thất bại.";
        msg.className = "alert alert-danger mt-3";
    }

    msg.classList.remove("d-none");
}


