// Hiển thị ảnh được chọn từ input file lên thẻ img
function previewImage(input) {
    if (!input.files || !input.files[0]) return;
    const previewId = input.dataset.imgPreview; 
    if (!previewId) return;
    const img = document.getElementById(previewId);
    if (!img) return;
    const reader = new FileReader();
    reader.onload = function (e) {
        img.src = e.target.result;
    };
    reader.readAsDataURL(input.files[0]);
}

// Tìm kiếm phân trang bằng AJAX
function paginationSearch(event, form, page) {
    if (event) event.preventDefault();
    if (!form) return;
    const url = form.action;
    const method = (form.method || "GET").toUpperCase();
    const targetId = form.dataset.target;
    const formData = new FormData(form);
    formData.append("page", page);
    let fetchUrl = url;
    if (method === "GET") {
        const params = new URLSearchParams(formData).toString();
        fetchUrl = url + "?" + params;
    }
    let targetEl = targetId ? document.getElementById(targetId) : null;
    if (targetEl) {
        targetEl.innerHTML = '<div class="text-center py-4"><span>Đang tải dữ liệu...</span></div>';
    }
    fetch(fetchUrl, {
        method: method,
        body: method === "GET" ? null : formData
    })
    .then(res => res.text())
    .then(html => {
        if (targetEl) {
            if (html.trim().toLowerCase().startsWith("<!doctype") || html.trim().toLowerCase().startsWith("<html")) {
                targetEl.innerHTML = '<div class="text-danger py-2">Dữ liệu hiện tại không khả dụng (Lỗi Server).</div>';
                return;
            }
            targetEl.innerHTML = html;
        }
    })
    .catch(() => {
        if (targetEl) targetEl.innerHTML = '<div class="text-danger">Không tải được dữ liệu</div>';
    });
}

// Mở modal và load nội dung từ link vào modal
(function () {
    const modalEl = document.getElementById("dialogModal");
    if (!modalEl) return;
    const modalContent = modalEl.querySelector(".modal-content");
    modalEl.addEventListener('hidden.bs.modal', function () {
        modalContent.innerHTML = '';
    });
    window.openModal = function (event, link) {
        if (!link) return;
        if (event) event.preventDefault();
        const url = (typeof link === 'string') ? link : link.getAttribute("href");
        modalContent.innerHTML = '<div class="modal-body text-center py-5"><span>Đang tải dữ liệu...</span></div>';
        let modal = bootstrap.Modal.getOrCreateInstance(modalEl, { backdrop: 'static', keyboard: false });
        modal.show();
        fetch(url)
            .then(res => res.text())
            .then(html => {
                if (html.trim().toLowerCase().startsWith("<!doctype") || html.trim().toLowerCase().startsWith("<html")) {
                    modalContent.innerHTML = '<div class="modal-body text-center py-5"><div class="text-danger">Lỗi hệ thống. Vui lòng thử lại.</div></div>';
                    return;
                }
                modalContent.innerHTML = html;
            })
            .catch(() => {
                modalContent.innerHTML = '<div class="modal-body text-center py-5">Không tải được dữ liệu.</div>';
            });
    };
})();

// Dọn dẹp backdrop
const clearModalBackdrops = () => {
    document.querySelectorAll('.modal-backdrop').forEach(el => el.remove());
    document.body.classList.remove('modal-open');
    document.body.style.overflow = '';
};
document.addEventListener("DOMContentLoaded", clearModalBackdrops);
window.addEventListener("popstate", clearModalBackdrops);

/**
 * Xử lý Xóa bằng AJAX sử dụng Ủy quyền sự kiện (Event Delegation)
 * Giúp tránh các vấn đề về layer click hoặc DOM mới nạp vào.
 */
$(document).ready(function() {
    // Ủy quyền sự kiện cho lớp .ajax-delete
    $(document).on('click', '.ajax-delete', function(e) {
        e.preventDefault();
        const $btn = $(this);
        const url = $btn.data('url') || $btn.attr('href');
        const confirmMsg = $btn.data('confirm') || 'Bạn có chắc chắn muốn xóa mục này không?';

        if (!url) return;
        if (!confirm(confirmMsg)) return;

        // Vô hiệu hóa nút để tránh kích đúp
        $btn.prop('disabled', true);

        fetch(url, {
            method: 'POST',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                if (typeof showToast === "function") {
                    showToast("Đã xóa thành công!", "success");
                }
                
                // Tìm dòng tr để xóa
                const $row = $btn.closest('tr');
                if ($row.length) {
                    $row.css({ 'transition': 'all 0.5s ease-out', 'opacity': '0', 'transform': 'translateX(30px)' });
                    setTimeout(() => $row.remove(), 500);
                }
            } else {
                alert(data.message || 'Không thể xóa mục này. Vui lòng thử lại.');
                $btn.prop('disabled', false);
            }
        })
        .catch(error => {
            console.error('Error during deletion:', error);
            alert('Đã xảy ra lỗi khi thực hiện thao tác xóa.');
            $btn.prop('disabled', false);
        });
    });
});

// Hàm hiển thị thông báo Toast (Bootstrap 5)
window.showToast = function (message, type = "success") {
    const toastId = 'toast-' + Date.now();
    const icon = type === "success" ? "check-circle" : "exclamation-triangle";
    const bgClass = type === 'danger' ? 'bg-danger' : (type === 'success' ? 'bg-success' : 'bg-info');
    
    const toastHtml = `
        <div id="${toastId}" class="position-fixed top-0 end-0 p-3" style="z-index: 9999; min-width: 250px;">
            <div class="toast align-items-center text-white ${bgClass} border-0 show shadow-lg" role="alert">
                <div class="d-flex">
                    <div class="toast-body d-flex align-items-center">
                        <i class="bi bi-${icon} fs-5 me-2"></i>
                        <span class="fw-medium">${message}</span>
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
                </div>
            </div>
        </div>`;

    const $toast = $(toastHtml).appendTo("body");
    setTimeout(function () {
        $toast.fadeOut(500, function () { $(this).remove(); });
    }, 4000);
};

console.log("LiteCommerce site.js loaded with Event Delegation.");
