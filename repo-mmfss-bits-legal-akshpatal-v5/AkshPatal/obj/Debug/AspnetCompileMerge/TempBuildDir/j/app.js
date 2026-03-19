var reload = null;
function SessionExpireAlert(timeout) {
    var seconds = timeout / 1000;
    setTimeout(function () {
        $('#sessionAlertModal>.modal-dialog>.modal-content>.modal-body>p').html("Your Session will Expire.Do you want to continue ?");
        $('#sessionAlertModal').modal('show');
    }, timeout - 30 * 1000);

    reload = setTimeout(function () {
        sessionStorage.clear();
        ExtendedAjaxCall('Default.aspx/Logout', null, 'GET', null, null, null, null);
        $('#sessionAlertModal').modal('hide');
        window.location = "../Error/Expired.aspx";
    }, timeout);
};

$('#btnModalYes').click(function () {
    clearTimeout(reload);
    reload = null;

    ExtendedAjaxCall('Default.aspx/Timout', null, 'GET',
        function (result) {
            var timeout = parseInt(result.d);
            var seconds = timeout / 1000;
            setTimeout(function () {
                $('#sessionAlertModal>.modal-dialog>.modal-content>.modal-body>p').html("Your Session will Expire.Do you want to continue ?");
                $('#sessionAlertModal').modal('show');
            }, timeout - 30 * 1000);

            reload = setTimeout(function () {
                sessionStorage.clear();
                ExtendedAjaxCall('Default.aspx/Logout', null, 'GET', null, null, null, null);
                $('#sessionAlertModal').modal('hide');
                window.location = "../Error/Expired.aspx";
            }, timeout);
        }, null, null, OnComplete);


});

$('#btnModalNo').click(function () {
    $('#sessionAlertModal').modal('hide');
    $('#lnkLogout').click();
    ExtendedAjaxCall('Default.aspx/Logout', null, 'GET', null, null, null, null, false);
    ResetSession();
});

function ResetSession() {
    window.location = window.location.href;
}

function ExceptionLog(errormsg, errorsrc) {
    $.ajax({
        type: "POST",
        url: '../Error/ErrorPage.aspx/ExceptionLog',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: JSON.stringify({ ErrorMsg: errormsg, Errsource: errorsrc })
    });
}

window.onerror = function (message, source, lineno) {
    ExceptionLog("Error Type : NonAjaxError; Error: " + message + " at line " + lineno + " in " + source, source);
}

$('.mini').click(function () {
    var symbol = $(this).text();
    var target = $(this).attr('icr-height');
    var href = $(this).attr('href');
    if (symbol === '+') {
        $(this).text('-');
    } else {
        $(this).text('+');
    }

    if (typeof (target) !== 'undefined' && target !== '') {
        var hrefheight = $(href).height();
        var targetheight = $(target).parent('div').height();
        var incrheight = Number($(target).attr('tblheight'));

        if (symbol === '-') {
            $(target).parent('div').css('maxHeight', (targetheight + hrefheight + 30) + 'px');
            $(target).attr('tblheight', hrefheight);
        } else {
            $(target).parent('div').css('maxHeight', (targetheight - incrheight - 30) + 'px');
            $(target).attr('tblheight', 0);
        }
    }
});

function getQuerystring(key) {
    key = key.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
    var regex = new RegExp("[\\?&]" + key + "=([^&#]*)");
    var qs = regex.exec(window.location.href);
    if (qs != undefined) {
        return qs[1];
    } else {
        return '0';
    }
}

function ExtendedAjaxCall(sUrLWcfMethod, sParam, type, successCallBack, errorCallBack, beforeSendCall, completeCall, IsAsync) {
    if (IsAsync == null) {
        IsAsync = true;
    }
    if (sParam != null && $.trim(sParam) != '') {
        $.ajax({
            url: sUrLWcfMethod,
            dataType: "json",
            async: IsAsync,
            type: type,
            data: JSON.stringify(sParam),
            beforeSend: beforeSendCall,
            contentType: "application/json; charset=utf-8",
            success: successCallBack,
            error: errorCallBack,
            complete: completeCall
        });
    } else {
        $.ajax({
            url: sUrLWcfMethod,
            dataType: "json",
            type: type,
            async: IsAsync,
            beforeSend: beforeSendCall,
            contentType: "application/json; charset=utf-8",
            success: successCallBack,
            error: errorCallBack,
            complete: completeCall
        });
    }
}

function OnError(jqXHR, textStatus, err) {
    console.error(jqXHR);
    console.error('Error Status : ' + textStatus);
    console.error('Error : ' + err);
    $('#preloader').hide();
}

