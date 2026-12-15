document.addEventListener("DOMContentLoaded", function () {

    // Lọc danh sách đơn hàng theo trạng thái
    const cacNutLoc = document.querySelectorAll(".nut-loc-don");
    const cacDonHang = document.querySelectorAll(".the-don-hang[data-trang-thai]");
    const donHangTrong = document.getElementById("don-hang-trong");

    cacNutLoc.forEach(function (nut) {

        nut.addEventListener("click", function () {

            const trangThai = nut.dataset.trangThai;

            cacNutLoc.forEach(function (nutKhac) {
                nutKhac.classList.remove("dang-chon");
            });

            nut.classList.add("dang-chon");

            let soLuong = 0;

            cacDonHang.forEach(function (donHang) {

                if (trangThai === "TatCa"
                    || donHang.dataset.trangThai === trangThai) {

                    donHang.hidden = false;
                    soLuong++;

                } else {

                    donHang.hidden = true;
                }
            });

            if (donHangTrong) {
                donHangTrong.hidden = soLuong > 0;
            }
        });
    });

    // Các thành phần của hộp thoại hủy đơn
    const hopThoai = document.getElementById("hop-thoai-huy-don");
    const form = document.getElementById("form-huy-don");

    if (!hopThoai || !form) {
        return;
    }

    const idDon = document.getElementById("id-don-can-huy");
    const maDon = document.getElementById("ma-don-can-huy");
    const lyDoKhac = document.getElementById("ly-do-huy-khac");
    const loiHuyDon = document.getElementById("loi-huy-don");
    const nutXacNhan = document.getElementById("xac-nhan-huy-don");

    // Mở hộp thoại hủy đơn
    document.querySelectorAll(".nut-huy-don[data-id]")
        .forEach(function (nut) {

            nut.addEventListener("click", function () {

                form.reset();

                idDon.value = nut.dataset.id;

                maDon.textContent =
                    "Mã đơn hàng: " + nut.dataset.maDon;

                lyDoKhac.hidden = true;
                loiHuyDon.textContent = "";

                hopThoai.hidden = false;
            });
        });

    // Đóng hộp thoại
    function dongHopThoai() {

        if (!nutXacNhan.disabled) {
            hopThoai.hidden = true;
        }
    }

    document.getElementById("dong-hop-thoai-huy")
        .addEventListener("click", dongHopThoai);

    document.getElementById("khong-huy-don")
        .addEventListener("click", dongHopThoai);

    // Hiển thị ô nhập lý do khác
    form.querySelectorAll('input[name="chonLyDo"]')
        .forEach(function (radio) {

            radio.addEventListener("change", function () {

                lyDoKhac.hidden = radio.value !== "Lý do khác";

                loiHuyDon.textContent = "";

                if (!lyDoKhac.hidden) {
                    lyDoKhac.focus();
                }
            });
        });

    // Gửi yêu cầu hủy đơn hàng bằng AJAX
    form.addEventListener("submit", async function (e) {

        e.preventDefault();

        if (nutXacNhan.disabled) {
            return;
        }

        const lyDoDaChon =
            form.querySelector('input[name="chonLyDo"]:checked');

        if (!lyDoDaChon) {

            loiHuyDon.textContent =
                "Vui lòng chọn lý do hủy đơn hàng.";

            return;
        }

        let lyDo = lyDoDaChon.value;

        if (lyDo === "Lý do khác") {

            lyDo = lyDoKhac.value.trim();

            if (lyDo === "") {

                loiHuyDon.textContent =
                    "Vui lòng nhập lý do hủy đơn hàng.";

                return;
            }
        }

        nutXacNhan.disabled = true;
        nutXacNhan.textContent = "Đang xử lý...";

        loiHuyDon.textContent = "";

        const duLieu = new FormData(form);

        duLieu.set("lyDo", lyDo);

        try {

            const phanHoi = await fetch(form.action, {

                method: "POST",
                body: duLieu,

                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            if (!phanHoi.ok) {
                throw new Error("Không thể hủy đơn hàng");
            }

            const ketQua = await phanHoi.json();

            if (ketQua.thanhCong) {

                alert(ketQua.thongBao);

                // Đợi 7 giây rồi mới tải lại trang
                setTimeout(function () {
                    window.location.reload();
                }, 7000);

            }
            else {

                loiHuyDon.textContent = ketQua.thongBao;
            }

        } catch (loi) {

            loiHuyDon.textContent =
                "Có lỗi xảy ra. Vui lòng thử lại.";

        } finally {

            nutXacNhan.disabled = false;
            nutXacNhan.textContent = "Xác nhận hủy";
        }
    });
});