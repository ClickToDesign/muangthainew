
function stickyHeader() {
    if ($('.body-normal > .stricky').length) {
        var strickyScrollPos = $('.body-normal > .stricky').next().offset().top;
        if ($(window).scrollTop() > strickyScrollPos) {
            $('.body-normal > .stricky').addClass('stricky-fixed');
        }
        else if ($(this).scrollTop() <= strickyScrollPos) {
            $('.body-normal > .stricky').removeClass('stricky-fixed');
        }
    }
    
}

if ($('.body-single > .stricky').length) {
    $('.body-single > .stricky').addClass('stricky-fixed');
}

// -- Send image datepicker (holiday API)
// Temporary: false = original behavior (weekends only). Set true to re-enable Holiday API.
var sendImageUseHolidayApi = false;
var sendImageHolidayMap = {};
var sendImageHolidayLoadedMonths = {};
var sendImageHolidayApiFailed = false;
var sendImageHolidayLoading = false;
var sendImageDateMin = null;
var sendImageDateMax = null;
// Test helper: treat this as transaction date (today). Set to '' for production.
var sendImageFixedTransactionDateForTest = '';

function getSendImageTransactionDate() {
    var fixedDate = parseBuddhistDateString(sendImageFixedTransactionDateForTest);
    if (fixedDate) {
        return fixedDate;
    }

    var today = new Date();
    today.setHours(0, 0, 0, 0);
    return today;
}

function getSendImageSelectableDateRange() {
    var transactionDate = getSendImageTransactionDate();
    var minDate = new Date(transactionDate.getTime());
    minDate.setDate(minDate.getDate() + 1);
    var maxDate = new Date(transactionDate.getTime());
    maxDate.setDate(maxDate.getDate() + 9);
    minDate.setHours(0, 0, 0, 0);
    maxDate.setHours(0, 0, 0, 0);
    return { minDate: minDate, maxDate: maxDate };
}

window.getSendImageTransactionDate = getSendImageTransactionDate;

function getDataServiceUrl(action) {
    return '../Data/' + action;
}

function formatSendImageDateKey(date) {
    var y = date.getFullYear();
    var m = ('0' + (date.getMonth() + 1)).slice(-2);
    var d = ('0' + date.getDate()).slice(-2);
    return y + '-' + m + '-' + d;
}

function normalizeHolidayDateKey(value) {
    if (!value) {
        return '';
    }

    var text = String(value).split('T')[0];
    var parts = text.split('-');
    if (parts.length !== 3) {
        return '';
    }

    var year = parseInt(parts[0], 10);
    var month = parseInt(parts[1], 10);
    var day = parseInt(parts[2], 10);
    if (isNaN(year) || isNaN(month) || isNaN(day)) {
        return '';
    }

    if (year > 2400) {
        year -= 543;
    }

    return year + '-' + ('0' + month).slice(-2) + '-' + ('0' + day).slice(-2);
}

function parseBuddhistDateString(value) {
    if (!value) {
        return null;
    }

    var parts = value.split('/');
    if (parts.length !== 3) {
        return null;
    }

    var day = parseInt(parts[0], 10);
    var month = parseInt(parts[1], 10);
    var buddhistYear = parseInt(parts[2], 10);
    if (isNaN(day) || isNaN(month) || isNaN(buddhistYear)) {
        return null;
    }

    var date = new Date(buddhistYear - 543, month - 1, day);
    date.setHours(0, 0, 0, 0);
    return date;
}

function getRequiredHolidayMonths(minDate, maxDate) {
    var months = [];
    var cursor = new Date(minDate.getFullYear(), minDate.getMonth(), 1);
    var last = new Date(maxDate.getFullYear(), maxDate.getMonth(), 1);

    while (cursor <= last) {
        months.push({ year: cursor.getFullYear(), month: cursor.getMonth() + 1 });
        cursor.setMonth(cursor.getMonth() + 1);
    }

    return months;
}

function mergeSendImageHolidays(items) {
    if (!items || !items.length) {
        return;
    }

    for (var i = 0; i < items.length; i++) {
        var itemDate = items[i].date || items[i].Date;
        var itemDesc = items[i].description || items[i].Description || '';
        var key = normalizeHolidayDateKey(itemDate);
        if (key) {
            sendImageHolidayMap[key] = itemDesc;
        }
    }
}

function ensureSendImageHolidaysLoadedForMonth(year, month, callback) {
    if (!sendImageUseHolidayApi || sendImageHolidayApiFailed) {
        if (callback) { callback(); }
        return;
    }

    var cacheKey = year + '-' + month;
    if (sendImageHolidayLoadedMonths[cacheKey]) {
        if (callback) { callback(); }
        return;
    }

    sendImageHolidayLoading = true;
    loadSendImageHolidays(year, month).always(function () {
        sendImageHolidayLoading = false;
        if (callback) { callback(); }
    });
}

