$(function () {
    $(".select2").select2({ width: "100%" });

    function reindex() {
        $("#medicine-table tbody tr").each(function (i) {
            $(this).find("select, input").each(function () {
                var name = $(this).attr("name");
                if (!name) { return; }
                $(this).attr("name", name.replace(/MedicineList\[\d+\]/, "MedicineList[" + i + "]"));
                var id = $(this).attr("id");
                if (id) {
                    $(this).attr("id", id.replace(/MedicineList_\d+__/, "MedicineList_" + i + "__"));
                }
            });
        });
    }

    $("#add-medicine").on("click", function () {
        var $row = $("#medicine-table tbody tr:first").clone();
        $row.find("select").val("");
        $row.find("input[type=number]").each(function () {
            var name = $(this).attr("name") || "";
            if (name.indexOf("Morning") >= 0) { $(this).val("1"); }
            else if (name.indexOf("Noon") >= 0) { $(this).val("0"); }
            else if (name.indexOf("Night") >= 0) { $(this).val("1"); }
            else if (name.indexOf("DurationDays") >= 0) { $(this).val("5"); }
        });
        $("#medicine-table tbody").append($row);
        reindex();
    });

    $("#medicine-table").on("click", ".remove-medicine", function () {
        if ($("#medicine-table tbody tr").length === 1) {
            $(this).closest("tr").find("select").val("");
            return;
        }
        $(this).closest("tr").remove();
        reindex();
    });
});
