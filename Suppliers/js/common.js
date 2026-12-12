
var isForExcel = false;

function GetKala(TaminkonandehList, dropDownID , byNo) {

    if (TaminkonandehList == 'null' || TaminkonandehList == null) {

        $(dropDownID).html("");
        $(dropDownID).val(null).trigger('change');
        return;
    }
    $.ajax({
        url: '/ReportGroup/GetKala',
        ype: 'GET',
        dataType: "json",

        data: {
            TaminkonandehList: TaminkonandehList, byKalaNO: byNo
        },
        beforeSend: function () {

        },
        success: function (data) {

            $(dropDownID).html("");
            var options = "";
            $.each(data, function (i, row) {
                 
                    options += "<option value='" + row.KalaSN + "'>" + row.KalaDS + "</option>";
                
                
            });
            $(dropDownID).append(options);

        },
        error: function (data) { alert(error); }
    });
}
function setColorToSumRow() {
    var trCount = $('#grid').find('tbody tr').length;
    if (String(trCount) == '1') {
        return;
    }
    var s = $('#grid').find('tbody td');

    $.each(s, function (i, row) {
        if (row.innerHTML == 'true') {

            var r = $(row).parent();
           
            r.addClass('sumClass');
            r.removeClass('k-alt');
            return;

        }
        
    });
    
}
function showAlert(isSuccess, title, message) {
    var status = "info"
    if (!isSuccess)
        status = 'warning'
    swal.fire(
        title,
        message,
        status
    );
}