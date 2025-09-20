$(document).ready(function () {
    // Initialize tooltips
    $('[data-bs-toggle="tooltip"]').tooltip();

    // Initialize popovers
    $('[data-bs-toggle="popover"]').popover();

    // Auto-hide alerts after 5 seconds
    setTimeout(function () {
        $('.alert').fadeOut('slow');
    }, 5000);

    // Confirm delete operations
    $('.delete-confirm').click(function (e) {
        if (!confirm('Are you sure you want to delete this item?')) {
            e.preventDefault();
        }
    });

    // Format currency inputs
    $('.currency-input').on('input', function () {
        let value = this.value.replace(/[^\d.]/g, '');
        if (value !== this.value) {
            this.value = value;
        }
    });

    // Validate forms before submission
    $('form').on('submit', function () {
        let isValid = true;

        // Check required fields
        $(this).find('[required]').each(function () {
            if (!this.value.trim()) {
                $(this).addClass('is-invalid');
                isValid = false;
            } else {
                $(this).removeClass('is-invalid');
            }
        });

        return isValid;
    });

    // Real-time search for tables
    $('.search-input').on('keyup', function () {
        let value = $(this).val().toLowerCase();
        $('.searchable-table tbody tr').filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
        });
    });
});


// Utility functions
function formatCurrency(amount) {
    return new Intl.NumberFormat('en-IN', {
        style: 'currency',
        currency: 'INR',
        minimumFractionDigits: 2
    }).format(amount);
}

function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-IN');
}

function showAlert(message, type = 'info') {
    const alertHtml = `
        <div class="alert alert-${type} alert-dismissible fade show" role="alert">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;

    $('.container').prepend(alertHtml);

    // Auto-hide after 5 seconds
    setTimeout(() => {
        $('.alert').fadeOut('slow');
    }, 5000);
}

function updateOrderTotal() {
    let total = 0;
    $('.order-item').each(function () {
        const quantity = parseFloat($(this).find('.quantity-input').val()) || 0;
        const unitPrice = parseFloat($(this).find('.unit-price').val()) || 0;
        const itemTotal = quantity * unitPrice;
        $(this).find('.item-total').val(itemTotal.toFixed(2));
        total += itemTotal;
    });
    $('#totalAmount').text(total.toFixed(2));
}

// Global AJAX error handler
$(document).ajaxError(function (event, xhr, settings) {
    if (xhr.status === 401) {
        window.location.href = '/Account/Login';
    } else {
        showAlert('An error occurred. Please try again.', 'danger');
    }
});

// Print functionality
function printReport() {
    window.print();
}

// Export to Excel (basic implementation)
function exportToExcel(tableId, filename) {
    const table = document.getElementById(tableId);
    const wb = XLSX.utils.table_to_book(table, { sheet: "Sheet1" });
    XLSX.writeFile(wb, filename + '.xlsx');
}

// Global error handler for fetch requests
function handleFetchError(response) {
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    return response;
}

// Loading spinner utility
function showLoading() {
    $('body').append(`
        <div class="loading-overlay">
            <div class="spinner-border text-primary" role="status">
                <span class="visually-hidden">Loading...</span>
            </div>
        </div>
    `);
}

function hideLoading() {
    $('.loading-overlay').remove();
}

// Additional CSS for loading spinner
const additionalCSS = `
<style>
.loading-overlay {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(0,0,0,0.5);
    display: flex;
    justify-content: center;
    align-items: center;
    z-index: 9999;
}
</style>
`;
$('head').append(additionalCSS);
