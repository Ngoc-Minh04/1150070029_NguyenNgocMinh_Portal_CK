const API_BASE_URL = "https://localhost:7222"; // chỉnh lại port cho khớp với BE

const api = axios.create({
    baseURL: API_BASE_URL,
});

api.interceptors.request.use((config) => {
    const token = localStorage.getItem("token");
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

function setCurrentUserUi() {
    const userJson = localStorage.getItem("user");
    const btnLogin = document.getElementById("btnLogin");
    const btnRegister = document.getElementById("btnRegister");
    const btnUser = document.getElementById("btnUser");
    const adminLink = document.getElementById("adminLink");

    if (!btnUser) return;

    if (userJson) {
        const user = JSON.parse(userJson);
        btnUser.classList.remove("d-none");
        btnUser.textContent = user.email || user.hoTen || "Tài khoản";
        btnUser.onclick = () => {
            if (confirm("Đăng xuất tài khoản?")) {
                localStorage.removeItem("token");
                localStorage.removeItem("user");
                window.location.reload();
            }
        };
        if (btnLogin) btnLogin.classList.add("d-none");
        if (btnRegister) btnRegister.classList.add("d-none");

        // Hiển thị link quản trị cho Admin/Seller
        if (adminLink && (user.role === "Admin" || user.role === "Seller")) {
            adminLink.classList.remove("d-none");
        }
    } else {
        btnUser.classList.add("d-none");
        if (btnLogin) btnLogin.classList.remove("d-none");
        if (btnRegister) btnRegister.classList.remove("d-none");
        if (adminLink) adminLink.classList.add("d-none");
    }
}

document.addEventListener("DOMContentLoaded", setCurrentUserUi);


