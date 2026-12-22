$(document).ready(function () {

    // 1. $.post -> Save Snippet via AJAX
    $("#btnSaveSnippet").click(function () {
        var dataObj = {
            title: $("#txtTitle").val(),
            codeContent: $("#txtCode").val(),
            expiryOption: $("#ddlExpiry").val(),
            categoryId: $("#ddlCategory").val()
        };

        $.post("/Home/CreateSnippetAjax", dataObj, function (response) {
            if (response.success) {
                $("#ajaxAlert").removeClass("d-none alert-danger").addClass("alert-success").text(response.message);
                setTimeout(function () { location.reload(); }, 800);
            } else {
                $("#ajaxAlert").removeClass("d-none alert-success").addClass("alert-danger").text(response.message);
            }
        });
    });

    // 2. $.ajax -> Delete Snippet via AJAX
    $(document).on("click", ".btn-delete-ajax", function () {
        if (!confirm("Delete this snippet?")) return;
        var btn = $(this);
        var snippetId = btn.data("id");

        $.ajax({
            url: "/Home/DeleteSnippetAjax",
            type: "POST",
            data: { id: snippetId },
            success: function (res) {
                if (res.success) {
                    btn.closest("tr").fadeOut(400, function () { $(this).remove(); });
                }
            }
        });
    });

    // 3. $.get -> Search Snippets in Viewer Portal
    $("#txtSearchSnippet").keyup(function () {
        var searchVal = $(this).val();
        $.get("/Home/SearchSnippetsAjax", { keyword: searchVal }, function (partialHtml) {
            $("#snippetContainer").html(partialHtml);
        });
    });

    // 4. $.post -> Reveal and Burn Snippet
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