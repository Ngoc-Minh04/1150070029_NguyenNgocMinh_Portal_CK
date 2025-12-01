let currentReceiverId = null;

document.addEventListener("DOMContentLoaded", async () => {
    await loadConversations();

    const form = document.getElementById("messageForm");
    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        await sendMessage();
    });
});

async function loadConversations() {
    try {
        const res = await api.get("/api/messages/conversations");
        const list = document.getElementById("conversationList");

        if (!res.data || res.data.length === 0) {
            list.innerHTML =
                '<li class="list-group-item text-muted">Chưa có cuộc trò chuyện nào.</li>';
            return;
        }

        list.innerHTML = res.data
            .map(
                (c) => `
            <li class="list-group-item list-group-item-action"
                onclick="selectConversation(${c.userId})">
                <div class="fw-bold">User #${c.userId}</div>
                <div class="small text-muted text-truncate">
                    ${c.lastMessage.noiDung || ""}
                </div>
            </li>
        `
            )
            .join("");
    } catch (error) {
        console.error(error);
        if (error.response && error.response.status === 401) {
            alert("Vui lòng đăng nhập để dùng chat");
            window.location.href = "login.html";
        }
    }
}

async function selectConversation(userId) {
    currentReceiverId = userId;
    await loadMessages();
}

async function loadMessages() {
    if (!currentReceiverId) return;

    try {
        const res = await api.get(`/api/messages/${currentReceiverId}`);
        const box = document.getElementById("messagesBox");

        box.innerHTML = res.data
            .map(
                (m) => `
            <div class="mb-2 ${m.nguoiGuiId === currentReceiverId ? "" : "text-end"}">
                <div class="d-inline-block px-3 py-2 rounded-3 ${
                    m.nguoiGuiId === currentReceiverId
                        ? "bg-light text-dark"
                        : "bg-primary text-white"
                }">
                    ${m.noiDung || ""}
                </div>
            </div>
        `
            )
            .join("");

        box.scrollTop = box.scrollHeight;
    } catch (error) {
        console.error(error);
    }
}

async function sendMessage() {
    if (!currentReceiverId) {
        alert("Vui lòng chọn cuộc trò chuyện trước.");
        return;
    }

    const input = document.getElementById("messageInput");
    const text = input.value.trim();
    if (!text) return;

    try {
        await api.post("/api/messages", {
            nguoiNhanId: currentReceiverId,
            noiDung: text,
        });
        input.value = "";
        await loadMessages();
    } catch (error) {
        console.error(error);
    }
}


