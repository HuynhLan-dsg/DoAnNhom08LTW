/*Cách này sẽ chuyển các lệnh alert() của JavaScript thành Toast tự biến mất sau 3 giây, không cần sửa từng Controller hay file JS.*/

// Hiển thị thông báo Toast thay cho alert
window.alert = function (noiDung) {

    // Xóa thông báo cũ nếu có
    var thongBaoCu = document.getElementById("thong-bao-toast");

    if (thongBaoCu) {
        thongBaoCu.remove();
    }

    // Tạo thông báo
    var thongBao = document.createElement("div");

    thongBao.id = "thong-bao-toast";
    thongBao.textContent = String(noiDung ?? "");

    // Giao diện thông báo
    thongBao.style.position = "fixed";
    thongBao.style.top = "25px";
    thongBao.style.right = "25px";
    thongBao.style.maxWidth = "350px";
    thongBao.style.padding = "15px 22px";
    thongBao.style.backgroundColor = "#ffffff";
    thongBao.style.color = "#333333";
    thongBao.style.borderLeft = "5px solid #db4444";
    thongBao.style.borderRadius = "8px";
    thongBao.style.boxShadow = "0 4px 20px rgba(0,0,0,0.18)";
    thongBao.style.fontSize = "14px";
    thongBao.style.zIndex = "99999";

    document.body.appendChild(thongBao);

    // Tự biến mất sau 3 giây
    setTimeout(function () {
        thongBao.remove();
    }, 100000);
};