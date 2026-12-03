// Chờ trang web tải xong HTML
document.addEventListener("DOMContentLoaded", function () {

    // Tìm khu vực chứa banner
    const khungBanner = document.querySelector(".home_banner_slider");

    // Kiểm tra banner tồn tại, thư viện đã tải
    // và banner chưa được khởi tạo
    if (khungBanner && typeof Swiper !== "undefined" && !khungBanner.swiper) {

        // Khởi tạo hiệu ứng chuyển banner
        new Swiper(khungBanner, {

            // Hiển thị 1 ảnh mỗi lần
            slidesPerView: 1,

            // Lặp lại từ đầu khi hết ảnh
            loop: true,

            // Tốc độ chuyển ảnh: 0,8 giây
            speed: 800,

            // Tự động chuyển ảnh
            autoplay: {

                // Sau 4 giây chuyển sang ảnh tiếp theo
                delay: 4000,

                // Tiếp tục tự chạy sau khi người dùng bấm nút
                disableOnInteraction: false,

                // Tạm dừng khi rê chuột vào banner
                pauseOnMouseEnter: true
            },

            // Các dấu chấm bên dưới banner
            pagination: {
                el: ".home_banner_slider .swiper-pagination",

                // Cho phép bấm vào dấu chấm
                clickable: true
            },

            // Nút chuyển ảnh trái và phải
            navigation: {

                // Nút chuyển ảnh tiếp theo
                nextEl: ".home_banner_slider .swiper-button-next",

                // Nút quay về ảnh trước
                prevEl: ".home_banner_slider .swiper-button-prev"
            }

        });

    }

});