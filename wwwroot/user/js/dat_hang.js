document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("form-dat-hang");

    if (!form) {
        return;
    }

    const hoTen = document.getElementById("TenNguoiNhan");
    const soDienThoai = document.getElementById("SoDienThoai");
    const chonTinh = document.getElementById("ma-tinh");
    const chonXa = document.getElementById("ma-xa");
    const diaChiCuThe = document.getElementById("DiaChiCuThe");
    const ghiChu = document.getElementById("GhiChu");

    const khungDiaChi = document.getElementById("khung-dia-chi");
    const nutDatHang = document.getElementById("nut-dat-hang");
    const hopThoai = document.getElementById("hop-thoai-xac-nhan");

    const nutXacNhan = document.getElementById("nut-xac-nhan");
    const nutChinhSua = document.getElementById("nut-chinh-sua");
    const nutDong = document.getElementById("dong-hop-thoai");

    const tienSauGiam = Number(form.dataset.tienSauGiam);

    let danhSachTinh = [];
    let daTaiDiaChi = false;
    let dangXuLy = false;
    let daBamDatHang = false;

    // Thông tin xác nhận đơn hàng
    let maYeuCau = "";
    let dangXacNhan = false;
    let phuongThucDaChon = "COD";
    let ketQuaChuaRo = false;

    const cacTruong = {
        TenNguoiNhan: hoTen,
        SoDienThoai: soDienThoai,
        MaTinh: chonTinh,
        MaXa: chonXa,
        DiaChiCuThe: diaChiCuThe,
        GhiChu: ghiChu
    };

    // Định dạng tiền
    function dinhDangTien(soTien) {

        return Number(soTien)
            .toLocaleString("vi-VN") + " đ";
    }

    // Gán nội dung
    function ganNoiDung(id, noiDung) {

        document.getElementById(id)
            .textContent = noiDung;
    }

    // Hiển thị lỗi chung
    function hienThiLoi(thongBao) {

        const loi = document.getElementById("loi-dat-hang");

        loi.textContent = thongBao;
        loi.hidden = !thongBao;
    }

    // Hiển thị lỗi dưới từng ô nhập
    function hienThiLoiNhap(tenTruong, thongBao) {

        const oNhap = cacTruong[tenTruong];

        const loi = document.getElementById(
            "loi-" + tenTruong
        );

        if (loi) {
            loi.textContent = thongBao;
        }

        if (oNhap) {

            if (thongBao) {

                oNhap.classList.add("dat_hang_nhap_sai");

                oNhap.setAttribute("aria-invalid", "true");

            } else {

                oNhap.classList.remove("dat_hang_nhap_sai");

                oNhap.removeAttribute("aria-invalid");
            }
        }
    }

    // Xóa tất cả lỗi
    function xoaTatCaLoi() {

        for (const tenTruong in cacTruong) {

            hienThiLoiNhap(tenTruong, "");
        }

        hienThiLoiNhap("PhuongThucThanhToan", "");

        hienThiLoi("");
    }

    // Tìm tỉnh đang chọn
    function layTinhDaChon() {

        return danhSachTinh.find(function (tinh) {

            return tinh.code == chonTinh.value;
        });
    }

    // Tìm phường xã đang chọn
    function layXaDaChon() {

        const tinh = layTinhDaChon();

        if (!tinh) {
            return null;
        }

        return tinh.wards.find(function (xa) {

            return xa.code == chonXa.value;
        });
    }

    // Kiểm tra từng trường
    function kiemTraTruong(tenTruong) {

        let thongBao = "";

        if (tenTruong == "TenNguoiNhan") {

            if (!hoTen.value.trim()) {

                thongBao =
                    "Vui lòng nhập họ tên người nhận.";

            } else if (hoTen.value.trim().length > 100) {

                thongBao =
                    "Họ tên không được quá 100 ký tự.";
            }

        } else if (tenTruong == "SoDienThoai") {

            if (!soDienThoai.value.trim()) {

                thongBao =
                    "Vui lòng nhập số điện thoại.";

            } else if (!/^0[0-9]{9}$/.test(
                soDienThoai.value)) {

                thongBao =
                    "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
            }

        } else if (tenTruong == "MaTinh") {

            if (!layTinhDaChon()) {

                thongBao =
                    "Vui lòng chọn tỉnh/thành phố.";
            }

        } else if (tenTruong == "MaXa") {

            if (!layXaDaChon()) {

                thongBao =
                    "Vui lòng chọn phường/xã.";
            }

        } else if (tenTruong == "DiaChiCuThe") {

            if (!diaChiCuThe.value.trim()) {

                thongBao =
                    "Vui lòng nhập địa chỉ cụ thể.";

            } else if (diaChiCuThe.value.trim().length > 150) {

                thongBao =
                    "Địa chỉ không được quá 150 ký tự.";
            }

        } else if (tenTruong == "GhiChu") {

            if (ghiChu.value.length > 200) {

                thongBao =
                    "Ghi chú không được quá 200 ký tự.";
            }
        }

        hienThiLoiNhap(tenTruong, thongBao);

        return thongBao == "";
    }

    // Di chuyển đến ô nhập sai
    function denONhapSai(oNhap) {

        if (oNhap) {

            oNhap.focus({ preventScroll: true });

            oNhap.scrollIntoView({
                behavior: "smooth",
                block: "center"
            });
        }
    }

    // Kiểm tra toàn bộ thông tin
    function kiemTraThongTin() {

        let hopLe = true;
        let oNhapSai = null;

        for (const tenTruong in cacTruong) {

            if (!kiemTraTruong(tenTruong)) {

                hopLe = false;

                if (!oNhapSai &&
                    !cacTruong[tenTruong].disabled) {

                    oNhapSai = cacTruong[tenTruong];
                }
            }
        }

        const phuongThuc = document.querySelector(
            'input[name="PhuongThucThanhToan"]:checked'
        );

        if (!phuongThuc || (phuongThuc.value != "COD" && phuongThuc.value != "QR")) {
            hienThiLoiNhap(
                "PhuongThucThanhToan",
                "Vui lòng chọn phương thức thanh toán."
            );

            hopLe = false;
        }

        denONhapSai(oNhapSai);

        return hopLe;
    }

    // Tải danh sách tỉnh thành
    async function taiDanhSachTinhThanh() {

        chonTinh.disabled = true;

        try {

            const phanHoi = await fetch(
                form.dataset.diaChi
            );

            if (!phanHoi.ok) {

                throw new Error("Không tải được địa chỉ");
            }

            danhSachTinh = await phanHoi.json();

            if (!Array.isArray(danhSachTinh) ||
                danhSachTinh.length == 0) {

                throw new Error("Dữ liệu địa chỉ không hợp lệ");
            }

            const danhSachLuaChon =
                document.createDocumentFragment();

            const macDinh =
                document.createElement("option");

            macDinh.value = "";
            macDinh.textContent = "Chọn tỉnh/thành phố";

            danhSachLuaChon.appendChild(macDinh);

            for (const tinh of danhSachTinh) {

                const luaChon =
                    document.createElement("option");

                luaChon.value = tinh.code;
                luaChon.textContent = tinh.name;

                danhSachLuaChon.appendChild(luaChon);
            }

            chonTinh.replaceChildren(danhSachLuaChon);

            chonTinh.disabled = false;
            daTaiDiaChi = true;
            nutDatHang.disabled = false;

        } catch (loi) {

            hienThiLoi(
                "Không thể tải danh sách địa chỉ. Vui lòng tải lại trang."
            );

            nutDatHang.disabled = true;
        }
    }

    // Hiển thị phường xã thuộc tỉnh
    function hienThiPhuongXa() {

        const tinh = layTinhDaChon();

        const danhSachLuaChon =
            document.createDocumentFragment();

        const macDinh =
            document.createElement("option");

        macDinh.value = "";
        macDinh.textContent = "Chọn phường/xã";

        danhSachLuaChon.appendChild(macDinh);

        if (tinh) {

            for (const xa of tinh.wards) {

                const luaChon =
                    document.createElement("option");

                luaChon.value = xa.code;
                luaChon.textContent = xa.name;

                danhSachLuaChon.appendChild(luaChon);
            }

            chonXa.disabled = false;

        } else {

            chonXa.disabled = true;
        }

        chonXa.replaceChildren(danhSachLuaChon);

        capNhatDiaChi();
        capNhatPhiVanChuyen();
    }

    // Ghép địa chỉ đầy đủ
    function capNhatDiaChi() {

        const tinh = layTinhDaChon();
        const xa = layXaDaChon();

        if (!tinh || !xa ||
            !diaChiCuThe.value.trim()) {

            khungDiaChi.hidden = true;

            return;
        }

        const diaChi = diaChiCuThe.value.trim()
            + ", " + xa.name
            + ", " + tinh.name;

        ganNoiDung("dia-chi-day-du", diaChi);

        khungDiaChi.hidden = false;
    }

    // Tính phí vận chuyển dự kiến
    function tinhPhiVanChuyen(maTinh) {

        if (tienSauGiam >= 1000000) {
            return 0;
        }

        if (maTinh == 79) {
            return 15000;
        }

        if (maTinh == 75 ||
            maTinh == 80 ||
            maTinh == 82 ||
            maTinh == 86 ||
            maTinh == 91 ||
            maTinh == 92 ||
            maTinh == 96) {

            return 25000;
        }

        return 35000;
    }

    // Cập nhật phí vận chuyển
    function capNhatPhiVanChuyen() {

        const tinh = layTinhDaChon();

        if (!tinh) {

            ganNoiDung(
                "phi-van-chuyen",
                "Chưa xác định"
            );

            ganNoiDung(
                "tong-thanh-toan",
                "Chưa xác định"
            );

            ganNoiDung(
                "thong-bao-van-chuyen", ""
            );

            return;
        }

        const phi = tinhPhiVanChuyen(tinh.code);

        ganNoiDung(
            "phi-van-chuyen",
            dinhDangTien(phi)
        );

        ganNoiDung(
            "tong-thanh-toan",
            dinhDangTien(tienSauGiam + phi)
        );

        if (phi == 0) {

            ganNoiDung(
                "thong-bao-van-chuyen",
                "Đơn hàng được miễn phí vận chuyển."
            );

        } else {

            ganNoiDung(
                "thong-bao-van-chuyen", ""
            );
        }
    }

    // Cập nhật tên nút đặt hàng
    function capNhatPhuongThuc() {

        if (dangXuLy) {
            return;
        }

        nutDatHang.textContent = "ĐẶT HÀNG";
    }

    // Trạng thái kiểm tra thông tin
    function capNhatTrangThaiXuLy(trangThai) {

        dangXuLy = trangThai;

        nutDatHang.disabled =
            trangThai || !daTaiDiaChi;

        nutDatHang.setAttribute(
            "aria-busy",
            trangThai ? "true" : "false"
        );

        if (trangThai) {

            nutDatHang.classList.add(
                "dat_hang_dang_xu_ly"
            );

            nutDatHang.textContent =
                "Đang kiểm tra thông tin...";

        } else {

            nutDatHang.classList.remove(
                "dat_hang_dang_xu_ly"
            );

            capNhatPhuongThuc();
        }
    }

    // Hiển thị lỗi do C# trả về
    function hienThiLoiMayChu(danhSachLoi) {

        let oNhapSai = null;

        for (const tenTruong in danhSachLoi) {

            hienThiLoiNhap(
                tenTruong,
                danhSachLoi[tenTruong]
            );

            if (!oNhapSai &&
                cacTruong[tenTruong] &&
                !cacTruong[tenTruong].disabled) {

                oNhapSai = cacTruong[tenTruong];
            }
        }

        denONhapSai(oNhapSai);
    }

    // Hiển thị thông báo trong hộp thoại
    function hienThiLoiXacNhan(thongBao) {

        const loi = document.getElementById(
            "thong-bao-xac-nhan"
        );

        loi.textContent = thongBao;

        loi.classList.toggle(
            "dat_hang_loi_xac_nhan",
            !!thongBao
        );
    }

    // Hiển thị hộp thoại xác nhận
    function hienThiXacNhan(duLieu) {

        // Lưu mã yêu cầu do C# tạo
        maYeuCau = duLieu.maYeuCau;

        phuongThucDaChon =
            duLieu.phuongThucThanhToan;

        ketQuaChuaRo = false;

        nutChinhSua.disabled = false;
        nutDong.disabled = false;

        ganNoiDung(
            "xac-nhan-ten",
            duLieu.tenNguoiNhan
        );

        ganNoiDung(
            "xac-nhan-sdt",
            duLieu.soDienThoai
        );

        ganNoiDung(
            "xac-nhan-dia-chi",
            duLieu.diaChiGiao
        );

        ganNoiDung(
            "xac-nhan-ghi-chu",
            duLieu.ghiChu || "Không có"
        );

        ganNoiDung(
            "xac-nhan-phuong-thuc",
            duLieu.phuongThucThanhToan === "QR"
                ? "Thanh toán chuyển khoản qua mã QR"
                : "Thanh toán khi nhận hàng (COD)"
        );

        nutXacNhan.textContent =
            "Xác nhận đặt hàng";

        ganNoiDung(
            "xac-nhan-tam-tinh",
            dinhDangTien(duLieu.tamTinh)
        );

        ganNoiDung(
            "xac-nhan-voucher",
            duLieu.maVoucher || "Không áp dụng"
        );

        ganNoiDung(
            "xac-nhan-giam-gia",
            "-" + dinhDangTien(duLieu.tienGiamVoucher)
        );

        ganNoiDung(
            "xac-nhan-phi-ship",
            dinhDangTien(duLieu.phiVanChuyen)
        );

        ganNoiDung(
            "xac-nhan-tong-tien",
            dinhDangTien(duLieu.tongThanhToan)
        );

        const danhSach = document.getElementById(
            "xac-nhan-san-pham"
        );

        const noiDung =
            document.createDocumentFragment();

        for (const sanPham of duLieu.sanPhams) {

            const dong = document.createElement("div");

            dong.className = "dat_hang_dong";

            const ten = document.createElement("span");

            ten.textContent =
                sanPham.tenSanPham
                + " × " + sanPham.soLuong;

            const thanhTien =
                document.createElement("strong");

            thanhTien.textContent =
                dinhDangTien(sanPham.thanhTien);

            dong.appendChild(ten);
            dong.appendChild(thanhTien);

            noiDung.appendChild(dong);
        }

        danhSach.replaceChildren(noiDung);

        hienThiLoiXacNhan("");

        hopThoai.showModal();

        hopThoai.scrollTop = 0;
    }

    // Gửi thông tin để kiểm tra
    form.addEventListener("submit", async function (suKien) {

        suKien.preventDefault();

        if (dangXuLy || !daTaiDiaChi ||
            dangXacNhan || ketQuaChuaRo) {

            return;
        }

        daBamDatHang = true;

        xoaTatCaLoi();

        if (!kiemTraThongTin()) {
            return;
        }

        const duLieuGui = new FormData(form);

        capNhatTrangThaiXuLy(true);

        const cacONhap = Array.from(
            form.querySelectorAll(
                "input, select, textarea"
            )
        ).filter(oNhap => !oNhap.disabled);

        for (const oNhap of cacONhap) {

            oNhap.disabled = true;
        }

        try {

            const phanHoi = await fetch(form.action, {

                method: "POST",

                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                },

                body: duLieuGui
            });

            if (!phanHoi.ok) {

                throw new Error("Không kiểm tra được thông tin");
            }

            const duLieu = await phanHoi.json();

            for (const oNhap of cacONhap) {

                oNhap.disabled = false;
            }

            if (!duLieu.thanhCong) {

                if (duLieu.danhSachLoi) {

                    hienThiLoiMayChu(
                        duLieu.danhSachLoi
                    );
                }

                if (duLieu.thongBao) {

                    hienThiLoi(duLieu.thongBao);
                }

                return;
            }

            hienThiXacNhan(duLieu);

        } catch (loi) {

            hienThiLoi(
                "Không thể kiểm tra đơn hàng. Vui lòng thử lại."
            );

        } finally {

            for (const oNhap of cacONhap) {

                oNhap.disabled = false;
            }

            capNhatTrangThaiXuLy(false);
        }
    });

    // Khóa nút trong lúc lưu đơn hàng
    function capNhatTrangThaiXacNhan(trangThai) {

        dangXacNhan = trangThai;

        nutXacNhan.disabled = trangThai;

        nutChinhSua.disabled =
            trangThai || ketQuaChuaRo;

        nutDong.disabled =
            trangThai || ketQuaChuaRo;

        if (trangThai) {

            nutXacNhan.classList.add(
                "dat_hang_dang_xu_ly"
            );

            nutXacNhan.textContent =
                "Đang xử lý đơn hàng...";

        } else {

            nutXacNhan.classList.remove(
                "dat_hang_dang_xu_ly"
            );

            if (ketQuaChuaRo) {

                nutXacNhan.textContent =
                    "Kiểm tra lại kết quả";

            } else {

                nutXacNhan.textContent =
                    "Xác nhận đặt hàng";
            }
        }
    }

    // Xác nhận và lưu đơn hàng
    nutXacNhan.addEventListener("click", async function () {

        if (dangXacNhan) {
            return;
        }

        if (!maYeuCau) {

            hienThiLoiXacNhan(
                "Không tìm thấy yêu cầu đặt hàng."
            );

            return;
        }

        // Lấy mã chống giả mạo yêu cầu
        const maBaoMat = form.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        if (!maBaoMat) {

            hienThiLoiXacNhan(
                "Phiên làm việc không hợp lệ."
            );

            return;
        }

        const duLieuGui = new FormData();

        duLieuGui.append(
            "maYeuCau",
            maYeuCau
        );

        duLieuGui.append(
            "__RequestVerificationToken",
            maBaoMat.value
        );

        // Tạo đường dẫn đến action XacNhanDatHang
        const duongDan = new URL(form.action);

        duongDan.pathname =
            duongDan.pathname.replace(
                /KiemTraThongTin\/?$/i,
                "XacNhanDatHang"
            );

        hienThiLoiXacNhan("");

        capNhatTrangThaiXacNhan(true);

        let dangChuyenTrang = false;

        try {

            const phanHoi = await fetch(duongDan, {

                method: "POST",

                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                },

                body: duLieuGui
            });

            if (!phanHoi.ok) {

                throw new Error(
                    "Không nhận được kết quả đặt hàng"
                );
            }

            const duLieu = await phanHoi.json();

            if (!duLieu.thanhCong) {

                if (duLieu.thongBao &&
                    duLieu.thongBao.includes(
                        "Chưa thể xác nhận kết quả"
                    )) {

                    ketQuaChuaRo = true;
                }

                hienThiLoiXacNhan(
                    duLieu.thongBao ||
                    "Không thể đặt hàng."
                );

                return;
            }

            if (!duLieu.duongDan) {

                throw new Error(
                    "Không tìm thấy trang kết quả"
                );
            }

            // Chuyển sang trang kết quả
            dangChuyenTrang = true;

            window.location.assign(
                duLieu.duongDan
            );

        } catch (loi) {

            // Không tạo mã yêu cầu mới khi mất phản hồi
            ketQuaChuaRo = true;

            hienThiLoiXacNhan(
                "Chưa nhận được kết quả đặt hàng. Vui lòng bấm Kiểm tra lại kết quả, không tạo đơn hàng mới."
            );

        } finally {

            if (!dangChuyenTrang) {

                capNhatTrangThaiXacNhan(false);
            }
        }
    });

    // Kiểm tra dữ liệu khi nhập
    for (const tenTruong in cacTruong) {

        const oNhap = cacTruong[tenTruong];

        if (tenTruong == "MaTinh" ||
            tenTruong == "MaXa") {

            continue;
        }

        oNhap.addEventListener("blur", function () {

            kiemTraTruong(tenTruong);
        });

        oNhap.addEventListener("input", function () {

            if (daBamDatHang ||
                oNhap.classList.contains(
                    "dat_hang_nhap_sai")) {

                kiemTraTruong(tenTruong);
            }
        });
    }

    // Thay đổi tỉnh thành
    chonTinh.addEventListener("change", function () {

        hienThiPhuongXa();

        kiemTraTruong("MaTinh");

        if (daBamDatHang) {

            kiemTraTruong("MaXa");

        } else {

            hienThiLoiNhap("MaXa", "");
        }
    });

    // Thay đổi phường xã
    chonXa.addEventListener("change", function () {

        kiemTraTruong("MaXa");

        capNhatDiaChi();
    });

    // Thay đổi địa chỉ
    diaChiCuThe.addEventListener(
        "input", capNhatDiaChi
    );

    // Thay đổi phương thức thanh toán
    const cacPhuongThuc = document.querySelectorAll(
        'input[name="PhuongThucThanhToan"]'
    );

    for (const phuongThuc of cacPhuongThuc) {

        phuongThuc.addEventListener(
            "change", function () {

                hienThiLoiNhap(
                    "PhuongThucThanhToan", ""
                );

                capNhatPhuongThuc();
            }
        );
    }

    // Đóng hộp thoại xác nhận
    function dongHopThoai() {

        if (!dangXacNhan && !ketQuaChuaRo) {

            maYeuCau = "";

            hopThoai.close();
        }
    }

    nutChinhSua.addEventListener(
        "click", dongHopThoai
    );

    nutDong.addEventListener(
        "click", dongHopThoai
    );

    // Không cho đóng bằng ESC khi đang lưu đơn
    hopThoai.addEventListener("cancel", function (suKien) {

        if (dangXacNhan || ketQuaChuaRo) {

            suKien.preventDefault();

        } else {

            maYeuCau = "";
        }
    });

    // Khởi tạo trang
    taiDanhSachTinhThanh();

    capNhatPhuongThuc();
});