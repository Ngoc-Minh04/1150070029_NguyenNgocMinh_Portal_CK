document.addEventListener("DOMContentLoaded", async () => {
    await loadProfile();

    const form = document.getElementById("profileForm");
    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        await saveProfile();
    });
});

let currentUserId = 0;

async function loadProfile() {
    try {
        const res = await api.get("/api/auth/me");
        const u = res.data;
        currentUserId = u.id;

        document.getElementById("hoTen").value = u.hoTen || "";
        document.getElementById("email").value = u.email || "";
        document.getElementById("soDienThoai").value = u.soDienThoai || "";
        document.getElementById("diaChi").value = u.diaChi || "";
    } catch (error) {
        console.error(error);
        if (error.response && error.response.status === 401) {
            alert("Vui lòng đăng nhập để xem hồ sơ");
            window.location.href = "login.html";
        }
    }
}

async function saveProfile() {
    const msg = document.getElementById("profileMsg");
    msg.classList.add("d-none");

    const payload = {
        hoTen: document.getElementById("hoTen").value,
        soDienThoai: document.getElementById("soDienThoai").value,
        diaChi: document.getElementById("diaChi").value,
        matKhauHienTai: document.getElementById("matKhauHienTai").value || null,
        matKhauMoi: document.getElementById("matKhauMoi").value || null,
    };

    try {
        await api.put(`/api/accounts/${currentUserId}`, payload);
        msg.textContent = "Cập nhật hồ sơ thành công.";
        msg.className = "alert alert-success mt-3";
    } catch (error) {
        console.error(error);
        msg.textContent =
            error.response?.data?.message || "Cập nhật hồ sơ thất bại.";
        msg.className = "alert alert-danger mt-3";
    }

    msg.classList.remove("d-none");
}


