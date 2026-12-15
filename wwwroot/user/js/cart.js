// ===== PHẦN THƯ: XỬ LÝ GIỎ HÀNG AJAX =====

// Kiểm tra có đang xử lý giỏ hàng không
let dangXuLyGioHang = false;

// Biến lưu thời gian ẩn thông báo
let henGioThongBao;


// 1. Hiển thị thông báo thành công hoặc thất bại
function hienThongBao(noiDung, thanhCong) {

    const thongBao = document.getElementById(
        "thong-bao-gio-hang"
    );

    if (thongBao == null) {
        return;
    }

    // Gán nội dung thông báo
    thongBao.textContent = noiDung;

    // Thay đổi màu thông báo
    if (thanhCong == true) {

        thongBao.classList.remove("cart_toast_error");

    } else {

        thongBao.classList.add("cart_toast_error");

    }

    // Hiển thị thông báo
    thongBao.hidden = false;

    // Hủy thời gian ẩn thông báo trước đó
    clearTimeout(henGioThongBao);

    // Tự động ẩn sau 2,5 giây
    henGioThongBao = setTimeout(function () {

        thongBao.hidden = true;

    }, 2500);
}


// 2. Cập nhật số lượng trên biểu tượng giỏ hàng
function capNhatSoGioHang(soLuong) {

    const soGioHang = document.getElementById(
        "so-luong-gio-hang"
    );

    if (soGioHang != null) {

        soGioHang.textContent = soLuong;

        // Giỏ hàng trống thì ẩn số
        if (soLuong == 0) {

            soGioHang.hidden = true;

        } else {

            soGioHang.hidden = false;

        }
    }
}


// 3. Cập nhật nội dung giỏ hàng
async function capNhatNoiDungGioHang() {

    const khungGioHang = document.getElementById(
        "noi-dung-gio-hang"
    );

    // Chỉ cập nhật khi đang ở trang giỏ hàng
    if (khungGioHang == null) {
        return;
    }

    // Lưu vị trí cuộn trang hiện tại
    const viTriCuon = window.scrollY;

    // Lưu vị trí cuộn ngang của bảng
    const bangCu = khungGioHang.querySelector(
        ".cart_table_wrapper"
    );

    let viTriCuonNgang = 0;

    if (bangCu != null) {
        viTriCuonNgang = bangCu.scrollLeft;
    }

    // Gửi yêu cầu lấy nội dung giỏ hàng mới
    const phanHoi = await fetch(
        khungGioHang.dataset.url,
        {
            cache: "no-store"
        }
    );

    // Chuyển đến trang đăng nhập nếu phiên hết hạn
    if (phanHoi.redirected) {

        window.location.href = phanHoi.url;

        return;
    }

    // Kiểm tra kết quả
    if (phanHoi.ok == false) {

        throw new Error(
            "Không thể tải nội dung giỏ hàng."
        );
    }

    // Lấy HTML của Partial View
    const noiDungMoi = await phanHoi.text();

    // Thay nội dung giỏ hàng
    khungGioHang.innerHTML = noiDungMoi;

    // Khôi phục vị trí cuộn ngang
    const bangMoi = khungGioHang.querySelector(
        ".cart_table_wrapper"
    );

    if (bangMoi != null) {
        bangMoi.scrollLeft = viTriCuonNgang;
    }

    // Khôi phục vị trí cuộn trang
    window.scrollTo(0, viTriCuon);
}


// 4. Xử lý các form giỏ hàng
document.addEventListener(
    "submit",
    async function (suKien) {

        const bieuMau = suKien.target;

        // Chỉ xử lý form được đánh dấu giỏ hàng
        if (!bieuMau.matches("form[data-gio-hang]")) {

            return;
        }

        // Lấy nút vừa được bấm
        const nutBam = suKien.submitter;

        // Nút Mua ngay vẫn chuyển trang bình thường
        if (nutBam != null) {

            if (nutBam.classList.contains("product_buy_now")) {

                if (dangXuLyGioHang == true) {
                    suKien.preventDefault();
                }

                return;
            }
        }

        // Dừng nếu khách hàng hủy xác nhận xóa
        if (suKien.defaultPrevented == true) {

            return;
        }

        // Ngăn trình duyệt tải lại trang
        suKien.preventDefault();

        // Không xử lý nhiều yêu cầu cùng lúc
        if (dangXuLyGioHang == true) {

            return;
        }

        dangXuLyGioHang = true;


        // 5. Lấy dữ liệu từ form
        const duLieu = new FormData(bieuMau);

        // Lấy giá trị của nút tăng hoặc giảm số lượng
        if (nutBam != null) {

            if (nutBam.name != "") {

                duLieu.set(
                    nutBam.name,
                    nutBam.value
                );
            }
        }


        // Lấy trạng thái checkbox
        const oChon = bieuMau.querySelector(
            'input[type="checkbox"][name="duocChon"]'
        );

        if (oChon != null) {

            if (oChon.checked == true) {

                duLieu.set("duocChon", "true");

            } else {

                duLieu.set("duocChon", "false");

            }
        }


        // 6. Tạm khóa các nút trong lúc xử lý
        const danhSachNut = document.querySelectorAll(
            "form[data-gio-hang] button:not(:disabled), " +
            "form[data-gio-hang] input[type=checkbox]:not(:disabled)"
        );

        foreachNutKhoa(danhSachNut, true);


        // 7. Gửi dữ liệu đến Controller
        try {

            const phanHoi = await fetch(
                bieuMau.action,
                {
                    method: "POST",

                    body: duLieu,

                    headers: {
                        "X-Requested-With": "XMLHttpRequest"
                    }
                }
            );


            // Chưa đăng nhập hoặc phiên đăng nhập hết hạn
            if (phanHoi.redirected == true) {

                window.location.href = phanHoi.url;

                return;
            }


            // Kiểm tra lỗi từ máy chủ
            if (phanHoi.ok == false) {

                throw new Error(
                    "Không thể cập nhật giỏ hàng."
                );
            }


            // Nhận dữ liệu JSON từ Controller
            const ketQua = await phanHoi.json();


            // Cập nhật số lượng trên biểu tượng giỏ hàng
            capNhatSoGioHang(
                ketQua.tongSoLuong
            );


            // Cập nhật bảng sản phẩm và tổng tiền
            await capNhatNoiDungGioHang();


            // Hiển thị thông báo
            if (ketQua.thanhCong == true) {

                hienThongBao(
                    ketQua.thongBao,
                    true
                );

            } else {

                hienThongBao(
                    ketQua.thongBao,
                    false
                );

            }

        } catch (loi) {

            // Khôi phục trạng thái checkbox nếu có lỗi
            if (oChon != null) {

                oChon.checked = !oChon.checked;

            }

            // Hiển thị thông báo lỗi
            hienThongBao(
                "Không thể đồng bộ giỏ hàng. Vui lòng tải lại trang để kiểm tra.",
                false
            );

        } finally {

            // Mở lại các nút sau khi xử lý
            foreachNutKhoa(danhSachNut, false);

            dangXuLyGioHang = false;

        }
    }
);


// 8. Khóa hoặc mở các nút giỏ hàng
function foreachNutKhoa(danhSachNut, khoa) {

    for (let i = 0; i < danhSachNut.length; i++) {

        danhSachNut[i].disabled = khoa;

    }
}

// ====================================