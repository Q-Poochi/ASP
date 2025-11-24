// Cập nhật số lượng
document.querySelectorAll('.qty-btn').forEach(btn => {
    btn.addEventListener('click', function () {
        const cartItem = this.closest('.cart-item');
        const cartDetailId = cartItem.dataset.id;
        const input = cartItem.querySelector('.qty-input');
        let quantity = parseInt(input.value);

        if (this.dataset.action === 'increase') {
            quantity++;
        } else if (this.dataset.action === 'decrease' && quantity > 1) {
            quantity--;
        }

        updateQuantity(cartDetailId, quantity);
    });
});

// Xóa sản phẩm
document.querySelectorAll('.btn-remove').forEach(btn => {
    btn.addEventListener('click', function () {
        const cartDetailId = this.dataset.id;
        if (confirm('Bạn có chắc muốn xóa sản phẩm này?')) {
            removeItem(cartDetailId);
        }
    });
});

function updateQuantity(cartDetailId, quantity) {
    fetch('/Cart/UpdateQuantity', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ cartDetailId, quantity })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                location.reload();
            } else {
                alert(data.message);
            }
        });
}

function removeItem(cartDetailId) {
    fetch('/Cart/Remove', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ cartDetailId })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                location.reload();
            } else {
                alert(data.message);
            }
        });
}

function clearCart() {
    if (confirm('Bạn có chắc muốn xóa tất cả sản phẩm?')) {
        fetch('/Cart/Clear', {
            method: 'POST'
        })
            .then(() => location.reload());
    }
}