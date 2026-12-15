document.addEventListener("DOMContentLoaded", function () {

    const khuVuc = document.getElementById("khu-vuc-thong-bao");

    if (!khuVuc) {
        return;
    }

    const nutChuong = document.getElementById("nut-chuong-thong-bao");
    const bangThongBao = document.getElementById("bang-thong-bao");
    const soThongBao = document.getElementById("so-thong-bao");

    const danhSachNgan =
        document.getElementById("danh-sach-thong-bao");

    const danhSachTatCa =
        document.getElementById("danh-sach-tat-ca-thong-bao");

    const maBaoMat = khuVuc.querySelector(
        'input[name="__RequestVerificationToken"]'
    ).value;

    let dangTai = false;

    // Định dạng tiền Việt Nam
    function dinhDangTien(soTien) {

        return Number(soTien).toLocaleString("vi-VN") + " đ";
    }

    // Định dạng thời gian
    function dinhDangNgay(ngay) {

        return new Date(ngay).toLocaleString("vi-VN");
    }

    // Tạo thành phần giao diện
    function taoPhanTu(the, lop, noiDung) {

        const phanTu = document.createElement(the);

        if (lop) {
            phanTu.className = lop;
        }

        if (noiDung !== undefined) {
            phanTu.textContent = noiDung;
        }

        return phanTu;
    }

    // Gửi yêu cầu POST có mã bảo mật
    async function guiYeuCau(duongDan, id) {

        const duLieu = new FormData();

        duLieu.append(
            "__RequestVerificationToken",
            maBaoMat
        );

        if (id !== undefined) {
            duLieu.append("id", id);
        }

        const phanHoi = await fetch(duongDan, {

            method: "POST",
            body: duLieu,

            headers: {
                "X-Requested-With": "XMLHttpRequest"
            }
        });

        if (!phanHoi.ok) {
            throw new Error("Không thể xử lý thông báo");
        }

        const ketQua = await phanHoi.json();

        if (!ketQua.thanhCong) {
            throw new Error("Xử lý thông báo thất bại");
        }

        return ketQua;
    }

    // Tạo giao diện một thông báo
    function taoThongBao(thongBao) {

        const muc = taoPhanTu(
            "button",
            "muc-thong-bao"
        );

        muc.type = "button";

        if (!thongBao.daDoc) {
            muc.classList.add("chua-doc");
        }

        const tieuDe = taoPhanTu(
            "div",
            "tieu-de-thong-bao"
        );

        tieuDe.appendChild(
            taoPhanTu("span", "", thongBao.tieuDe)
        );

        if (!thongBao.daDoc) {

            tieuDe.appendChild(
                taoPhanTu("span", "cham-chua-doc")
            );
        }

        muc.appendChild(tieuDe);

        muc.appendChild(
            taoPhanTu(
                "div",
                "noi-dung-thong-bao",
                thongBao.noiDung
            )
        );

        // Hiển thị sản phẩm trong đơn hàng
        if (thongBao.sanPham) {

            const sanPham = thongBao.sanPham;

            const khoiSanPham = taoPhanTu(
                "div",
                "san-pham-thong-bao"
            );

            if (sanPham.hinhAnh) {

                const anh = document.createElement("img");

                anh.src = sanPham.hinhAnh;
                anh.alt = sanPham.tenSanPham;
                anh.loading = "lazy";

                khoiSanPham.appendChild(anh);
            }

            const thongTin = taoPhanTu(
                "div",
                "thong-tin-san-pham-thong-bao"
            );

            thongTin.appendChild(
                taoPhanTu(
                    "div",
                    "ten-san-pham-thong-bao",
                    sanPham.tenSanPham
                )
            );

            thongTin.appendChild(
                taoPhanTu(
                    "div",
                    "so-luong-thong-bao",
                    "Số lượng: " + sanPham.soLuong
                )
            );

            if (thongBao.soSanPham > 1) {

                thongTin.appendChild(
                    taoPhanTu(
                        "div",
                        "so-luong-thong-bao",
                        "Và " + (thongBao.soSanPham - 1)
                        + " sản phẩm khác"
                    )
                );
            }

            thongTin.appendChild(
                taoPhanTu(
                    "div",
                    "tien-thong-bao",
                    "Tổng đơn: "
                    + dinhDangTien(thongBao.tongTien)
                )
            );

            khoiSanPham.appendChild(thongTin);
            muc.appendChild(khoiSanPham);
        }

        const phanCuoi = taoPhanTu(
            "div",
            "chan-muc-thong-bao"
        );

        phanCuoi.appendChild(
            taoPhanTu(
                "span",
                "",
                dinhDangNgay(thongBao.ngayTao)
            )
        );

        phanCuoi.appendChild(
            taoPhanTu(
                "span",
                "chi-tiet-thong-bao",
                "Xem chi tiết"
            )
        );

        muc.appendChild(phanCuoi);

        // Đọc thông báo và chuyển đến chi tiết đơn hàng
        muc.addEventListener("click", async function () {

            muc.disabled = true;

            try {

                if (!thongBao.daDoc) {

                    await guiYeuCau(
                        khuVuc.dataset.daDoc,
                        thongBao.id
                    );
                }

                const duongDan = new URL(
                    khuVuc.dataset.chiTiet,
                    window.location.origin
                );

                duongDan.searchParams.set(
                    "id",
                    thongBao.maDonHangId
                );

                window.location.href = duongDan.href;

            } catch (loi) {

                alert("Không thể mở thông báo. Vui lòng thử lại.");

                muc.disabled = false;
            }
        });

        return muc;
    }

    // Hiển thị danh sách thông báo
    function hienThiDanhSach(khung, danhSach) {

        if (!khung) {
            return;
        }

        khung.replaceChildren();

        if (danhSach.length === 0) {

            khung.appendChild(
                taoPhanTu(
                    "p",
                    "thong-bao-trong",
                    "Bạn chưa có thông báo nào."
                )
            );

            return;
        }

        danhSach.forEach(function (thongBao) {

            khung.appendChild(
                taoThongBao(thongBao)
            );
        });
    }

    // Lấy thông báo từ máy chủ
    async function taiThongBao() {

        if (dangTai) {
            return;
        }

        dangTai = true;

        try {

            const duongDan = new URL(
                khuVuc.dataset.danhSach,
                window.location.origin
            );

            if (danhSachTatCa) {

                duongDan.searchParams.set("tatCa", "true");
            }

            const phanHoi = await fetch(duongDan, {
                cache: "no-store"
            });

            if (!phanHoi.ok) {
                throw new Error("Không thể tải thông báo");
            }

            const duLieu = await phanHoi.json();

            soThongBao.hidden = duLieu.soChuaDoc === 0;

            if (duLieu.soChuaDoc > 99) {

                soThongBao.textContent = "99+";

            } else {

                soThongBao.textContent = duLieu.soChuaDoc;
            }

            hienThiDanhSach(
                danhSachNgan,
                duLieu.danhSach.slice(0, 5)
            );

            hienThiDanhSach(
                danhSachTatCa,
                duLieu.danhSach
            );

        } catch (loi) {

            console.error("Lỗi tải thông báo:", loi);

        } finally {

            dangTai = false;
        }
    }

    // Mở hoặc đóng chuông thông báo
    nutChuong.addEventListener("click", function () {

        bangThongBao.hidden = !bangThongBao.hidden;

        nutChuong.setAttribute(
            "aria-expanded",
            String(!bangThongBao.hidden)
        );

        if (!bangThongBao.hidden) {
            taiThongBao();
        }
    });

    // Đóng khi bấm ra ngoài
    document.addEventListener("click", function (e) {

        if (!khuVuc.contains(e.target)) {

            bangThongBao.hidden = true;

            nutChuong.setAttribute(
                "aria-expanded",
                "false"
            );
        }
    });

    // Đánh dấu tất cả thông báo đã đọc
    document.querySelectorAll(".nut-doc-tat-ca")
        .forEach(function (nut) {

            nut.addEventListener("click", async function () {

                nut.disabled = true;

                try {

                    await guiYeuCau(
                        khuVuc.dataset.docTatCa
                    );

                    await taiThongBao();

                } catch (loi) {

                    alert("Không thể cập nhật thông báo.");

                } finally {

                    nut.disabled = false;
                }
            });
        });

    // Tải thông báo khi mở trang
    taiThongBao();

    // Tự động cập nhật sau mỗi 15 giây
    setInterval(function () {

        if (!document.hidden) {
            taiThongBao();
        }

    }, 15000);
});