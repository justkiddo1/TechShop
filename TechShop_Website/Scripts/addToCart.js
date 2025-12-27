$(document).ready(function () {
    // Lắng nghe sự kiện submit của tất cả các form có class 'add-to-cart-form'
    $(document).on('submit', '.add-to-cart-form', function (e) {
        e.preventDefault(); // Ngăn chặn form submit thông thường

        var form = $(this);
        var productId = form.find('input[name="productId"]').val();
        var quantity = form.find('input[name="quantity"]').val();

        if (quantity < 1 || quantity > 99) {
            alert("Số lượng phải nằm trong khoảng 1-99.");
            return;
        }

        $.ajax({
            type: "POST",
            url: "/Cart/AddToCart", 
            data: { productId: productId, quantity: quantity },
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                } else {
                    alert(response.message);
                }
            },
            error: function () {
                alert("Đã xảy ra lỗi khi thêm sản phẩm vào giỏ hàng.");
            }
        });
    });
});