function loadSendImageHolidays(year, month) {
    if (!sendImageUseHolidayApi) {
        return $.Deferred().resolve().promise();
    }

    var cacheKey = year + '-' + month;
    if (sendImageHolidayLoadedMonths[cacheKey]) {
        return $.Deferred().resolve().promise();
    }

    return $.getJSON(getDataServiceUrl('GetHoliday'), { calendarYear: year, calendarMonth: month })
        .done(function (data) {
            sendImageHolidayLoadedMonths[cacheKey] = true;
            mergeSendImageHolidays(data);
        })
        .fail(function () {
            sendImageHolidayApiFailed = true;
        });
}

function ensureSendImageHolidaysLoaded(callback, extraMonths) {
    if (!sendImageUseHolidayApi || !sendImageDateMin || !sendImageDateMax) {
        if (callback) { callback(); }
        return;
    }

    var months = getRequiredHolidayMonths(sendImageDateMin, sendImageDateMax);
    if (extraMonths && extraMonths.length) {
        for (var m = 0; m < extraMonths.length; m++) {
            var exists = false;
            for (var n = 0; n < months.length; n++) {
                if (months[n].year === extraMonths[m].year && months[n].month === extraMonths[m].month) {
                    exists = true;
                    break;
                }
            }
            if (!exists) {
                months.push(extraMonths[m]);
            }
        }
    }

    if (!months.length) {
        if (callback) { callback(); }
        return;
    }

    if (sendImageHolidayApiFailed) {
        if (callback) { callback(); }
        return;
    }

    var pending = [];
    for (var i = 0; i < months.length; i++) {
        var item = months[i];
        var cacheKey = item.year + '-' + item.month;
        if (!sendImageHolidayLoadedMonths[cacheKey]) {
            pending.push(loadSendImageHolidays(item.year, item.month));
        }
    }

    if (!pending.length) {
        if (callback) { callback(); }
        return;
    }

    sendImageHolidayLoading = true;
    $.when.apply($, pending).always(function () {
        sendImageHolidayLoading = false;
        if (callback) { callback(); }
    });
}

function refreshSendImageDatePickerInputs($inputs) {
    if ($inputs && $inputs.length) {
        $inputs.datepicker('refresh');
    }
}

function sendImageBeforeShowDay(date) {
    var weekendCheck = $.datepicker.noWeekends(date);
    if (!weekendCheck[0]) {
        return weekendCheck;
    }

    if (sendImageUseHolidayApi && !sendImageHolidayApiFailed) {
        var key = formatSendImageDateKey(date);
        if (sendImageHolidayMap[key]) {
            return [false, 'ui-state-disabled', sendImageHolidayMap[key]];
        }
    }

    return [true, ''];
}

window.initSendImageDatePicker = function () {
    var $inputs = $('.datepicker-sendimagedate');
    if (!$inputs.length) {
        return;
    }

    sendImageHolidayMap = {};
    sendImageHolidayLoadedMonths = {};
    sendImageHolidayApiFailed = false;
    sendImageHolidayLoading = false;

    var dateRange = getSendImageSelectableDateRange();
    sendImageDateMin = dateRange.minDate;
    sendImageDateMax = dateRange.maxDate;

    $inputs.each(function () {
        var $input = $(this);
        if ($input.hasClass('hasDatepicker')) {
            $input.datepicker('destroy');
        }

        $input.datepicker({
            dateFormat: 'dd/mm/yy',
            isBuddhist: true,
            changeMonth: true,
            minDate: sendImageDateMin,
            maxDate: sendImageDateMax,
            yearRange: "c-100:+c+10",
            dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
            monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
            monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.'],
            beforeShowDay: sendImageBeforeShowDay,
            beforeShow: function (input, inst) {
                setTimeout(function () {
                    $('.ui-datepicker').css('z-index', 99990);
                }, 0);

                if (sendImageUseHolidayApi && !sendImageHolidayApiFailed) {
                    var visibleYear = inst.drawYear || inst.selectedYear;
                    var visibleMonth = (inst.drawMonth != null ? inst.drawMonth : inst.selectedMonth) + 1;
                    ensureSendImageHolidaysLoaded(function () {
                        $(input).datepicker('refresh');
                    }, [{ year: visibleYear, month: visibleMonth }]);
                }
            },
            onChangeMonthYear: function (year, month, inst) {
                if (sendImageUseHolidayApi && !sendImageHolidayApiFailed) {
                    ensureSendImageHolidaysLoadedForMonth(year, month, function () {
                        $(inst.input).datepicker('refresh');
                    });
                }
            }
        });
    });

    ensureSendImageHolidaysLoaded(function () {
        refreshSendImageDatePickerInputs($inputs);
    });
}
