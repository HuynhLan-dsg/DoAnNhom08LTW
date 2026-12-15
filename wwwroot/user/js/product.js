// ===== AJAX DANH SÁCH SẢN PHẨM =====

// Lấy các thành phần trên giao diện
const boLocSanPham =
    document.getElementById("bo-loc-san-pham");

const danhSachSanPham =
    document.getElementById("danh-sach-san-pham");

const thongBaoSanPham =
    document.getElementById("thong-bao-san-pham");

let yeuCauSanPham = null;


// 1. Đồng bộ bộ lọc theo đường dẫn hiện tại
function capNhatBoLoc(duongDan) {

    const diaChi = new URL(
        duongDan, window.location.origin);

    const thamSo = diaChi.searchParams;

    const cacTruong =
        boLocSanPham.querySelectorAll(
            "input[name], select[name]");

    for (const truong of cacTruong) {

        let giaTri = thamSo.get(truong.name);

        if (giaTri == null) {

            if (truong.name === "sapXep") {
                giaTri = "moi";
            }
            else {
                giaTri = "";
            }
        }

        truong.value = giaTri;
    }
}


// 2. Tải danh sách sản phẩm bằng AJAX
async function taiDanhSachSanPham(
    duongDan, luuLichSu = true) {

    // Hủy yêu cầu cũ nếu người dùng thao tác liên tục
    if (yeuCauSanPham != null) {
        yeuCauSanPham.abort();
    }

    const yeuCauMoi = new AbortController();

    yeuCauSanPham = yeuCauMoi;

    // Hiển thị thông báo đang tải
    thongBaoSanPham.hidden = false;

    thongBaoSanPham.textContent =
        "Đang tải danh sách sản phẩm...";

    danhSachSanPham.style.opacity = "0.5";

    try {

        // Gửi yêu cầu đến ProductController
        const phanHoi = await fetch(duongDan, {

            method: "GET",

            headers: {
                "X-Requested-With": "XMLHttpRequest"
            },

            cache: "no-store",

            signal: yeuCauMoi.signal
        });

        // Kiểm tra kết quả trả về
        if (!phanHoi.ok) {
            throw new Error("Không thể tải sản phẩm");
        }

        if (phanHoi.redirected) {
            window.location.href = phanHoi.url;
            return;
        }

        // Nhận nội dung Partial View
        const noiDung = await phanHoi.text();

        // Không sử dụng kết quả của yêu cầu đã bị thay thế
        if (yeuCauSanPham !== yeuCauMoi) {
            return;
        }

        // Chỉ cập nhật danh sách sản phẩm
        danhSachSanPham.innerHTML = noiDung;

        // Cập nhật đường dẫn trên trình duyệt
        if (luuLichSu) {

            window.history.pushState(
                null, "", duongDan);
        }

        // Đồng bộ lại thông tin bộ lọc
        capNhatBoLoc(duongDan);

        // Ẩn thông báo khi tải thành công
        thongBaoSanPham.hidden = true;

    }
    catch (loi) {

        // Không báo lỗi khi chủ động hủy yêu cầu cũ
        if (loi.name === "AbortError") {
            return;
        }

        if (yeuCauSanPham === yeuCauMoi) {

            thongBaoSanPham.hidden = false;

            thongBaoSanPham.textContent =
                "Không thể tải sản phẩm. Vui lòng thử lại.";
        }
    }
    finally {

        // Chỉ kết thúc trạng thái tải của yêu cầu mới nhất
        if (yeuCauSanPham === yeuCauMoi) {

            danhSachSanPham.style.opacity = "1";

            yeuCauSanPham = null;
        }
    }
}


// 3. Xử lý tìm kiếm và áp dụng bộ lọc
boLocSanPham.addEventListener(
    "submit", function (suKien) {

        // Ngăn tải lại toàn bộ trang
        suKien.preventDefault();

        // Lấy dữ liệu người dùng nhập
        const duLieu = new FormData(boLocSanPham);

        const thamSo = new URLSearchParams(duLieu);

        // Xóa những điều kiện đang để trống
        for (const ten of Array.from(thamSo.keys())) {

            if (thamSo.get(ten).trim() === "") {
                thamSo.delete(ten);
            }
        }

        // Khi lọc lại thì quay về trang đầu tiên
        thamSo.set("trang", "1");

        const duongDan = new URL(
            boLocSanPham.action);

        duongDan.search = thamSo.toString();

        taiDanhSachSanPham(duongDan.href);
    }
);


// 4. Xử lý khi bấm xóa bộ lọc
document.getElementById("xoa-bo-loc")
    .addEventListener("click", function (suKien) {

        suKien.preventDefault();

        taiDanhSachSanPham(this.href);
    });


// 5. Xử lý phân trang và xem tất cả sản phẩm
danhSachSanPham.addEventListener(
    "click", function (suKien) {

        // Tìm liên kết phân trang hoặc xóa bộ lọc
        const lienKet = suKien.target.closest(
            ".product_pagination a, " +
            "[data-xoa-bo-loc='true']");

        if (lienKet == null) {
            return;
        }

        // Giữ thao tác mở tab mới của trình duyệt
        if (suKien.ctrlKey || suKien.metaKey ||
            suKien.shiftKey || suKien.altKey) {
            return;
        }

        // Ngăn tải lại toàn bộ trang
        suKien.preventDefault();

        // Tải nội dung bằng AJAX
        taiDanhSachSanPham(lienKet.href);
    }
);


// 6. Xử lý nút quay lại và tiến tới của trình duyệt
window.addEventListener(
    "popstate", function () {

        taiDanhSachSanPham(
            window.location.href, false);
    }
);

// ====================================