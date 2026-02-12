// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

/**
 * Reusable confirmation dialog using SweetAlert2
 * @param {string} title - The title of the confirmation dialog
 * @param {string} text - The message text
 * @param {string} confirmButtonText - Text for the confirm button (default: "Yes, delete it!")
 * @param {string} icon - Icon type: 'warning', 'question', 'info', etc. (default: 'warning')
 * @returns {Promise<boolean>} - Returns true if confirmed, false if cancelled
 */
function confirmAction(title, text, confirmButtonText = "Yes, delete it!", icon = "warning") {
    return Swal.fire({
        title: title,
        text: text,
        icon: icon,
        showCancelButton: true,
        confirmButtonColor: '#d33',
        cancelButtonColor: '#6c757d',
        confirmButtonText: confirmButtonText,
        cancelButtonText: 'Cancel',
        reverseButtons: false,
        focusCancel: true
    }).then((result) => {
        return result.isConfirmed;
    });
}

/**
 * Submit a form after confirmation
 * @param {HTMLFormElement} form - The form element to submit
 * @param {string} title - Confirmation title
 * @param {string} text - Confirmation message
 */
async function confirmAndSubmit(form, title, text) {
    const confirmed = await confirmAction(title, text);
    if (confirmed) {
        form.submit();
    }
}
/**
 * Convert Marlas to a formatted Kanal and Marla string
 * @param {number} marlas - The area in Marlas
 * @returns {string} - Formatted string (e.g., "1 Kanal 2 Marlas")
 */
function convertMarlasToKanalString(marlas) {
    if (isNaN(marlas) || marlas <= 0) return "";

    const MARLAS_PER_KANAL = 20;
    const kanals = Math.floor(marlas / MARLAS_PER_KANAL);
    const remainingMarlas = marlas % MARLAS_PER_KANAL;

    let result = "";
    if (kanals > 0) {
        result += `${kanals} Kanal`;
    }

    if (remainingMarlas > 0) {
        if (result) result += " ";
        // Format to remove trailing zeros if any (e.g. 15.00 -> 15)
        const formattedMarlas = parseFloat(remainingMarlas.toFixed(2));
        result += `${formattedMarlas} Marla${formattedMarlas > 1 ? 's' : ''}`;
    }

    return result;
}