function OnAuthorize(jqXHR, settings) {
    isAuthorize(jqXHR);
    $('#preloader').show();
}

function OnComplete() {
    $('#preloader').hide();
}

function beforeSendCall() {
    //$('#preloader').show();
    $.ajax({
        url: 'Home.aspx/CheckValidUser',
        dataType: "json",
        type: 'GET',
        async: false,
        contentType: "application/json; charset=utf-8",
        success: function (result) {
            if (result.d == false) {
                //jqXHR.abort(event);
                window.location = '../Error/Expired';
            }
        }
    });
}

function isAuthorize(jqXHR) {
    $.ajax({
        url: 'Default.aspx/CheckValidUser',
        dataType: "json",
        type: 'GET',
        async: false,
        contentType: "application/json; charset=utf-8",
        success: function (result) {
            if (result.d == false) {
                jqXHR.abort(event);
                window.location.href = '../Error/AuthenticationError';
            }
        }
    });
}

$('#lnkLogout,#lnkHome').click(function () {
    sessionStorage.clear();
});

function ShowActiveReviewCycleStatus() {
    $('#tdrevcycheader').html('');
    var revdesc = sessionStorage.getItem('RevCycDesc');
    $('#tdrevcycheader').html('<ul class="pull-left" style="padding: 6px;font-weight: 600;"><li>' + revdesc + '</li></ul>');
}

function MessageCenter(message, type) {
    if ($('#lblErrormsg').hasClass('basic-text')) {
        $('#lblErrormsg').removeClass('basic-text');
    } else if ($('#lblErrormsg').hasClass('red-text')) {
        $('#lblErrormsg').removeClass('red-text');
    } else if ($('#lblErrormsg').hasClass('green-text')) {
        $('#lblErrormsg').removeClass('green-text');
    }
    if (type == 'success') {
        $('#lblErrormsg').addClass('green-text');
    } else if (type == 'error') {
        $('#lblErrormsg').addClass('red-text');
    } else {
        $('#lblErrormsg').addClass('basic-text');
    }
    $('#lblErrormsg').addClass('basic-text');
    $('#lblErrormsg').text(message);
}

function MainBtnHandler(add, edit, save, report, search, cancel, help) {
    if (!add) {
        DisableButton($("#btnAdd"));
    } else if ($("#btnAdd").hasClass('disabled')) {
        EnableButton($("#btnAdd"));
    }
    if (!edit) {
        DisableButton($("#btnEdit"));
    } else if ($("#btnEdit").hasClass('disabled')) {
        EnableButton($("#btnEdit"));
    }
    if (!save) {
        DisableButton($("#btnSave"));
    } else if ($("#btnSave").hasClass('disabled')) {
        EnableButton($("#btnSave"));
    }
    if (!report) {
        DisableButton($("#btnReport"));
    } else if ($("#btnReport").hasClass('disabled')) {
        EnableButton($("#btnReport"));
    }
    if (!search) {
        DisableButton($("#btnSearch"));
    } else if ($("#btnSearch").hasClass('disabled')) {
        EnableButton($("#btnSearch"));
    }
    if (!cancel) {
        DisableButton($("#btnCancel"));
    } else if ($("#btnCancel").hasClass('disabled')) {
        EnableButton($("#btnCancel"));
    }
    if (!help) {
        DisableButton($("#btnHelp"));
    } else if ($("#btnHelp").hasClass('disabled')) {
        EnableButton($("#btnHelp"));
    }
}

function DisableButton(obj) {
    obj.unbind('click');
    obj.bind("click", function (ev) {
        ev.stopImmediatePropagation();
    });
    obj.addClass('disabled');
}

function EnableButton(obj) {
    obj.unbind('click');
    obj.removeClass('disabled');
}

function DateRangePicker(fromdate, todate, nooffrmmnt, nooftomnt, dateformat) {
    $(fromdate).datepicker("option", { minDate: null, maxDate: null });
    $(todate).datepicker("option", { minDate: null, maxDate: null });
    var dateFormat = dateformat,
          from = $(fromdate).datepicker({
              defaultDate: "+1w",
              dateFormat: dateFormat,
              numberOfMonths: nooffrmmnt,
              showOn: "button",
              buttonImage: "../Content/css/images/calendar.gif",
              buttonImageOnly: true,
              buttonText: "Select From date"
          }).on("change", function () {
              to.datepicker("option", "minDate", getDate(this));
          }),
          to = $(todate).datepicker({
              defaultDate: "+1w",
              dateFormat: dateFormat,
              numberOfMonths: nooftomnt,
              showOn: "button",
              buttonImage: "../Content/css/images/calendar.gif",
              buttonImageOnly: true,
              buttonText: "Select To date"
          }).on("change", function () {
              from.datepicker("option", "maxDate", getDate(this));
          });
    if ($(fromdate).val() != '' && $(fromdate).val() != null) {
        $(fromdate).change();
    }
    function getDate(element) {
        var date;
        try {
            date = $.datepicker.parseDate(dateFormat, element.value);
        } catch (error) {
            date = null;
        }
        return date;
    }
}

