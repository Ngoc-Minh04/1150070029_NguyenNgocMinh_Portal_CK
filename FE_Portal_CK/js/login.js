const loginForm = document.getElementById("loginForm");
const loginError = document.getElementById("loginError");

loginForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    loginError.classList.add("d-none");

    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    try {
        const res = await api.post("/api/auth/login", {
            email,
            matKhau: password,
        });

        // Lưu token trước để gọi /me
        localStorage.setItem("token", res.data.token);

        try {
            const me = await api.get("/api/auth/me");
            localStorage.setItem("user", JSON.stringify(me.data));
        } catch {
            // fallback nếu /me lỗi, chỉ lưu email
            localStorage.setItem("user", JSON.stringify({ email }));
        }

        window.location.href = "index.html";
    } catch (error) {
        console.error(error);
        loginError.textContent =
            error.response?.data?.message || "Đăng nhập thất bại";
        loginError.classList.remove("d-none");
    }
});


