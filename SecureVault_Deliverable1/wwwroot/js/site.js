$(document).ready(function () {

    // Reveal and Burn Snippet (for Public Burn-on-Read snippets)
    $(document).on("click", ".btn-burn-read", function () {
        var id = $(this).data("id");
        $.post("/Home/ReadAndBurnAjax", { id: id }, function (res) {
            if (res.success) {
                $("#burn-box-" + id).html(
                    '<div class="alert alert-danger py-1 mb-1">Burned! Refreshing this page will remove it permanently.</div>' +
                    '<pre class="bg-light p-2 border rounded"><code></code></pre>'
                );
                // Safe text insertion taake HTML/code tags break na hon
                $("#burn-box-" + id + " code").text(res.codeContent);
            } else {
                alert(res.message);
            }
        });
    });

});