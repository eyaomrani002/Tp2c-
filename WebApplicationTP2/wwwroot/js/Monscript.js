$(document).ready(function () {
    // Gestion du bouton Plus
    $(document).on("click", ".PlusProducts", function (event) {
        event.preventDefault();
        var recordToUpdate = $(this).attr("data-id");

        if (recordToUpdate !== '') {
            $.post("/Panier/PlusProduct", { "id": recordToUpdate }, function (data) {
                if (data.ct == 1) {
                    $('#totalapayer').text(data.Total);
                    $("#quantite_" + recordToUpdate).text(data.Quantite);
                    $("#rquantite_" + recordToUpdate).text(data.Quantite);
                    $("#total_" + recordToUpdate).text(data.TotalRow);
                }
            });
        }
    });

    // Gestion du bouton Moins
    $(document).on("click", ".MinProducts", function (event) {
        event.preventDefault();
        var recordToUpdate = $(this).attr("data-id");

        if (recordToUpdate !== '') {
            $.post("/Panier/MinusProduct", { "id": recordToUpdate }, function (data) {
                if (data.ct == 1) {
                    $('#totalapayer').text(data.Total);
                    $("#quantite_" + recordToUpdate).text(data.Quantite);
                    $("#rquantite_" + recordToUpdate).text(data.Quantite);
                    $("#total_" + recordToUpdate).text(data.TotalRow);
                } else {
                    $("#row-" + recordToUpdate).fadeOut('slow');
                    $("#totalapayer").text(data.Total);
                }
            });
        }
    });

    // Gestion du bouton Supprimer
    $(document).on("click", ".RemoveLink", function (event) {
        event.preventDefault();
        var recordToUpdate = $(this).attr("data-id");

        if (recordToUpdate !== '') {
            $.post("/Panier/RemoveProduct", { "id": recordToUpdate }, function (data) {
                $("#row-" + recordToUpdate).fadeOut('slow');
                $("#totalapayer").text(data.Total);
            });
        }
    });
});