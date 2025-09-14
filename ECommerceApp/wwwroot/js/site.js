// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Custom JavaScript for E-Commerce App

// Document ready function
$(document).ready(function () {
    // Initialize tooltips
    $('[data-toggle="tooltip"]').tooltip();

    // Initialize popovers
    $('[data-toggle="popover"]').popover();

    // Cart quantity update
    $('.cart-quantity').change(function () {
        var cartItemId = $(this).data('item-id');
        var quantity = $(this).val();

        $.post('/Cart/UpdateCartItem', {
            cartItemId: cartItemId,
            quantity: quantity
        }, function () {
            location.reload();
        });
    });

    // Product search
    $('#product-search').on('keyup', function () {
        var value = $(this).val().toLowerCase();
        $('.product-card').filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
        });
    });

    // Category filter
    $('.category-filter').click(function () {
        var categoryId = $(this).data('category-id');
        window.location.href = '/Products?categoryId=' + categoryId;
    });

    // OTP functionality (commented for future implementation)
    /*
    $('#send-otp').click(function() {
        var phoneNumber = $('#phone-number').val();
        
        if (!phoneNumber) {
            alert('Please enter your phone number.');
            return;
        }
        
        $.post('/Account/SendOTP', { phoneNumber: phoneNumber }, function(response) {
            if (response.success) {
                $('#otp-section').show();
                alert('OTP sent successfully!');
            } else {
                alert(response.message);
            }
        });
    });
    
    $('#verify-otp').click(function() {
        var phoneNumber = $('#phone-number').val();
        var code = $('#otp-code').val();
        
        if (!phoneNumber || !code) {
            alert('Please enter both phone number and OTP.');
            return;
        }
        
        $.post('/Account/VerifyOTP', { phoneNumber: phoneNumber, code: code }, function(response) {
            if (response.success) {
                window.location.href = response.redirectUrl;
            } else {
                alert(response.message);
            }
        });
    });
    */
});

// Image preview for product upload
function previewImage(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#image-preview').attr('src', e.target.result);
            $('#image-preview').show();
        }

        reader.readAsDataURL(input.files[0]);
    }
}

// Add to cart animation
function addToCartAnimation(productId) {
    var product = $('#product-' + productId);
    var productClone = product.clone().css({
        'position': 'absolute',
        'z-index': '1000',
        'width': product.width(),
        'height': product.height()
    }).appendTo('body');

    var cart = $('.cart-icon');
    var cartOffset = cart.offset();
    var productOffset = product.offset();

    productClone.animate({
        top: cartOffset.top,
        left: cartOffset.left,
        width: 20,
        height: 20,
        opacity: 0.5
    }, 1000, function () {
        productClone.remove();

        // Update cart count
        var currentCount = parseInt($('.cart-count').text()) || 0;
        $('.cart-count').text(currentCount + 1);
    });
}