function ValidateCtrl(obj) {
    MessageCenter('', '');
    var IsValid = true;
    var _body = $(obj).attr('ctrl-body');

    $(_body + ' input.mandatory:text').each(function () {
        if ($(this).val().trim() == '') {
            if (typeof ($(this).attr('attr-error-msg')) === "undefined" || $(this).attr('attr-error-msg').trim() === '') {
                MessageCenter('Please enter a value', 'error');
            } else {
                MessageCenter($(this).attr('attr-error-msg').trim(), 'error');
            }
            IsValid = false;
            $(this).focus();
            $(this).addClass('red-border');
            return false;
        }
        else {
            $(this).removeClass('red-border');
        }
    });
    if (IsValid == true) {
        $(_body + ' select.mandatory').each(function () {
            var val = $(this).val();

            if (val != null) {
                val = $.trim(val);
            }
            var error_val = $(this).attr('error_val');

            if (error_val != null) {
                error_val = $.trim(error_val);
            }

            if ((val === null || val === '' || val === error_val) && typeof (error_val) !== "undefined") {
                if (typeof ($(this).attr('attr-error-msg')) === "undefined" || $(this).attr('attr-error-msg').trim() === '') {
                    MessageCenter('Please select something.', 'error');
                } else {
                    MessageCenter($(this).attr('attr-error-msg').trim(), 'error');
                }
                $(this).focus();
                $(this).addClass('red-border');
                IsValid = false;
                return false;
            }
            else {
                $(this).removeClass('red-border');
            }
        });
    }
    if (IsValid == true) {
        $(_body + ' textarea.mandatory').each(function () {
            if ($(this).val().trim() == '') {
                if (typeof ($(this).attr('attr-error-msg')) === "undefined" || $(this).attr('attr-error-msg').trim() === '') {
                    MessageCenter('Please enter a value', 'error');
                } else {
                    MessageCenter($(this).attr('attr-error-msg').trim(), 'error');
                }
                IsValid = false;
                $(this).focus();
                $(this).addClass('red-border');
                return false;
            }
            else {
                $(this).removeClass('red-border');
            }
        });
    }
    return IsValid;
}

function UserActivityLog(ref_no1, ref_type1, ref_no2, ref_type2, ref_no3, ref_type3, IsMobile, Event, ref_1_desc, ref_2_desc, ref_3_desc) {
    var data = {
        Ref_No_1: ref_no1,
        Ref_Type_1: ref_type1,
        Ref_No_2: ref_no2,
        Ref_Type_2: ref_type2,
        Ref_No_3: ref_no3,
        Ref_Type_3: ref_type3,
        IsMobile: IsMobile,
        Event: Event,
        Ref_No_1_Desc: ref_1_desc,
        Ref_No_2_Desc: ref_2_desc,
        Ref_No_3_Desc: ref_3_desc
    }
    //ExtendedAjaxCall('RightsReview.aspx/UserReviewActivityLog', data, 'POST', null, null, null, null);
}

function pageLoad() {
    $('#preloader').hide();
}

//$(function () { $('#preloader').hide(); });
//if (typeof (Sys) != "undefined") {
//    var prm = Sys.WebForms.PageRequestManager.getInstance();
//    prm.add_endRequest(function (args, sender) {
//        $('input[type=submit]').click(function () {
//            $('#preloader').show();
//        });
//        $('#preloader').hide();
//    });
//}

$(document).ready(function () {
    CMenuClick();
});

//if (typeof (Sys) != "undefined") {
//    var prm = Sys.WebForms.PageRequestManager.getInstance();
//    prm.add_endRequest(function (args, sender) {
//        CMenuClick();
//    });
//}

