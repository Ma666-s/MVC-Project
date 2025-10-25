// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", () => {
    const forms = document.querySelectorAll("form");

    forms.forEach(form => {
        form.addEventListener("submit", function (e) {
            if (!$(this).valid()) {
                e.preventDefault(); // منع الإرسال
                const firstError = $(this).find(".input-validation-error:first");
                if (firstError.length) {
                    firstError.focus();
                }
            }
        });
    });
});
