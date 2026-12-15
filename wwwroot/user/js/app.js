// Khởi tạo giao diện website
document.addEventListener("DOMContentLoaded", function () {

    // Khởi tạo thanh trượt sản phẩm
    if (typeof Swiper !== "undefined") {

        document.querySelectorAll(".mySwiper")
            .forEach(function (khungTruot) {

                if (!khungTruot.swiper) {

                    new Swiper(khungTruot, {

                        slidesPerView: 2,

                        spaceBetween: 10,

                        pagination: {
                            el: khungTruot.querySelector(
                                ".swiper-pagination"
                            ),
                            clickable: true
                        },

                        breakpoints: {

                            640: {
                                slidesPerView: 2,
                                spaceBetween: 10
                            },

                            768: {
                                slidesPerView: 3,
                                spaceBetween: 10
                            },

                            1024: {
                                slidesPerView: 4,
                                spaceBetween: 10
                            }
                        }
                    });
                }
            });
    }

    // Mở và đóng menu trên điện thoại
    const nutMenu = document.querySelector(".hamburger");

    const menuDienThoai =
        document.querySelector(".mobile_nav");

    if (nutMenu && menuDienThoai) {

        nutMenu.addEventListener("click", function () {

            menuDienThoai.classList.toggle(
                "mobile_nav_hide"
            );
        });
    }

});