function CMenuClick() {
    $('#CMen>.level1>li').click(function () {
        $('#CMen>.level1>li>ul.level2').attr("style", "display: none !important;position: absolute; top: 100%; left: 0px;");
        $(this).find('ul.level2').attr("style", "display: block !important;position: absolute; top: 100%; left: 0px;");
    });

    $("#CMen>.level1>li>ul.level2>li").hover(
        function () {
            $(this).parent('ul.level2').attr("style", "display: block !important;position: absolute; top: 100%; left: 0px;");
        },
        function () {
            $(this).parent('ul.level2').attr("style", "display: block !important;position: absolute; top: 100%; left: 0px;");
        }
    );
    $("#CMen>.level1>li>ul.level2>li").mouseout(function () {
        $(this).parent('ul.level2').attr("style", "display: none !important;position: absolute; top: 100%; left: 0px;");
    }, function () {
        $(this).parent('ul.level2').attr("style", "display: none !important;position: absolute; top: 100%; left: 0px;");
    });
}

function validatemsg(msg, type) {
    try {

        $("#lblErrormsg").text(msg);

        if ($('#lblErrormsg').hasClass('basic-text')) {
            $('#lblErrormsg').removeClass('basic-text');
        } else if ($('#lblErrormsg').hasClass('red-text')) {
            $('#lblErrormsg').removeClass('red-text');
        } else if ($('#lblErrormsg').hasClass('green-text')) {
            $('#lblErrormsg').removeClass('green-text');
        }
        if (type == 'success') {
            $('#lblErrormsg').addClass('green-text');
        } else if (type == 'danger') {
            $('#lblErrormsg').addClass('red-text');
        } else {
            $('#lblErrormsg').addClass('basic-text');
        }
        $('#lblErrormsg').addClass('basic-text');
        $('#lblErrormsg').text(msg);

    } catch (e) {
    }
    $(window).scrollTop(0);
}

function chkNumeric(event) {
    if (event.keyCode != undefined) {
        if (!((event.keyCode > 31) && (event.keyCode >= 48) && (event.keyCode <= 57) || (event.keyCode >= 96 && event.keyCode <= 105) || ((event.keyCode == 8) || (event.keyCode == 9) || (event.keyCode == 38) || (event.keyCode == 39) || (event.keyCode == 37) || (event.keyCode == 46) || (event.keyCode == 189) || (event.keyCode == 109)))) {
            $("#lblErrormsg").text("Required Only Numbers");
            $("#lblErrormsg").css("color", "red");
            //document.getElementById("ContentPlaceHolder1_lblErrormsg").innerHTML = "Reqd.: Only Numbers ";
            event.keyCode = 0;
            event.returnValue = false;
            return;
        } else { $("#lblErrormsg").text(''); }
    }
}

function fnValidatePhoneNo(Obj) {
    try {
        if (Obj == null) Obj = window.event.srcElement;
        if (Obj.value != "") {
            ObjVal = Obj.value;
            var PhoneVal = /^\d{10}$/;
            if (ObjVal.search(PhoneVal) == -1) {
                validatemsg("Invalid Phone No.", "success");
                //Obj.focus();
                return false;
            }
            else {
                validatemsg("", "danger");
                return true;
            }
        }
    } catch (e) {
    }
}

function fnValidatePostal(Obj) {
    try {
        if (Obj == null) Obj = window.event.srcElement;
        if (Obj.value != "") {
            ObjVal = Obj.value;
            var PhoneVal = /^\d{6}$/;
            if (ObjVal.search(PhoneVal) == -1) {
                validatemsg("Invalid Postal Code", "success");
                return false;
            }
            else {
                return true;
            }
        }
    } catch (e) {
    }
}


function BindDLL_AjaxCall(ddl, sUrLWcfMethod, sParam, type, successCallBack, errorCallBack, beforeSendCall, completeCall, IsAsync) {
    if (IsAsync == null) {
        IsAsync = true;
    }

    if (sParam != null && $.trim(sParam) != '') {
        $.ajax({
            url: sUrLWcfMethod,
            dataType: "json",
            async: IsAsync,
            type: type,
            data: JSON.stringify(sParam),
            beforeSend: beforeSendCall,
            contentType: "application/json; charset=utf-8",
            success: function (result) {
                Bind_DD(result.d, ddl)
            },
            error: errorCallBack,
            complete: completeCall
        });
    } else {
        $.ajax({
            url: sUrLWcfMethod,
            dataType: "json",
            type: type,
            async: IsAsync,
            beforeSend: beforeSendCall,
            contentType: "application/json; charset=utf-8",
            success: function (result) {
                Bind_DD(result.d, ddl)
            },
            error: errorCallBack,
            complete: completeCall
        });
    }
}


function Bind_DD(result, Id) {

    var Res = JSON.parse(result);
    $('#' + Id + ' option').remove();
    $('#' + Id).append('<option value="select">Select</option>');
    if (Res.Status == "1") {

        $.each(Res.Data, function (key, item) {
            $('#' + Id).append('<option value="' + item.Code + '">' + item.Dec + '</option>');
        });
    }


}