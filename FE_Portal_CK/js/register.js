const registerForm = document.getElementById("registerForm");
const registerError = document.getElementById("registerError");
const registerSuccess = document.getElementById("registerSuccess");

registerForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    registerError.classList.add("d-none");
    registerSuccess.classList.add("d-none");

    const hoTen = document.getElementById("hoTen").value;
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    try {
        await api.post("/api/auth/register", {
            hoTen,
            email,
            matKhau: password,
        });

        registerSuccess.textContent = "Đăng ký thành công. Vui lòng đăng nhập.";
        registerSuccess.classList.remove("d-none");
        registerForm.reset();
    } catch (error) {
        console.error(error);
        registerError.textContent =
            error.response?.data?.message || "Đăng ký thất bại";
        registerError.classList.remove("d-none");
    }
});


