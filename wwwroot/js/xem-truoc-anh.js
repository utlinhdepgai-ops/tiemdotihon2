// Xem trước ảnh sản phẩm trên biểu mẫu thêm/sửa
(function () {
    const img = document.getElementById('xemTruocAnh');
    const file = document.getElementById('anhTaiLen');
    const path = document.getElementById('HinhAnh');
    if (!img) return;

    if (file) {
        file.addEventListener('change', function () {
            if (this.files && this.files[0]) img.src = URL.createObjectURL(this.files[0]);
        });
    }
    if (path) {
        path.addEventListener('input', function () {
            const v = this.value.trim();
            img.src = v ? v : '/images/no-image.svg';
        });
    }
})();
