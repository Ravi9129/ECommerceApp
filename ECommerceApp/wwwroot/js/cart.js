// Cart-specific JavaScript functionality

// Update cart item quantity
function updateCartItemQuantity(cartItemId, quantity) {
    if (quantity <= 0) {
        removeCartItem(cartItemId);
        return;
    }

    $.ajax({
        url: '/Cart/UpdateCartItem',
        type: 'POST',
        data: {
            cartItemId: cartItemId,
            quantity: quantity
        },
        success: function () {
            location.reload();
        },
        error: function () {
            alert('Error updating cart item. Please try again.');
        }
    });
}

// Remove cart item
function removeCartItem(cartItemId) {
    if (confirm('Are you sure you want to remove this item from your cart?')) {
        $.ajax({
            url: '/Cart/RemoveFromCart',
            type: 'POST',
            data: {
                cartItemId: cartItemId
            },
            success: function () {
                location.reload();
            },
            error: function () {
                alert('Error removing item from cart. Please try again.');
            }
        });
    }
}

// Clear entire cart
function clearCart() {
    if (confirm('Are you sure you want to clear your entire cart?')) {
        $.ajax({
            url: '/Cart/ClearCart',
            type: 'POST',
            success: function () {
                location.reload();
            },
            error: function () {
                alert('Error clearing cart. Please try again.');
            }
        });
    }
}

// Add to cart with animation
function addToCart(productId, productName) {
    $.ajax({
        url: '/Cart/AddToCart',
        type: 'POST',
        data: {
            productId: productId,
            quantity: 1
        },
        success: function () {
            // Show success message
            showToast('Success', `${productName} added to cart!`, 'success');

            // Update cart count
            updateCartCount();

            // Optional: Add animation effect
            animateAddToCart(productId);
        },
        error: function () {
            showToast('Error', 'Failed to add item to cart.', 'error');
        }
    });
}

// Update cart count badge
function updateCartCount() {
    $.ajax({
        url: '/Cart/GetCartItemCount',
        type: 'GET',
        success: function (count) {
            $('.cart-count').text(count);
        }
    });
}

// Show toast notification
function showToast(title, message, type) {
    // You can implement a toast notification system here
    // For simplicity, we'll use the browser's alert for now
    alert(`${title}: ${message}`);
}

// Animate add to cart effect
function animateAddToCart(productId) {
    const productElement = $(`#product-${productId}`);
    const cartIcon = $('.cart-icon');

    if (productElement.length && cartIcon.length) {
        const clone = productElement.clone().css({
            'position': 'absolute',
            'z-index': '1000',
            'width': productElement.width(),
            'height': productElement.height(),
            'opacity': '0.7'
        });

        $('body').append(clone);

        const productOffset = productElement.offset();
        const cartOffset = cartIcon.offset();

        clone.animate({
            top: cartOffset.top,
            left: cartOffset.left,
            width: 20,
            height: 20,
            opacity: 0
        }, 1000, function () {
            clone.remove();
        });
    }
}

// Initialize cart functionality
$(document).ready(function () {
    // Quantity input change handler
    $('.quantity-input').change(function () {
        const cartItemId = $(this).data('item-id');
        const quantity = $(this).val();
        updateCartItemQuantity(cartItemId, quantity);
    });

    // Remove item button handler
    $('.remove-item-btn').click(function () {
        const cartItemId = $(this).data('item-id');
        removeCartItem(cartItemId);
    });

    // Clear cart button handler
    $('.clear-cart-btn').click(function () {
        clearCart();
    });

    // Add to cart button handler
    $('.add-to-cart-btn').click(function () {
        const productId = $(this).data('product-id');
        const productName = $(this).data('product-name');
        addToCart(productId, productName);
    });
});