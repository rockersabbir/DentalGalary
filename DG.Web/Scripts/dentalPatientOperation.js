function AddTreatmentRow() {
    var trCount = $("#TreatmentItemTbody").find('tr').length;
    var today = new Date().toISOString().slice(0, 10);
    $("#TreatmentItemTbody").append(
        '<tr>' +
        '<td><label id="lblSerial">' + (trCount + 1) + '</label></td>' +
        '<td><input class="form-control" id="ItemList_' + trCount + '__ItemDate" name="ItemList[' + trCount + '].ItemDate" type="date" value="' + today + '"></td>' +
        '<td><input class="form-control" id="ItemList_' + trCount + '__TreatmentRecord" name="ItemList[' + trCount + '].TreatmentRecord" type="text" value=""></td>' +
        '<td><input class="form-control amount-input" id="ItemList_' + trCount + '__Amount" name="ItemList[' + trCount + '].Amount" onkeyup="CalculateDue(this)" type="text" value=""></td>' +
        '<td><input class="form-control paid-input" id="ItemList_' + trCount + '__Paid" name="ItemList[' + trCount + '].Paid" onkeyup="CalculateDue(this)" type="text" value=""></td>' +
        '<td><input class="form-control due-input" id="ItemList_' + trCount + '__Due" name="ItemList[' + trCount + '].Due" readonly="readonly" type="text" value=""></td>' +
        '<td><input class="form-control" id="ItemList_' + trCount + '__PatientSignature" name="ItemList[' + trCount + '].PatientSignature" type="text" value=""></td>' +
        '<td><input class="form-control" id="ItemList_' + trCount + '__DoctorSignature" name="ItemList[' + trCount + '].DoctorSignature" type="text" value=""></td>' +
        '<td class="text-center"><span onclick="removeTreatmentRow(this)" class="fa fa-times-circle text-danger" style="font-size: 22px;"></span></td>' +
        '</tr>'
    );
}

function removeTreatmentRow(obj) {
    $(obj).closest('tr').remove();
    refreshTreatmentSerial();
}

function refreshTreatmentSerial() {
    var row = 1;
    $("#TreatmentItemTbody").find('tr').each(function () {
        $(this).find('[id="lblSerial"]').text(row);
        row++;
    });
}

function CalculateDue(obj) {
    var $row = $(obj).closest('tr');
    var amount = parseFloat($row.find('[name$=".Amount"]').val());
    var paid = parseFloat($row.find('[name$=".Paid"]').val());
    amount = isNaN(amount) ? 0 : amount;
    paid = isNaN(paid) ? 0 : paid;
    if (amount < 0) {
        $row.find('[name$=".Amount"]').val('0');
        amount = 0;
    }
    if (paid < 0) {
        $row.find('[name$=".Paid"]').val('0');
        paid = 0;
    }
    if (paid > amount) {
        paid = amount;
        $row.find('[name$=".Paid"]').val(amount.toFixed(2));
    }
    $row.find('[name$=".Due"]').val((amount - paid).toFixed(2));
}

$(document).on('change', '#UploadedFiles', function () {
    var preview = $('#attachmentPreview');
    preview.empty();
    var files = this.files;
    if (!files || !files.length) {
        return;
    }
    for (var i = 0; i < files.length; i++) {
        (function (file) {
            var col = $('<div class="col-md-3" style="margin-bottom:10px;"></div>');
            var isImage = file.type && file.type.indexOf('image/') === 0;
            if (isImage) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    var img = $('<img class="img-thumbnail" />').attr('src', e.target.result)
                        .css({ height: '140px', width: '100%', 'object-fit': 'cover' });
                    var caption = $('<div class="text-center"></div>').append($('<small></small>').text(file.name));
                    col.append(img).append(caption);
                    preview.append(col);
                };
                reader.readAsDataURL(file);
            } else {
                var thumb = $('<div class="thumbnail text-center" style="padding:20px;"></div>');
                thumb.append('<i class="fa fa-file-pdf-o fa-3x text-danger"></i>');
                thumb.append($('<div></div>').append($('<small></small>').text(file.name)));
                col.append(thumb);
                preview.append(col);
            }
        })(files[i]);
    }
});

function deleteDentalAttachment(id) {
    if (!confirm('Delete this attachment?')) {
        return;
    }
    var url = $('#existingAttachments').data('delete-url');
    var token = $('input[name="__RequestVerificationToken"]').val();
    $.ajax({
        url: url,
        type: 'POST',
        data: { id: id, __RequestVerificationToken: token },
        success: function (response) {
            if (response.success) {
                $('#attachment-card-' + id).remove();
                if ($('#existingAttachments .attachment-card').length === 0) {
                    $('#existingAttachments').append('<div class="col-md-12"><p class="text-muted no-attachments">No files uploaded yet.</p></div>');
                }
            } else {
                $.alert(response.message || 'Could not delete the file.', '<i class="fa fa-exclamation-circle" aria-hidden="true"> Alert</i>');
            }
        },
        error: function () {
            $.alert('Could not delete the file.', '<i class="fa fa-exclamation-circle" aria-hidden="true"> Alert</i>');
        }
    });
}

function submitDentalOperation() {
    var isValid = true;
    $("#TreatmentItemTbody").find('tr').each(function () {
        var amount = parseFloat($(this).find('[name$=".Amount"]').val());
        var paid = parseFloat($(this).find('[name$=".Paid"]').val());
        amount = isNaN(amount) ? 0 : amount;
        paid = isNaN(paid) ? 0 : paid;
        if (paid > amount || amount < 0 || paid < 0) {
            isValid = false;
            $(this).addClass('has-error');
        }
    });
    if (!isValid) {
        $.alert('Paid cannot be greater than Amount, and values cannot be negative.', '<i class="fa fa-exclamation-circle" aria-hidden="true"> Alert</i>');
        return;
    }
    rearrangeNameSuffix('#TreatmentItemTbody');
    SubmitAndDisplayProgressMessage('#dentalOperationForm', '.btnSave', 'Saving..');
}
