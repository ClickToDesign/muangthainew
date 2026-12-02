var app = angular.module('App', ['ngRoute', 'angular.filter', 'oc.lazyLoad', 'oitozero.ngSweetAlert', 'ui.bootstrap', 'dx','textAngular']);

app.run(function ($rootScope) {
    $rootScope.inputIntEmpty = { mDec: '0', wEmpty: '' };
    $rootScope.inputInt = { mDec: '0', wEmpty: 'zero' };
    $rootScope.inputDec = { mDec: '2', wEmpty: 'zero' };
});

app.config(function ($routeProvider) {
    $routeProvider
        .when('/search', { templateUrl: 'Search' })
        .when('/search/:key', { templateUrl: 'Search' })
        .when('/buy-insure/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key', { templateUrl: 'BuyInsure' })
        .when('/buy-insure/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key/:quotationNo', { templateUrl: 'BuyInsure' })
        .when('/compare/:search/:key', { templateUrl: 'Compare' })
        .when('/compare/:search/:key/:quotationNo', { templateUrl: 'Compare' })
        //.when('/compare/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key/:coverage', { templateUrl: 'Compare' })
        //.when('/compare/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key/:coverage/:quotationNo', { templateUrl: 'Compare' })
        .when('/payment', { templateUrl: 'Payment' })
        .when('/payment/:carBrand/:carModel/:carYear/:key', { templateUrl: 'Payment' })
        .when('/login', { templateUrl: 'Login' })
        .when('/forget', { templateUrl: 'Forget' })
        .when('/register', { templateUrl: 'Register' })
        .when('/profile', { templateUrl: 'EditProfile' })
        .when('/order', { templateUrl: 'Order' })
        .when('/order-detail/:formType/:id', { templateUrl: 'OrderDetail' })
        .when('/report-order', { templateUrl: 'ReportOrder' })
        .when('/report-order/:jobType', { templateUrl: 'ReportOrder' })
        .when('/quotation', { templateUrl: 'Quotation' })
        .when('/error', { templateUrl: 'Home/Error' })
        .when('/memb-error', { templateUrl: 'Home/MembError' })
        // -- Index
        .otherwise({ redirectTo: '/search' });
});

//app.config([
//    '$httpProvider', function ($httpProvider) {
//        // Initialize get if not there
//        if (!$httpProvider.defaults.headers.get) {
//            $httpProvider.defaults.headers.get = {};
//        }
//        // Enables Request.IsAjaxRequest() in ASP.NET MVC
//        $httpProvider.defaults.headers.common["X-Requested-With"] = 'XMLHttpRequest';
//        // Disable IE ajax request caching
//        $httpProvider.defaults.headers.get['If-Modified-Since'] = '0';
//        $httpProvider.defaults.headers.get['Accept-Language'] = 'th-TH, th; q=0.9';
//    }
//]);

app.directive('icheck', function ($timeout, $parse) {
    return {
        require: 'ngModel',
        link: function ($scope, element, $attrs, ngModel) {
            return $timeout(function () {
                var value;
                value = $attrs['value'];

                $scope.$watch($attrs['ngModel'], function (newValue) {
                    try {
                        $(element).iCheck('update');
                    }
                    catch (e) { }
                });

                $scope.$watch($attrs['ngDisabled'], function (newValue) {
                    try {
                        $(element).iCheck(newValue ? 'disable' : 'enable');
                        $(element).iCheck('update');
                    }
                    catch (ex) { }
                });

                try {
                    return $(element).iCheck({
                        checkboxClass: 'icheckbox_square-yellow',
                        radioClass: 'iradio_square-yellow'
                    }).on('ifChanged', function (event) {
                        if ($(element).attr('type') === 'checkbox' && $attrs['ngModel']) {
                            $scope.$apply(function () {
                                return ngModel.$setViewValue(event.target.checked);
                            });
                        }
                    }).on('ifClicked', function (event) {
                        if ($(element).attr('type') === 'radio' && $attrs['ngModel']) {
                            return $scope.$apply(function () {
                                if (ngModel.$viewValue !== value)
                                    return ngModel.$setViewValue(value);
                                else
                                    ngModel.$setViewValue(null);
                                ngModel.$render();
                                return;
                            });
                        }
                    });
                }
                catch (e) { }
            });
        }
    };
});

app.directive('repeatEnd', function () {
    return {
        restrict: "A",
        link: function (scope, element, attrs) {
            if (scope.$last) {
                scope.$eval(attrs.repeatEnd);
            }
        }
    };
});

app.directive('digitsOnly', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, ngModel) {
            function preventNonDigitKey(event) {
                var keyCode = event.which || event.keyCode;
                var isControlKey = keyCode === 8 || keyCode === 9 || keyCode === 13 || keyCode === 27 || keyCode === 46 ||
                    (keyCode >= 35 && keyCode <= 40);
                var isDigitKey = (keyCode >= 48 && keyCode <= 57 && !event.shiftKey) || (keyCode >= 96 && keyCode <= 105);

                if (!event.ctrlKey && !event.metaKey && !event.altKey && !isControlKey && !isDigitKey) {
                    event.preventDefault();
                }
            }

            element.on('keydown', preventNonDigitKey);

            ngModel.$parsers.push(function (value) {
                if (value === undefined || value === null) {
                    return value;
                }

                var valueText = value.toString();
                var sanitizedValue = valueText.replace(/[^0-9]/g, '');
                var maxLength = parseInt(attrs.maxlength, 10);

                if (!isNaN(maxLength)) {
                    sanitizedValue = sanitizedValue.substring(0, maxLength);
                }

                if (sanitizedValue !== valueText) {
                    ngModel.$setViewValue(sanitizedValue);
                    ngModel.$render();
                }

                return sanitizedValue;
            });

            scope.$on('$destroy', function () {
                element.off('keydown', preventNonDigitKey);
            });
        }
    };
});

app.factory('pageService', function ($window, $http, SweetAlert) {
    return {
        checkInSession: function (res) {
            try {
                if (!res.InSession) { $window.location.href = '../member/#/login'; return false; }
                else { return true; }
            } catch (ex) { return true; }
        },
        titlePersonData: ["นาย", "นาง", "นางสาว", "คุณ", "เจ้า", "เจ้าอธิการ", "ดร.", "ดร.ม.ล.", "ทหารพราน", "น.อ.ดร.", "น.อ.รศ.", "นรต.", "ผศ.", "ผศ.ดร.", "พ.อ.ม.ร.ว.", "พล.ต.ม.ร.ว.", "ม.จ.", "ร.ต.ม.ล.", "ร.ต.อ.", "ร.ต.อ.ดร.", "ร.อ.ม.ร.ว.", "รศ.", "รศ.ดร.", "ศ.ดร.", "ศจ.", "ศจ.ดร.", "ส.อ.ม.ล.", "หม่อม", "อาจารย์"],
        setRegex: function (html) {
            return $(html).text();
        },
        isEmail: function (email) {
            var pattern = /^([a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+(\.[a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+)*|"((([ \t]*\r\n)?[ \t]+)?([\x01-\x08\x0b\x0c\x0e-\x1f\x7f\x21\x23-\x5b\x5d-\x7e\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|\\[\x01-\x09\x0b\x0c\x0d-\x7f\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))*(([ \t]*\r\n)?[ \t]+)?")@(([a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.)+([a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.?$/i;
            return pattern.test(email);
        },
        isPhoneNumber: function (phoneNumber, length, required) {
            if (phoneNumber === undefined || phoneNumber === null || phoneNumber === '') {
                return !required;
            }

            return new RegExp('^[0-9]{' + length + '}$').test(phoneNumber);
        },
        //saveFile: function (url) {
        //    var filename = url.substring(url.lastIndexOf("/") + 1).split("?")[0];
        //    var xhr = new XMLHttpRequest();
        //    xhr.responseType = 'blob';
        //    xhr.onload = function () {
        //        var a = document.createElement('a');
        //        a.href = window.URL.createObjectURL(xhr.response);
        //        a.download = filename;
        //        a.style.display = 'none';
        //        document.body.appendChild(a);
        //        a.click();
        //    };
        //    xhr.open('GET', url);
        //    xhr.send();
        //},
        saveFile: function (fileName, fileUrl) {
            $http.get(fileUrl, { responseType: 'arraybuffer' })
                .then(function (response) {
                    var blob = new Blob([response.data], { type: 'application/octet-stream' });
                    var link = document.createElement('a');
                    link.href = window.URL.createObjectURL(blob);
                    link.download = fileName;
                    link.click();
                })
                .catch(function (error) {
                    console.error('Error downloading file:', error);
                });
        },
        alertSuccess: function (text) {
            swal({ title: "บันทึกสำเร็จ!", text: text, type: "success", confirmButtonText: "ตกลง" });
        },
        alertSaveSuccess: function (link) {
            swal({ title: 'บันทึกสำเร็จ!', text: 'คุณได้ทำการบันทึกข้อมูลเรียบร้อยแล้ว', type: "success", confirmButtonText: "ตกลง" }).then(function () { $window.location.href = link; });
        },
        alertSaveSuccess: function (text, link) {
            swal({ title: 'สำเร็จ!', text: text, type: "success", confirmButtonText: "ตกลง" }).then(function () { $window.location.href = link; });
        },
        alertHtmlSuccess: function (titleVal, htmlVal, showButton) {
            swal({ title: titleVal, type: "success", confirmButtonText: "ตกลง", showCancelButton: false, allowOutsideClick: false, html: htmlVal, showConfirmButton: showButton });
        },
        alertSendSuccess: function (text) {
            swal({ title: "สำเร็จ!", text: text, type: "success", confirmButtonText: "ตกลง" });
        },
        alertWarning: function (text) {
            swal({ title: "แจ้งเตือน!", text: text, type: "warning", confirmButtonText: "ตกลง" });
        },
        alertError: function (text) {
            swal({ title: "เกิดข้อผิดพลาด!", text: text, type: "error", confirmButtonText: "ตกลง" });
        },
        alertHtml: function (title, text, html) {
            swal({ title: title, text: text, type: "info", confirmButtonText: "ตกลง", html: html });
        },
        isDateFormat: function (dateStr) {
            var datePat = /^(\d{2,2})(\/)(\d{2,2})\2(\d{4}|\d{4})$/;
            var matchArray = dateStr.match(datePat); // is the format ok?
            if (matchArray == null) {
                //alert("Date must be in MM/DD/YYYY format")
                return false;
            }
            month = matchArray[3]; // parse date into variables
            day = matchArray[1];
            year = matchArray[4] - 543;
            if (month < 1 || month > 12) { // check month range
                //alert("Month must be between 1 and 12");
                return false;
            }
            if (day < 1 || day > 31) {
                //alert("Day must be between 1 and 31");
                return false;
            }
            if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) {
                //alert("Month " + month + " doesn't have 31 days!")
                return false;
            }
            if (month == 2) { // check for february 29th
                var isleap = (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0));
                if (day > 29 || (day == 29 && !isleap)) {
                    //alert("February " + year + " doesn't have " + day + " days!");
                    return false;
                }
            }
            return true;  // date is valid
        },
        parseAppDate: function (dateStr) {
            if (!dateStr) { return null; }
            var parts = String(dateStr).split('/');
            if (parts.length !== 3) { return null; }
            var day = parseInt(parts[0], 10);
            var month = parseInt(parts[1], 10) - 1;
            var year = parseInt(parts[2], 10);
            if (isNaN(day) || isNaN(month) || isNaN(year)) { return null; }
            if (year > 2400) { year -= 543; }
            var dt = new Date(year, month, day);
            if (isNaN(dt.getTime()) || dt.getFullYear() !== year || dt.getMonth() !== month || dt.getDate() !== day) {
                return null;
            }
            return dt;
        },
        formatAppDate: function (dt) {
            if (!dt || isNaN(dt.getTime())) { return ''; }
            var day = ('0' + dt.getDate()).slice(-2);
            var month = ('0' + (dt.getMonth() + 1)).slice(-2);
            return day + '/' + month + '/' + dt.getFullYear();
        },
        getCoverageDays: function (startStr, endStr) {
            var startDt = this.parseAppDate(startStr);
            var endDt = this.parseAppDate(endStr);
            if (!startDt || !endDt || endDt < startDt) { return 0; }
            return Math.round((endDt.getTime() - startDt.getTime()) / 86400000);
        },
        getAge: function (birthday, fromDate) {
            var yearNow = fromDate.getYear();
            var monthNow = fromDate.getMonth();
            var dateNow = fromDate.getDate();

            var yearDob = birthday.getYear();
            var monthDob = birthday.getMonth();
            var dateDob = birthday.getDate();
            var age = {};
            var ageString = "";
            var yearString = "";
            var monthString = "";
            var dayString = "";
            var dateAge = 0;
            var monthAge = 0;

            yearAge = yearNow - yearDob;

            if (monthNow >= monthDob)
                monthAge = monthNow - monthDob;
            else {
                yearAge--;
                monthAge = 12 + monthNow - monthDob;
            }

            if (dateNow >= dateDob)
                dateAge = dateNow - dateDob;
            else {
                monthAge--;
                dateAge = 31 + dateNow - dateDob;

                if (monthAge < 0) {
                    monthAge = 11;
                    yearAge--;
                }
            }
            age = {
                years: yearAge,
                months: monthAge,
                days: dateAge
            };

            return age;
        },
        confirm: function (title, text, callback) {
            swal({
                title: title,
                text: text,
                type: "info",
                showCancelButton: true,
                cancelButtonText: 'ยกเลิก',
                confirmButtonText: 'ยืนยัน',
                closeOnConfirm: true
            }).then(function () { callback(true); }, function (dismiss) { if (dismiss === 'cancel') { callback(false); } });
        },
        confirmHTML: function (title, html, callback) {
            swal({
                title: title,
                type: "info",
                showCancelButton: true,
                cancelButtonText: 'ยกเลิก',
                confirmButtonText: 'ยืนยัน',
                html: html,
                closeOnConfirm: true
            }).then(function () { callback(true); }, function (dismiss) { if (dismiss === 'cancel') { callback(false); } });
        },
        confirmDelete: function (text, callback) {
            swal({
                title: 'ยืนยันการลบข้อมูล',
                text: text,
                type: "info",
                showCancelButton: true,
                cancelButtonText: 'ยกเลิก',
                confirmButtonText: 'ยืนยัน',
                closeOnConfirm: true
            }).then(function () { callback(true); }, function (dismiss) { if (dismiss === 'cancel') { callback(false); } });
        }
    };

});

app.service('filterService', function () {
    this.model = {};
    this.setData = function (data) {
        this.model = data;
    };
    this.getData = function () {
        return this.model;
    };

    // --
    this.company = {};
    this.setCompData = function (data) {
        this.company = company;
    };
    this.getCompData = function () {
        return this.company;
    };
});

app.controller('Error', function ($scope, $window) {
    $window.location.href = '../';
});

app.controller('PageHeader', function ($scope, $http, $window, pageService) {
    $http.get("../Home/Contact_GetData").success(function (res) {
        $scope.Data = res;
    });
});

app.controller('MainWhyMake', function ($scope, $http, $window, pageService) {

    $http.get("../Data/GetWhyMakeHeader")
        .success(function (data) { $scope.WhyMakeHD = data[0]; });

    $http.get("../Data/GetWhyMakeContent")
        .success(function (data) {
            $scope.WhyMakeCT = data;
        });

});

app.controller('MainInsComp', function ($scope, $http, $window, pageService) {
    $http.get("../Data/GetInsCompany").success(function (data) { $scope.InsCompList = data; });
});

app.controller('MainNews', function ($scope, $http, $window, pageService) {

    $http.get("../Data/GetNews?count=4")
        .success(function (data) {
            $scope.NewsList = data;
        });

    $scope.Regex = function (html) {
        return pageService.setRegex(html);
    };
});

app.controller('CheckPrem', function ($scope, $http, $window, $timeout, pageService) {

    $scope.isRegister = false;
    $scope.advBoxShow = false;
    $scope.sumInsureStatus = true;
    $scope.SumInsureText = 'ทุนประกัน';
    $scope.SubmitText = 'ค้นหาเบี้ยประกัน .. คลิ๊ก!!';

    $scope.isNumber = function (val) {
        return !isNaN(parseFloat(val.replace(',', '')));
    };

    $http.get("Data/GetIsRegister").success(function (res) { $scope.isRegister = res; });
    $http.get("Data/GetCarBrand").success(function (res) { $scope.CarBrandList = res; });
    $http.get("Data/GetCarProvince").success(function (res) { $scope.CarProvinceList = res; });

    $scope.jobTypeChange = function (id) {
        $scope.Form.JobType = id;
        // --
        for (var i = 0; i < $scope.Form.PolTypeList.length; i++) {
            $scope.Form.PolTypeList[i].ItemChecked = false;
        }
    };

    $scope.carImageChange = function (name) {
        switch (name) {
            case 'toyota':
                $scope.Form.CarBrand = 'TOYO';
                break;
            case 'honda':
                $scope.Form.CarBrand = 'HOND';
                break;
            case 'nissan':
                $scope.Form.CarBrand = 'NISS';
                break;
            case 'mitsubishi':
                $scope.Form.CarBrand = 'MITS';
                break;
            case 'mazda':
                $scope.Form.CarBrand = 'MAZD';
                break;
            case 'ford':
                $scope.Form.CarBrand = 'FORD';
                break;
            case 'isuzu':
                $scope.Form.CarBrand = 'ISUZ';
                break;
        }
        $scope.carBrandChange();
    };

    $scope.carBrandChange = function () {
        //if ($scope.Form.CarBody === '') {
        //    $scope.Form.CarBrand = '';
        //    pageService.alertWarning('คุณยังไม่ได้เลือกประเภทรถที่จดทะเบียน');
        //}
        //else {
        if ($scope.Form.JobType === '' || $scope.Form.JobType === null) {
            pageService.alertWarning('คุณยังไม่ได้เลือกประเภทประกันภัยรถยนต์');
            $scope.Form.CarBrand = '';
            //$timeout(function () {
            //    $scope.Form.CarBody = '';
            //}, 500);
        }
        else {
            for (i = 0; i <= $scope.CarBrandList.length; i++) {
                try {
                    if ($scope.CarBrandList[i].CarBrandID === $scope.Form.CarBrand) {
                        $scope.Form.CarBrandName = $scope.CarBrandList[i].CarBrandName;
                        break;
                    }
                }
                catch (e) { }
            }
        }
        //}
        // --
        $scope.Form.CarModel = '';
        $scope.Form.CarModelName = '';
        $scope.Form.CarYear = '';
        $scope.CarYearList = [];
        $scope.Form.EngineSize = '';
        $scope.EngineSizeList = [];
        $scope.Form.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Form.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Form.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Form.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Form.SumInsure = '';
        $scope.SumInsureList = [];
        getCarModel();
        getSuminsured();
    };

    function getCarModel() {
        $http.get("Data/GetCarModel?carBody=" + $scope.Form.CarBody + "&carUse=" + $scope.Form.CarUse + "&carBrand=" + $scope.Form.CarBrand)
            .success(function (data) {
                $scope.CarModelList = data;
                if (data.length === 1) {
                    $scope.Form.CarModel = data[0].CarModelID;
                    $scope.carModelChange();
                    getSuminsured();
                }
            }).error(function (data, status) { });
    }

    $scope.carModelChange = function () {
        $scope.Form.CarYear = '';
        $scope.CarYearList = [];
        $scope.Form.EngineSize = '';
        $scope.EngineSizeList = [];
        $scope.Form.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Form.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Form.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Form.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Form.SumInsure = '';
        $scope.SumInsureList = [];
        $http.get("Data/GetCarYear?carBrand=" + $scope.Form.CarBrand + "&carModel=" + $scope.Form.CarModel)
            .success(function (data) {
                $scope.CarYearList = data;
                //$scope.CarYearList = data.filter(function (el) { return el != 2025; });
                if (data.length === 1) {
                    $scope.Form.CarYear = data[0];
                    $scope.carYearChange();
                    getSuminsured();
                }
            }).error(function (data, status) { });
        // --
        for (i = 0; i <= $scope.CarModelList.length; i++) {
            if ($scope.CarModelList[i].CarModelID === $scope.Form.CarModel) {
                $scope.Form.CarModelName = $scope.CarModelList[i].CarModelName;
                break;
            }
        }
    };

    $scope.carYearChange = function () {
        $scope.Form.EngineSize = '';
        $scope.EngineSizeList = [];
        $scope.Form.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Form.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Form.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Form.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Form.SumInsure = '';
        $scope.SumInsureList = [];
        $http.get("Data/GetEngineSize?carBrand=" + $scope.Form.CarBrand + "&carModel=" + $scope.Form.CarModel + "&carYear=" + $scope.Form.CarYear)
            .success(function (data) {
                $scope.EngineSizeList = data;
                if (data.length === 1) {
                    $scope.Form.EngineSize = data[0].toString();
                    $scope.engineSizeChange();
                    getSuminsured();
                }
            }).error(function (data, status) { });
    };

    $scope.engineSizeChange = function () {
        $scope.Form.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Form.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Form.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Form.SumInsure = '';
        $scope.SumInsureList = [];
        $http.get("Data/GetDoorSize?carBrand=" + $scope.Form.CarBrand + "&carModel=" + $scope.Form.CarModel + "&carYear=" + $scope.Form.CarYear + "&engineSize=" + $scope.Form.EngineSize)
            .success(function (data) {
                $scope.DoorSizeList = data;
                if (data.length === 1) {
                    $scope.Form.DoorSize = data[0].toString();
                    $scope.doorSizeChange();
                    getSuminsured();
                }
            }).error(function (data, status) { });
    };

    $scope.doorSizeChange = function () {
        $scope.Form.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Form.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Form.SumInsure = '';
        $scope.SumInsureList = [];
        $http.get("Data/GetTransmission?carBrand=" + $scope.Form.CarBrand + "&carModel=" + $scope.Form.CarModel + "&carYear=" + $scope.Form.CarYear + "&engineSize=" + $scope.Form.EngineSize + "&doorSize=" + $scope.Form.DoorSize)
            .success(function (data) {
                $scope.TransmissionList = data;
                if (data.length === 1) {
                    $scope.Form.Transmission = data[0];
                    $scope.transmissionChange();
                    getSuminsured();
                }
            }).error(function (data, status) { });
    };

    $scope.transmissionChange = function () {
        $scope.Form.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Form.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Form.SumInsure = '';
        $scope.SumInsureList = [];
        //$http.get("Data/GetFuelType?carBrand=" + $scope.Form.CarBrand + "&carModel=" + $scope.Form.CarModel + "&carYear=" + $scope.Form.CarYear + "&engineSize=" + $scope.Form.EngineSize + "&doorSize=" + $scope.Form.DoorSize + "&transmission=" + $scope.Form.Transmission)
        //    .success(function (data) {
        //        $scope.FuelTypeList = data;
        //        if (data.length === 1) { $scope.Form.FuelType = data[0]; }
        //        getSuminsured();
        //    }).error(function (data, status) { });
        $http({
            method: "post",
            url: "Data/GetFuelType",
            data: { carBrand: $scope.Form.CarBrand, carModel: $scope.Form.CarModel, carYear: $scope.Form.CarYear, engineSize: $scope.Form.EngineSize, doorSize: $scope.Form.DoorSize, transmission: $scope.Form.Transmission }
        }).success(function (data, status) {
            $scope.FuelTypeList = data;
            if (data.length === 1) {
                $scope.Form.FuelType = data[0].FuelType;
                $scope.fuelTypeChange();
            }
            else {
                getSuminsured();
            }
        });
    };

    $scope.fuelTypeChange = function () {
        $scope.Form.CarBody = '';
        $scope.CarBodyList = [];
        if ($scope.Form.FuelType != '') {
            var data = $scope.FuelTypeList.filter(function (el) { return (el.FuelType === $scope.Form.FuelType); });
            if (data.length > 0) {
                var body = data[0].CarType.split(',');
                for (var i = 0; i <= body.length; i++) {
                    switch (body[i]) {
                        case 'เก๋ง':
                            $scope.CarBodyList.push({ code: 'sedan', name: 'รถเก๋ง, กระบะ 4 ประตู' });
                            break;
                        case 'กระบะ':
                            $scope.CarBodyList.push({ code: 'pickup', name: 'กระบะ 2 ประตู' });
                           break;
                        case 'ตู้':
                            $scope.CarBodyList.push({ code: 'van', name: 'รถตู้' });
                            break;
                    }
                   
                }

                if ($scope.CarBodyList.length === 1) {
                    $scope.Form.CarBody = $scope.CarBodyList[0].code;
                }
            }
        }
        // --
        $scope.Form.SumInsure = '';
        $scope.SumInsureList = [];
        getSuminsured();
    };

    $scope.renovTypeChange = function () { getSuminsured(); };

    function getFormData(id) {
        var carBody = '';
        var carBrand = '';
        var carModel = '';
        var carYear = '';
        var sumInsure = '';
        var polType = '';

        $http.get("Data/GetCheckPremData").success(function (data) { $scope.Form = data; }).error(function (data, status) { });
    }

    function getSuminsured() {
        //$scope.SumInsureList = [];
        //if ($scope.Form !== undefined) {
        //    $scope.Form.SumInsure = '';
        //    var polType = $scope.Form.PolTypeList.filter(function (el) { return (el.ItemChecked === true); });

        //    if ($scope.Form.CarBody !== '' && $scope.Form.CarUse !== '' && $scope.Form.CarBrand !== '' && $scope.Form.CarModel !== '' && $scope.Form.CarYear !== ''
        //        && $scope.Form.EngineSize !== '' && $scope.Form.DoorSize !== '' && $scope.Form.Transmission !== '' && $scope.Form.FuelType !== '' && $scope.Form.CarProv !== ''
        //        && polType.length > 0) {
        //        $scope.SumInsureText = 'ค้นหาทุนประกัน';
        //        $http({
        //            method: "post",
        //            url: "Data/GetSumInsuredOfCoverage",
        //            data: { model: $scope.Form }
        //        }).success(function (data, status) {
        //            $scope.SumInsureList = data;
        //            $scope.SumInsureText = 'ทุนประกัน';
        //        });
        //    }
        //}   

    }

    getFormData(1);

    $scope.loadPolTypeEnd = function () {
        try {
            //$timeout(function () {
            $('input[type=checkbox]').icheck({
                checkboxClass: 'icheckbox_square-yellow'
            });
            $('input[type=radio]').icheck({
                radioClass: 'iradio_square-yellow'
            });
            //}, 1);
        }
        catch (e) { }
    };

    $scope.carBodyChang = function (id) {
        //console.log($scope.Form.JobType);
        //if ($scope.Form.JobType === '' || $scope.Form.JobType === null) {
        //    pageService.alertWarning('คุณยังไม่ได้เลือกประเภทประกันภัยรถยนต์');           
        //    $timeout(function () {
        //        $scope.Form.CarBody = '';
        //    }, 500);
        //}
        //else {
        //if ($scope.Form.CarBody === '' || $scope.Form.CarBody === null) { $scope.Form.CarBody = id; }
        //$scope.carBrandChange();
        //}
    };

    $scope.carUseChang = function () {
        $scope.carBrandChange();
    };

    $scope.polTypeChange = function () {
        //var res = $scope.Form.PolTypeList.filter(function (el) { return (el.ItemStatus === false && el.ItemChecked == true); });
        //$scope.sumInsureStatus = true;
        //if (res.length > 0) {
        //    $scope.sumInsureStatus = false;
        //    $scope.Form.FSumInsure = '';
        //    $scope.Form.TSumInsure = '';
        //}
        getSuminsured();
    };

    $scope.formSubmit = function () {
        // --
        if ($scope.Form.JobType === '' || $scope.Form.JobType === null) {
            pageService.alertWarning('คุณยังไม่ได้เลือกประเภทประกันภัยรถยนต์');
        }
        else if ($scope.Form.CarBrand === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกยี่ห้อรถ');
        }
        else if ($scope.Form.CarModel === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกรุ่นรถ');
        }
        else if ($scope.Form.CarProv === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกจังหวัดที่จดทะเบียน');
        }
        else if ($scope.Form.CarYear === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกปีที่จดทะเบียน');
        }
        else if ($scope.Form.EngineSize === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกขนาดเครื่องยนต์');
        }
        else if ($scope.Form.DoorSize === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกจำนวนประตู');
        }
        else if ($scope.Form.Transmission === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกระบบเกียร์');
        }
        else if ($scope.Form.FuelType === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกเชื้อเพลิง');
        }
        else if ($scope.Form.CarBody === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกประเภทรถที่จดทะเบียน');
        }
        //else if ($scope.Form.RenovType !== '1' && $scope.Form.RenovType !== '2') {
        //    pageService.alertWarning('คุณยังไม่ได้เลือกประเภทการซ่อม');
        //}
        else if ($scope.Form.PolTypeList.filter(function (el) { return (el.ItemChecked === true); }).length === 0) {
            pageService.alertWarning('คุณยังไม่ได้เลือกประเภทกรมธรรม์');
        }
        else if (($scope.Form.SaleGroupCode === '800' || $scope.Form.SaleGroupCode === '192') && (!$scope.Form.SaleType || $scope.Form.SaleType === '')) {
            pageService.alertWarning('คุณยังไม่ได้เลือกวิธีการนำเสนอขายกรมธรรม์');
        }
        //else if ($scope.Form.SumInsure === '') {
        //    pageService.alertWarning('คุณยังไม่ได้เลือกทุนประกัน');
        //}
        else {
            $scope.SubmitText = 'กำลังค้นหาเบี้ยประกัน ..';
            var polType = '';
            for (i = 0; i < $scope.Form.PolTypeList.length; i++) {
                if ($scope.Form.PolTypeList[i]['ItemChecked'])
                    polType += (polType !== '' ? '' : '|cp=') + $scope.Form.PolTypeList[i]['ItemID'] + ',';
            }
            // --
            var renovType = '';
            for (i = 0; i < $scope.Form.RenovTypeList.length; i++) {
                if ($scope.Form.RenovTypeList[i]['ItemChecked'])
                    renovType += (renovType !== '' ? '' : '|rt=') + $scope.Form.RenovTypeList[i]['ItemID'] + ',';
            }
            // --
            var param = 'jt=' + $scope.Form.JobType + '|cb=' + $scope.Form.CarBrand + '|cbn=' + $scope.Form.CarBrandName + '|cm=' + $scope.Form.CarModel + '|cmn=' + $scope.Form.CarModelName + '|cbd=' + $scope.Form.CarBody + '|cus=' + $scope.Form.CarUse + '|cpv=' + $scope.Form.CarProv + '|cy=' + $scope.Form.CarYear + '|es=' + $scope.Form.EngineSize +
                '|ds=' + $scope.Form.DoorSize + '|ts=' + $scope.Form.Transmission + '|ft=' + $scope.Form.FuelType + '|si=' + $scope.Form.SumInsure + polType + renovType + ($scope.Form.SaleType ? '|st=' + $scope.Form.SaleType : '');
            $window.location = '../checkcar/#/search/' + param;

        }
    };

    // --
    $scope.BtnLoginText = 'เข้าสู่ระบบ';
    $scope.BtnRegisText = 'สมัครสมาชิก';

    function setLoginForm() {
        $scope.Login = { Email: '', Password: '' };
    };

    function setRegisForm() {
        $scope.Regis = { FullName: '', Email: '', Password: '', ConfPassword: '' };
    };

    $scope.btnGotoRegister = function () {
        setRegisForm();
        $('#modalLogin').modal('hide');
        $('#modalRegis').modal('show');
    };

    $scope.btnBackToLogin = function () {
        setLoginForm();
        $('#modalRegis').modal('hide');
        $('#modalLogin').modal('show');
    };

    $scope.btnLoginSubmit = function () {
        if ($scope.Login.Email === '') {
            pageService.alertWarning("โปรดระบุอีเมล์หรือรหัสผู้ใช้");
        }
        else if ($scope.Form.Password === '') {
            pageService.alertWarning("โปรดระบุรหัสผ่าน");
        }
        else {
            $scope.BtnLoginText = 'กำลังตรวจสอบ';
            $http({
                method: "post",
                url: "CheckCar/BuyInsure_Login",
                data: { username: $scope.Login.Email, password: $scope.Login.Password }
            }).success(function (data, status) {
                $scope.BtnLoginText = 'เข้าสู่ระบบ';
                if (data.Action) {
                    $scope.Form.IsMember = data.Action;
                    $scope.Form.Agent = data.Agent.toString();
                    $scope.Form.Email = data.Email;
                    $scope.Form.Name = data.Name;
                    $scope.isRegister = true;
                    $('#modalLogin').modal('hide');
                    $scope.formSubmit();
                }
                else {
                    if (data.Message === 'err1') {
                        pageService.alertError('รหัสผู้ใช้หรือรหัสผ่านไม่ถูกต้อง');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

    $scope.btnRegisSubmit = function () {
        if ($scope.Regis.FullName === '') {
            pageService.alertWarning("โปรดระบุชื่อ-นามสกุล");
        }
        else if ($scope.Regis.Email === '') {
            pageService.alertWarning("โปรดระบุอีเมล์");
        }
        else if (!pageService.isEmail($scope.Regis.Email)) {
            pageService.alertWarning("โปรดระบุอีเมล์ให้ถูกต้อง");
        }
        else if ($scope.Regis.Password === '') {
            pageService.alertWarning("โปรดระบุรหัสผ่าน");
        }
        else if ($scope.Regis.Password !== $scope.Regis.ConfPassword) {
            pageService.alertWarning("โปรดระบุยืนยันรหัสผ่านให้ถูกต้อง");
        }
        else {
            $scope.BtnRegisText = 'กำลังสมัครสมาชิก';
            $http({
                method: "post",
                url: "CheckCar/BuyInsure_Register",
                data: { fullname: $scope.Regis.FullName, email: $scope.Regis.Email, password: $scope.Regis.Password }
            }).success(function (data, status) {
                $scope.BtnRegisText = 'สมัครสมาชิก';
                if (data.Action) {
                    $scope.Form.IsMember = data.Action;
                    $scope.Form.Agent = data.Agent.toString();
                    $scope.Form.Name = $scope.Regis.FullName;
                    $scope.Form.Email = $scope.Regis.Email;
                    $scope.Login.Email = $scope.Regis.Email;
                    $scope.Login.Password = $scope.Regis.Password;
                    $scope.isRegister = true;
                    $('#modalRegis').modal('hide');
                    //$('#modalLogin').modal('show');
                    //pageService.alertSendSuccess('คุณได้ทำการสมัครสมาชิกและเข้าระบบเรียบร้อยแล้ว');
                    $scope.formSubmit();
                }
                else {
                    if (data.Message === 'err1') {
                        pageService.alertError('มีอีเมล์นี้เป็นสมาชิกอยู่ในระบบแล้ว กรุณาตรวจสอบใหม่อีกครั้ง');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

    setLoginForm();
    setRegisForm();

});

app.controller('CheckCarSearch', function ($scope, $http, $q, $window, $timeout, $routeParams, $anchorScroll, pageService, filterService) {
    $anchorScroll();
    $scope.SumInsureText = 'ทุนประกัน';
    var carBrand = '';
    var carModel = '';
    $scope.sumInsureStatus = true;
    $scope.CompareNum = '0';
    $scope.Filter = filterService.getData();
    $scope.RowNo = [];
    $scope.DataGroups = [];
    $scope.quotationForm = {};
    $scope.CarBodyList = [];

    var searchDebouncePromise = null;
    var searchHttpCanceler = null;
    var searchRequestId = 0;
    var sumInsureDebouncePromise = null;
    var sumInsureHttpCanceler = null;
    var sumInsureRequestId = 0;
    var SEARCH_DEBOUNCE_MS = 400;

    $scope.isNumber = function (val) {
        return !isNaN(parseFloat(val.replace(',', '')));
    };

    $scope.loadPolTypeEnd = function () {
        try {
            $('input[type=checkbox]').icheck({
                checkboxClass: 'icheckbox_square-yellow'
            });
            $('input[type=radio]').icheck({
                radioClass: 'iradio_square-yellow'
            });
        }
        catch (e) { }
    };
    
    $scope.getSearcData = function () {
        if (searchDebouncePromise) {
            $timeout.cancel(searchDebouncePromise);
            searchDebouncePromise = null;
        }

        searchDebouncePromise = $timeout(function () {
            searchDebouncePromise = null;

            if (!($scope.Filter.CarBody !== '' && $scope.Filter.CarUse !== '' && $scope.Filter.CarBrand !== '' && $scope.Filter.CarModel !== '' && $scope.Filter.CarYear !== '' && $scope.Filter.EngineSize !== ''
                && $scope.Filter.DoorSize !== '' && $scope.Filter.Transmission !== '' && $scope.Filter.FuelType !== '' && $scope.Filter.CarProv !== ''
                && $scope.Filter.PolTypeList.filter(function (el) { return (el.ItemChecked === true); }).length > 0)) {
                return;
            }

            if (searchHttpCanceler) {
                searchHttpCanceler.resolve('cancelled');
            }
            searchHttpCanceler = $q.defer();
            searchRequestId += 1;
            var reqId = searchRequestId;

            $scope.DataList = [];
            $scope.DataGroups = [];
            $scope.Loading = true;
            $http({
                method: "post",
                url: "../CheckCar/Search_GetData",
                data: { model: $scope.Filter },
                timeout: searchHttpCanceler.promise
            }).success(function (res) {
                if (reqId !== searchRequestId) {
                    return;
                }
                if (pageService.checkInSession(res)) {
                    $scope.DataList = res.Data || [];
                    $scope.DataGroups = res.DataGroups || [];
                    $scope.RowNo = [];

                    var row = 1;
                    var count = 1;
                    angular.forEach($scope.DataList, function (item) {
                        item.No = row;
                        item.IsCompare = false;
                        if ($scope.RowNo.indexOf(row) === -1) {
                            $scope.RowNo.push(row);
                        }
                        if (count === 3) {
                            count = 1;
                            row++;
                        }
                        else {
                            count++;
                        }
                    });

                    $scope.RateGroupName = res.RateGroupName;
                    $scope.Loading = false;
                }
            }).error(function (data, status) {
                if (reqId !== searchRequestId) {
                    return;
                }
                if (status === 0 || status === -1) {
                    return;
                }
                $scope.Loading = false;
            });
        }, SEARCH_DEBOUNCE_MS);
    };
    
    function setParamsVal() {
        try {
            var splitkey = $routeParams.key.split("|");
            for (i = 0; i < splitkey.length; i++) {
                var splitSearch = splitkey[i].split("=");
                switch (splitSearch[0]) {
                    case 'jt': $scope.Form.JobType = splitSearch[1]; break;
                    case 'cbd': $scope.Form.CarBody = splitSearch[1]; break;
                    case 'cus': $scope.Form.CarUse = splitSearch[1]; break;
                    case 'cb': $scope.Form.CarBrand = splitSearch[1]; break;
                    case 'cbn': $scope.Form.CarBrandName = splitSearch[1]; break;
                    case 'cm': $scope.Form.CarModel = splitSearch[1]; break;
                    case 'cmn': $scope.Form.CarModelName = splitSearch[1]; break;
                    case 'cpv': $scope.Form.CarProv = splitSearch[1]; break;
                    case 'cy': $scope.Form.CarYear = splitSearch[1]; break;
                    case 'es': $scope.Form.EngineSize = splitSearch[1]; break;
                    case 'ds': $scope.Form.DoorSize = splitSearch[1]; break;
                    case 'ts': $scope.Form.Transmission = splitSearch[1]; break;
                    case 'ft': $scope.Form.FuelType = splitSearch[1]; break;
                    case 'si': $scope.Form.SumInsure = splitSearch[1]; break;
                    case 'st': $scope.Form.SaleType = splitSearch[1]; break;
                    case 'cp':
                        var splitVal1 = splitSearch[1].split(",");
                        for (m = 0; m < $scope.Form.PolTypeList.length; m++) {
                            for (s = 0; s < splitVal1.length; s++) {
                                if ($scope.Form.PolTypeList[m].ItemID.toString() === splitVal1[s].toString())
                                    $scope.Form.PolTypeList[m].ItemChecked = true;
                            }
                        }
                        break;
                    case 'rt':
                        var splitVal3 = splitSearch[1].split(",");
                        for (m = 0; m < $scope.Form.RenovTypeList.length; m++) {
                            for (s = 0; s < splitVal3.length; s++) {
                                if ($scope.Form.RenovTypeList[m].ItemID.toString() === splitVal3[s].toString())
                                    $scope.Form.RenovTypeList[m].ItemChecked = true;
                            }
                        }
                        break;
                }
            }
        }
        catch (e) { }
    }

    $scope.jobTypeChange = function (id) {
        $scope.DataList = [];
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];

        $scope.Filter.JobType = id;
        // --
        for (var i = 0; i < $scope.Form.PolTypeList.length; i++) {
            $scope.Form.PolTypeList[i].ItemChecked = false;
        }

        //if ($scope.Filter.JobType === '' || $scope.Filter.JobType === null) {
        //    $scope.Filter.JobType = id;
        //}
        //// --
        //for (var i = 0; i < $scope.Filter.PolTypeList.length; i++) {
        //    if (id === '2') {
        //        var code = $scope.Filter.PolTypeList[i].ItemID;
        //        if (code === '3_KMTP5' || code === '3_TPSAVE') {
        //            $scope.Filter.PolTypeList[i].ItemChecked = false;
        //        }
        //    }
        //}
        // --
        getSuminsured();
    };

    //$scope.carBodyChang = function () {
    //    $scope.carBrandChange();
    //};

    $scope.polTypeChange = function () {
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        //getCarModel();
        getSuminsured();
        $scope.getSearcData();
    };

    $http.get("../Data/GetCheckPremData")
        .success(function (data) {
            $scope.Form = angular.copy(data);
            setParamsVal();
            $scope.Filter = $scope.Form;
            getCarModel();
            getCarYear();
            getEngineSize();
            getDoorSize();
            getTransmission();
            getFuelType();
            getSuminsured();
        }).error(function (data, status) { });


    $scope.btnViewClick = function (id) {
        $scope.DetailList = [];
        $('#modalView').modal('show');
        $http.get("../CheckCar/Search_GetDetail?packid=" + id)
            .success(function (data) {
                $scope.DetailList = data;
                $scope.DTInsureName = $scope.DetailList[0].InsureName;
            }).error(function (data, status) { });
    };

    $scope.chbCompareChange = function () {
        //$scope.CompareNum = $('input[class*=chb-compare]:checked').length;
        //if ($scope.CompareNum === 100)
        //    $('input[class*=chb-compare]:not(:checked)').attr("disabled", true);
        //else
        //    $('input[class*=chb-compare]:not(:checked)').removeAttr("disabled");
    };

    $scope.btnCompareClick = function () {
        var compare = '';
        var coverage = '';
        for (i = 0; i < $scope.DataList.length; i++) {
            if ($scope.DataList[i].IsCompare === true) {
                if (compare !== '') { compare += ','; }
                compare += $scope.DataList[i].PackageKey;
            }
        }
        // --
        if (compare !== '') {
            filterService.setData($scope.Filter);
            //$window.location.href = '#/compare/' + $scope.Filter.JobType + '/' + $scope.Filter.CarBrand + '/' + $scope.Filter.CarModel + '/' + $scope.Filter.CarYear + '/' + $scope.Filter.EngineSize + '/' + compare + '/' + $routeParams.key;

            var polType = '';
            for (i = 0; i < $scope.Form.PolTypeList.length; i++) {
                if ($scope.Form.PolTypeList[i]['ItemChecked'])
                    polType += (polType !== '' ? '' : '|cp=') + $scope.Form.PolTypeList[i]['ItemID'] + ',';
            }
            // --
            var renovType = '';
            for (i = 0; i < $scope.Form.RenovTypeList.length; i++) {
                if ($scope.Form.RenovTypeList[i]['ItemChecked'])
                    renovType += (renovType !== '' ? '' : '|rt=') + $scope.Form.RenovTypeList[i]['ItemID'] + ',';
            }

            var param = 'jt=' + $scope.Filter.JobType + '|cb=' + $scope.Filter.CarBrand + '|cbn=' + $scope.Filter.CarBrandName + '|cm=' + $scope.Filter.CarModel + '|cmn=' + $scope.Filter.CarModelName + '|cbd=' + $scope.Filter.CarBody + '|cus=' + $scope.Filter.CarUse + '|cpv=' + $scope.Filter.CarProv + '|cy=' + $scope.Filter.CarYear + '|es=' + $scope.Filter.EngineSize +
                '|ds=' + $scope.Filter.DoorSize + '|ts=' + $scope.Filter.Transmission + '|ft=' + $scope.Filter.FuelType + '|si=' + $scope.Filter.SumInsure + polType + renovType + ($scope.Filter.SaleType ? '|st=' + $scope.Filter.SaleType : '');
            $window.location.href = '#/compare/' + param + '/' + compare;
            
        }
        else {
            pageService.alertWarning("คุณยังไม่ได้เลือกรายการที่จะเปรียบเทียบ");
        }
    };

    $scope.btnFilterClick = function () {
        $('#modalFilter').modal('show');
    };

    $scope.btnBuyClick = function (id) {
        filterService.setData($scope.Filter);
        $window.location.href = '#/buy-insure/' + $scope.Filter.JobType + '/' + $scope.Filter.CarBrand + '/' + $scope.Filter.CarModel + '/' + $scope.Filter.CarYear + '/' + $scope.Filter.EngineSize + '/' + id;
    };

    $scope.quotationFormSubmit = function (code) {
        var actionUrl = '../Reports/Quotation.aspx?cb=' + $scope.Filter.CarBrand + '&cbn=' + $scope.Filter.CarBrandName + '&cm=' + $scope.Filter.CarModel + '&cmn=' + $scope.Filter.CarModelName + '&cy=' + $scope.Filter.CarYear + '&es=' + $scope.Filter.EngineSize + '&cpv=' + $scope.Filter.CarProv + '&ds=' + $scope.Filter.DoorSize + '&ts=' + $scope.Filter.Transmission + '&ft=' + $scope.Filter.FuelType + '&cp=' + $routeParams.key + '&qn=';
        document.getElementById('quotationForm_' + code).action = actionUrl;
    };

    //$scope.btnQuotationClick = function (id) {
    //    var carBrandName = $scope.CarBrandList.filter(function (el) { return el.CarBrandID == $scope.Filter.CarBrand; })[0].CarBrandName;
    //    var carModelName = $scope.CarModelList.filter(function (el) { return el.CarModelID == $scope.Filter.CarModel; })[0].CarModelName;

    //    $window.open('../Reports/Quotation.aspx?cb=' + $scope.Filter.CarBrand + '&cbn=' + carBrandName + '&cm=' + $scope.Filter.CarModel + '&cmn=' + carModelName + '&cy=' + $scope.Filter.CarYear + '&es=' + $scope.Filter.EngineSize + '&cpv=' + $scope.Filter.CarProv + '&ds=' + $scope.Filter.DoorSize + '&ts=' + $scope.Filter.Transmission + '&ft=' + $scope.Filter.FuelType + '&cp=' + id + '&qn=');
    //};

    // -----------------------------------

    function getCarModel() {
        $http.get("../Data/GetCarModel?carBody=" + $scope.Filter.CarBody + "&carUse=" + $scope.Filter.CarUse + "&carBrand=" + $scope.Filter.CarBrand)
            .success(function (data) {
                $scope.CarModelList = data;
                if (data.length === 1) {
                    $scope.Filter.CarModel = data[0].CarModelID;
                    $scope.carModelChange();
                }
                else {
                    //$scope.getSearcData();
                }
            }).error(function (data, status) { });
    }

    $scope.carImageChange = function (name) {
        switch (name) {
            case 'toyota':
                $scope.Filter.CarBrand = 'TOYO';
                break;
            case 'honda':
                $scope.Filter.CarBrand = 'HOND';
                break;
            case 'nissan':
                $scope.Filter.CarBrand = 'NISS';
                break;
            case 'mitsubishi':
                $scope.Filter.CarBrand = 'MITS';
                break;
            case 'mazda':
                $scope.Filter.CarBrand = 'MAZD';
                break;
            case 'ford':
                $scope.Filter.CarBrand = 'FORD';
                break;
            case 'isuzu':
                $scope.Filter.CarBrand = 'ISUZ';
                break;  

        }
        $scope.carBrandChange();
    };

    $http.get("../Data/GetCarBrand").success(function (res) { $scope.CarBrandList = res; });
    $http.get("../Data/GetCarProvince").success(function (res) { $scope.CarProvinceList = res; });

    $scope.carBrandChange = function () {
        for (i = 0; i <= $scope.CarBrandList.length; i++) {
            if ($scope.CarBrandList[i].CarBrandID === $scope.Form.CarBrand) {
                $scope.Filter.CarBrandName = $scope.CarBrandList[i].CarBrandName;
                break;
            }
        }
        // --
        $scope.Filter.CarModel = '';
        $scope.Filter.CarModelName = '';
        $scope.Filter.CarYear = '';
        $scope.CarYearList = [];
        $scope.Filter.EngineSize = '';
        $scope.EngineSizeList = [];
        $scope.Filter.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Filter.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Filter.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Filter.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        getCarModel();
        getSuminsured();
    };

    $scope.carModelChange = function () {
        $scope.Filter.CarYear = '';
        $scope.CarYearList = [];
        $scope.Filter.EngineSize = '';
        $scope.EngineSizeList = [];
        $scope.Filter.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Filter.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Filter.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Filter.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        getCarYear().then(function (val) {
            if ($scope.CarYearList.length === 1) {
                $scope.Filter.CarYear = $scope.CarYearList[0].toString();
                $scope.carYearChange();
            }
            else {
                $scope.getSearcData();
            }
        });
        // --
        for (i = 0; i <= $scope.CarModelList.length; i++) {
            if ($scope.CarModelList[i].CarModelID === $scope.Form.CarModel) {
                $scope.Filter.CarModelName = $scope.CarModelList[i].CarModelName;
                break;
            }
        }
        // --
        getSuminsured();
    };

    function getCarYear() {
        var deferred = $q.defer();
        $http.get("../Data/GetCarYear?carBrand=" + $scope.Filter.CarBrand + "&carModel=" + $scope.Filter.CarModel)
            .success(function (data) {
                 $scope.CarYearList = data;
                //$scope.CarYearList = data.filter(function (el) { return el != 2025; });
                deferred.resolve(true);
            }).error(function (data, status) { });
        return deferred.promise;
    }


    $scope.carYearChange = function () {
        $scope.Filter.EngineSize = '';
        $scope.EngineSizeList = [];
        $scope.Filter.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Filter.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Filter.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Filter.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        
        getEngineSize().then(function (val) {
            if ($scope.EngineSizeList.length === 1) {
                $scope.Filter.EngineSize = $scope.EngineSizeList[0].toString();
                $scope.engineSizeChange();
            }
            else {
                $scope.getSearcData();
                getSuminsured();
            }
        });
    };

    function getEngineSize() {
        var deferred = $q.defer();
        $http.get("../Data/GetEngineSize?carBrand=" + $scope.Filter.CarBrand + "&carModel=" + $scope.Filter.CarModel + "&carYear=" + $scope.Filter.CarYear)
            .success(function (data) {
                $scope.EngineSizeList = data;
                deferred.resolve(true);
            }).error(function (data, status) { });
        return deferred.promise;
    }


    $scope.engineSizeChange = function () {
        $scope.Filter.DoorSize = '';
        $scope.DoorSizeList = [];
        $scope.Filter.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Filter.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Filter.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        getDoorSize().then(function (val) {
            if ($scope.DoorSizeList.length === 1) {
                $scope.Filter.DoorSize = $scope.DoorSizeList[0].toString();
                $scope.doorSizeChange();
            }
            else {
                $scope.getSearcData();
                getSuminsured();
            }
        });
    };

    function getDoorSize() {
        var deferred = $q.defer();
        $http.get("../Data/GetDoorSize?carBrand=" + $scope.Filter.CarBrand + "&carModel=" + $scope.Filter.CarModel + "&carYear=" + $scope.Filter.CarYear + "&engineSize=" + $scope.Filter.EngineSize)
            .success(function (data) {
                $scope.DoorSizeList = data;
                deferred.resolve(true);
            }).error(function (data, status) { });
        return deferred.promise;
    }

    $scope.doorSizeChange = function () {
        $scope.Filter.Transmission = '';
        $scope.TransmissionList = [];
        $scope.Filter.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Filter.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        getTransmission().then(function (val) {
            if ($scope.TransmissionList.length === 1) {
                $scope.Filter.Transmission = $scope.TransmissionList[0].toString();
                $scope.transmissionChange();
            }
            else {
                $scope.getSearcData();
                getSuminsured();
            }
        });
    };

    function getTransmission() {
        var deferred = $q.defer();
        $http.get("../Data/GetTransmission?carBrand=" + $scope.Filter.CarBrand + "&carModel=" + $scope.Filter.CarModel + "&carYear=" + $scope.Filter.CarYear + "&engineSize=" + $scope.Filter.EngineSize + "&doorSize=" + $scope.Filter.DoorSize)
            .success(function (data) {
                $scope.TransmissionList = data;
                deferred.resolve(true);
            }).error(function (data, status) { });
        return deferred.promise;
    }

    $scope.transmissionChange = function () {
        $scope.Filter.FuelType = '';
        $scope.FuelTypeList = [];
        $scope.Filter.CarBody = '';
        $scope.CarBodyList = [];
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        $http({
            method: "post",
            url: "../Data/GetFuelType",
            data: { carBrand: $scope.Filter.CarBrand, carModel: $scope.Filter.CarModel, carYear: $scope.Filter.CarYear, engineSize: $scope.Filter.EngineSize, doorSize: $scope.Filter.DoorSize, transmission: $scope.Filter.Transmission }
        }).success(function (data, status) {
            $scope.FuelTypeList = data;
            if (data.length === 1) {
                $scope.Filter.FuelType = data[0].FuelType;
                $scope.fuelTypeChange();
            }
            else {
                $scope.getSearcData();
                getSuminsured();
            }
        });
        //getFuelType().then(function (val) {
        //    console.log($scope.FuelTypeList);
        //    if ($scope.FuelTypeList.length === 1) {
        //        $scope.Filter.FuelType = $scope.FuelTypeList[0].FuelType.toString();
        //    }
        //    //else {
        //    $scope.getSearcData();
        //    //}
        //});
        //getSuminsured();
    };

    $scope.fuelTypeChange = function () {
        //$scope.Filter.CarBody = '';
        $scope.CarBodyList = [];
        if ($scope.Filter.FuelType != '') {
            var data = $scope.FuelTypeList.filter(function (el) { return (el.FuelType === $scope.Filter.FuelType); });
            if (data.length > 0) {
                var body = data[0].CarType.split(',');
                for (var i = 0; i <= body.length; i++) {
                    switch (body[i]) {
                        case 'เก๋ง':
                            $scope.CarBodyList.push({ code: 'sedan', name: 'รถเก๋ง, กระบะ 4 ประตู' });
                            break;
                        case 'กระบะ':
                            $scope.CarBodyList.push({ code: 'pickup', name: 'กระบะ 2 ประตู' });
                            break;
                        case 'ตู้':
                            $scope.CarBodyList.push({ code: 'van', name: 'รถตู้' });
                            break;
                    }
                }

                if ($scope.CarBodyList.length === 1) {
                    $scope.Filter.CarBody = $scope.CarBodyList[0].code;
                }
            }
        }
        // --
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        getSuminsured();
        $scope.getSearcData();
    };

    $scope.renovTypeChange = function () {
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        $scope.getSearcData();
        getSuminsured();
    };

    $scope.carProvChange = function () {
        $scope.Filter.SumInsure = '';
        $scope.SumInsureList = [];
        getSuminsured();
        $scope.getSearcData();
    };

    function getFuelType() {
        var deferred = $q.defer();
        //$http.get("../Data/GetFuelType?carBrand=" + $scope.Filter.CarBrand + "&carModel=" + $scope.Filter.CarModel + "&carYear=" + $scope.Filter.CarYear + "&engineSize=" + $scope.Filter.EngineSize + "&doorSize=" + $scope.Filter.DoorSize + "&transmission=" + $scope.Filter.Transmission)
        //    .success(function (data) {
        //        $scope.FuelTypeList = data;
        //        deferred.resolve(true);
        //    }).error(function (data, status) { });
        $http({
            method: "post",
            url: "../Data/GetFuelType",
            data: { carBrand: $scope.Filter.CarBrand, carModel: $scope.Filter.CarModel, carYear: $scope.Filter.CarYear, engineSize: $scope.Filter.EngineSize, doorSize: $scope.Filter.DoorSize, transmission: $scope.Filter.Transmission }
        }).success(function (data, status) {
            $scope.FuelTypeList = data;
            $scope.fuelTypeChange();
            //if (data.length === 1) { $scope.Form.FuelType = data[0].FuelType; }
            deferred.resolve(true);
        });
        return deferred.promise;
    }

    function getSuminsured() {
        if ($scope.Filter === undefined) {
            return;
        }

        if (sumInsureDebouncePromise) {
            $timeout.cancel(sumInsureDebouncePromise);
            sumInsureDebouncePromise = null;
        }

        sumInsureDebouncePromise = $timeout(function () {
            sumInsureDebouncePromise = null;

            var polType = $scope.Filter.PolTypeList.filter(function (el) { return (el.ItemChecked === true); });

            if (!($scope.Filter.JobType !== '' && $scope.Filter.CarBody !== '' && $scope.Filter.CarUse !== '' && $scope.Filter.CarBrand !== '' && $scope.Filter.CarModel !== '' && $scope.Filter.CarYear !== ''
                && $scope.Filter.EngineSize !== '' && $scope.Filter.DoorSize !== '' && $scope.Filter.Transmission !== '' && $scope.Filter.FuelType !== '' && $scope.Filter.CarProv !== ''
                && polType.length > 0)) {
                return;
            }

            if (sumInsureHttpCanceler) {
                sumInsureHttpCanceler.resolve('cancelled');
            }
            sumInsureHttpCanceler = $q.defer();
            sumInsureRequestId += 1;
            var reqId = sumInsureRequestId;

            $scope.SumInsureText = 'ค้นหาทุนประกัน';
            $http({
                method: "post",
                url: "../Data/GetSumInsuredOfCoverage",
                data: { model: $scope.Filter },
                timeout: sumInsureHttpCanceler.promise
            }).success(function (data, status) {
                if (reqId !== sumInsureRequestId) {
                    return;
                }
                $scope.SumInsureList = data;
                $scope.SumInsureText = 'ทุนประกัน';
            }).error(function (data, status) {
                if (reqId !== sumInsureRequestId) {
                    return;
                }
                if (status === 0 || status === -1) {
                    return;
                }
                $scope.SumInsureText = 'ทุนประกัน';
            });
        }, SEARCH_DEBOUNCE_MS);
    }

});

app.controller('CheckCarCompare', function ($scope, $http, $window, $timeout, $routeParams, $anchorScroll, pageService, filterService) {
    $anchorScroll();
    $scope.Filter = filterService.getData();
    $scope.QuotationNo = $routeParams.quotationNo;
    $scope.RateGroupName = "";
    $scope.showSpecial = false;
    $scope.Loading = true;
    $scope.DataList = [];
    $scope.quotationForm = { coverage: '' };

    $scope.btnBackClick = function () {
        var polType = '';
        for (i = 0; i < $scope.Filter.PolTypeList.length; i++) {
            if ($scope.Filter.PolTypeList[i]['ItemChecked'])
                polType += (polType !== '' ? ',' : '|cp=') + $scope.Filter.PolTypeList[i]['ItemID'];
        }
        var renovType = '';
        for (i = 0; i < $scope.Filter.RenovTypeList.length; i++) {
            if ($scope.Filter.RenovTypeList[i]['ItemChecked'])
                renovType += (renovType !== '' ? ',' : '|rt=') + $scope.Filter.RenovTypeList[i]['ItemID'];
        }
        // --
        var param = 'jt=' + $scope.Filter.JobType + '|cb=' + $scope.Filter.CarBrand + '|cbn=' + $scope.Filter.CarBrandName + '|cm=' + $scope.Filter.CarModel + '|cmn=' + $scope.Filter.CarModelName + '|cbd=' + $scope.Filter.CarBody + '|cus=' + $scope.Filter.CarUse + '|cpv=' + $scope.Filter.CarProv + '|cy=' + $scope.Filter.CarYear + '|es=' + $scope.Filter.EngineSize +
            '|ds=' + $scope.Filter.DoorSize + '|ts=' + $scope.Filter.Transmission + '|ft=' + $scope.Filter.FuelType + '|rt=' + $scope.Filter.RenovType + '|si=' + $scope.Filter.SumInsure + polType + renovType + ($scope.Filter.SaleType ? '|st=' + $scope.Filter.SaleType : '');
        //$window.location = '../checkcar/#/search/' + param;
        $window.location.href = '#/search/' + param;
    };

    $scope.isNumber = function (val) {
        return !isNaN(parseFloat(val.replace(',', '')));
    };

    function setParamsVal() {
        try {
            var splitkey = $routeParams.search.split("|");
            for (i = 0; i < splitkey.length; i++) {
                var splitSearch = splitkey[i].split("=");
                switch (splitSearch[0]) {
                    case 'jt': $scope.Filter.JobType = splitSearch[1]; break;
                    case 'cbd': $scope.Filter.CarBody = splitSearch[1]; break;
                    case 'cus': $scope.Filter.CarUse = splitSearch[1]; break;
                    case 'cb': $scope.Filter.CarBrand = splitSearch[1]; break;
                    case 'cbn': $scope.Filter.CarBrandName = splitSearch[1]; break;
                    case 'cm': $scope.Filter.CarModel = splitSearch[1]; break;
                    case 'cmn': $scope.Filter.CarModelName = splitSearch[1]; break;
                    case 'cpv': $scope.Filter.CarProv = splitSearch[1]; break;
                    case 'cy': $scope.Filter.CarYear = splitSearch[1]; break;
                    case 'es': $scope.Filter.EngineSize = splitSearch[1]; break;
                    case 'ds': $scope.Filter.DoorSize = splitSearch[1]; break;
                    case 'ts': $scope.Filter.Transmission = splitSearch[1]; break;
                    case 'ft': $scope.Filter.FuelType = splitSearch[1]; break;
                    case 'si': $scope.Filter.SumInsure = splitSearch[1]; break;
                    case 'st': $scope.Filter.SaleType = splitSearch[1]; break;
                    case 'cp':
                        var splitVal1 = splitSearch[1].split(",");
                        for (m = 0; m < $scope.Filter.PolTypeList.length; m++) {
                            for (s = 0; s < splitVal1.length; s++) {
                                if ($scope.Filter.PolTypeList[m].ItemID.toString() === splitVal1[s].toString())
                                    $scope.Filter.PolTypeList[m].ItemChecked = true;
                            }
                        }
                        break;
                    case 'rt':
                        var splitVal3 = splitSearch[1].split(",");
                        for (m = 0; m < $scope.Filter.RenovTypeList.length; m++) {
                            for (s = 0; s < splitVal3.length; s++) {
                                if ($scope.Filter.RenovTypeList[m].ItemID.toString() === splitVal3[s].toString())
                                    $scope.Filter.RenovTypeList[m].ItemChecked = true;
                            }
                        }
                        break;
                }
            }
        }
        catch (e) { }
    }

    function getSearcData() {
        $http({
            method: "post",
            url: "../CheckCar/Search_GetData",
            data: { model: $scope.Filter }
        }).success(function (res) {
            if (pageService.checkInSession(res)) {
                $scope.RowNo = [1];
                var row = 1;
                var count = 1;
                for (i = 0; i < res.Data.length; i++) {
                    res.Data[i].No = row;
                    res.Data[i].IsCompare = true;
                    if (count === 3) { count = 1; row++; $scope.RowNo.push(row) }
                    else { count++; }
                }
                $scope.RateGroupName = res.RateGroupName;

                var splitData = $routeParams.key.split(",");
                for (var i = 0; i <= splitData.length; i++) {
                    if (splitData[i] != '' && splitData[i] != undefined) {
                        $scope.DataList.push(res.Data.filter(em => { return em.PackageKey == splitData[i]; })[0]);
                    }
                }

                $scope.Loading = false;
            }
        }).error(function (data, status) {
            //pageService.alertError(status);
        });
    }

    function getQuotationData() {
        $http.get("../CheckCar/Compare_GetQuotation?id=" + $routeParams.quotationNo)
            .success(function (res) {
                if (pageService.checkInSession(res)) {
                    $scope.DataList = res.Data;
                    $scope.RateGroupName = res.RateGroupName;
                    $scope.Filter = {
                        CarBrand: res.Data[0].CarBrand,
                        CarBrandName: res.Data[0].CarBrandName,
                        CarModel: res.Data[0].CarModel,
                        CarModelName: res.Data[0].CarModelName,
                        CarYear: res.Data[0].CarYear,
                        EngineSize: res.Data[0].EngineSize,
                        JobType: res.Data[0].JobType
                    };

                //$scope.RowNo = [1];
                //var row = 1;
                //var count = 1;
                //for (i = 0; i < res.Data.length; i++) {
                //    res.Data[i].No = row;
                //    res.Data[i].IsCompare = true;
                //    if (count === 3) { count = 1; row++; $scope.RowNo.push(row) }
                //    else { count++; }
                //}
                //$scope.RateGroupName = res.RateGroupName;

                //var splitData = $routeParams.key.split(",");
                //for (var i = 0; i <= splitData.length; i++) {
                //    if (splitData[i] != '' && splitData[i] != undefined) {
                //        $scope.DataList.push(res.Data.filter(em => { return em.PackageKey == splitData[i]; })[0]);
                //    }
                //}

                $scope.Loading = false;
            }
        }).error(function (data, status) {
            //pageService.alertError(status);
        });
    }

    if ($routeParams.quotationNo !== undefined) {
        getQuotationData();
        //$http.get("../CheckCar/Compare_GetQuotation?id=" + $routeParams.quotationNo)
        //    .success(function (res) {
        //        if (pageService.checkInSession(res)) {
        //            $scope.DataList = res.Data;
        //            $scope.RateGroupName = res.RateGroupName;
        //            //$scope.showSpecial = res.Data.filter(function (el) { return el.CampaignCode === '2PCARE'; }).length > 0;
        //        }
        //    }).error(function (data, status) { });
    }
    else {

        $http.get("../Data/GetCheckPremData")
            .success(function (res) {
                $scope.Filter = res
                setParamsVal();
                getSearcData();
            });


        //$http({
        //        method: "post",
        //        url: "../CheckCar/Compare_GetData",
        //        data: {
        //            compare: $routeParams.key,
        //            sumInsure: $scope.Filter.SumInsure,
        //            model: {
        //                    ClassNo: '0',
        //                    ClassId: '',
        //                    CampaignCode: '',
        //                    VehicleKey: '',
        //                    MakeCode: $scope.Filter.CarBrand,
        //                    Family: $scope.Filter.CarModel,
        //                    YearGroupId: $scope.Filter.CarYear,
        //                    EngineSize: $scope.Filter.EngineSize,
        //                    DoorNum: $scope.Filter.DoorSize,
        //                    Transmission: $scope.Filter.Transmission,
        //                    FuelType: $scope.Filter.FuelType,
        //                    PrvId: $scope.Filter.CarProv,
        //                    VehCode: $scope.Filter.CarBody + '|' + $scope.Filter.CarUse,
        //                    Wrkshop: $scope.Filter.RenovType,
        //                    DvrAge1: "0",
        //                    DvrAge2: "0",
        //                    Deduct: "0",
        //                    Fund:"-1",
        //                    Camera:"N",
        //                    Note:$scope.Filter.JobType == "2" ? "K-CAR" : "Non K-CAR"
        //            }
        //        }
        //    })
        //    .success(function (res) {
        //        if (pageService.checkInSession(res)) {
        //            $scope.DataList = res.Data;
        //            $scope.RateGroupName = res.RateGroupName;
        //            $scope.showSpecial = res.Data.filter(function (el) { return el.CampaignCode === '2PCARE'; }).length > 0;
        //        }
        //    }).error(function (data, status) { });
    }

    $scope.btnViewClick = function (id) {
        $scope.DetailList = [];
        $('#modalView').modal('show');
        $http.get("../CheckCar/Search_GetDetail?packid=" + id)
            .success(function (data) {
                $scope.DetailList = data;
                $scope.DTInsureName = $scope.DetailList[0].InsureName;
            }).error(function (data, status) { });
    };
    
    $scope.btnBuyClick = function (id) {
        if ($scope.QuotationNo !== undefined) {
            $window.location.href = '#/buy-insure/' + $scope.Filter.JobType + '/' + $scope.Filter.CarBrand + '/' + $scope.Filter.CarModel + '/' + $scope.Filter.CarYear + '/' + $scope.Filter.EngineSize + '/' + id + '/' + $scope.QuotationNo;
        }
        else {
            $window.location.href = '#/buy-insure/' + $scope.Filter.JobType + '/' + $scope.Filter.CarBrand + '/' + $scope.Filter.CarModel + '/' + $scope.Filter.CarYear + '/' + $scope.Filter.EngineSize + '/' + id;
        }
    };

    $scope.btnQuotationClick = function () {
        $scope.quotationFormSubmit();
        //$window.open('../Reports/Quotation.aspx?cb=' + $scope.Filter.CarBrand + '&cbn=' + $scope.Filter.CarBrandName + '&cm=' + $scope.Filter.CarModel + '&cmn=' + $scope.Filter.CarModelName + '&cy=' + $scope.Filter.CarYear + '&es=' + $scope.Filter.EngineSize + '&cpv=' + $scope.Filter.CarProv + '&ds=' + $scope.Filter.DoorSize + '&ts=' + $scope.Filter.Transmission + '&ft=' + $scope.Filter.FuelType + '&cp=' + $routeParams.key + '&qn=');
    };

    $scope.quotationFormSubmit = function () {
       var actionUrl = '../Reports/Quotation.aspx?cb=' + $scope.Filter.CarBrand + '&cbn=' + $scope.Filter.CarBrandName + '&cm=' + $scope.Filter.CarModel + '&cmn=' + $scope.Filter.CarModelName + '&cy=' + $scope.Filter.CarYear + '&es=' + $scope.Filter.EngineSize + '&cpv=' + $scope.Filter.CarProv + '&ds=' + $scope.Filter.DoorSize + '&ts=' + $scope.Filter.Transmission + '&ft=' + $scope.Filter.FuelType + '&cp=' + $routeParams.key + '&qn=';
        document.getElementById('quotationForm').action = actionUrl;
        // --
        var coverage = [];
        for (var i = 0; i < $scope.DataList.length; i++) {
            coverage.push($scope.DataList[i].BuyKey);
        }
        // --
        document.getElementById('quotationForm_coverage').value = coverage.join(', ');
        //$scope.quotationForm.coverage = coverage.join(', ');
    };

});

app.controller('BuyInsure', function ($scope, $http, $q, $window, $routeParams, $anchorScroll, $timeout, filterService, pageService, SweetAlert) {
    $anchorScroll();
    $scope.JobType = '';
    $scope.TextBuy = $routeParams.jobType === '2' ? 'สร้างใบข้อเสนอสินเชื่อรถยนต์' : 'สร้างใบคำขอเพื่อชำระเงิน!';
    $scope.TextBuyAction = $scope.TextBuy;
    $scope.BtnLoginText = 'เข้าสู่ระบบ';
    $scope.BtnRegisText = 'สมัครสมาชิก';
    $scope.QuotationNo = $routeParams.quotationNo;
    $scope.InsuredTitleType = '1';
    $scope.BtnSaveHide = false;
    $scope.CarBrandName = $routeParams.CarBrand;
    $scope.CarModelName = $routeParams.CarModel;
    $scope.CarYear = $routeParams.CarYear;
    $scope.UploadKey = $('#hdUploadKey').val();
    $scope.FileAttach = [];
    $scope.BenefitList = [];
    $scope.IsRegisteredProvLocked = false;
    $scope.CPCoverageMode = '1';
    $scope.CPCoverageDays = 0;
    $scope.VoluntaryCoverageDays = 0;
    $scope.VoluntaryCoverageLabel = '';
    $scope.IsCPPremiumPending = false;
    $scope.IsCPPremiumLoading = false;
    $scope.IsCPPremiumReady = false;
    $scope.CPPremiumError = '';
    $scope.CPDateError = '';
    $scope.CPConfirmSnapshot = null;
    var cpPremiumRequestId = 0;

    function formatCoverageDaysLabel(days) {
        var n = parseInt(days, 10) || 0;
        if (n <= 0) { return '0 วัน'; }
        var years = Math.round(n / 365);
        if (years >= 1 && Math.abs(n - (years * 365)) <= 1) {
            return n + ' วัน (' + years + ' ปี)';
        }
        return n + ' วัน';
    }

    $http.get("../Data/GetPrefix").success(function (data) { $scope.PrefixList = data; });
    $http.get("../Data/GetOccupation").success(function (data) { $scope.OccupationList = data; });
    $http.get("../Data/GetNationality").success(function (data) { $scope.NationalityList = data; });
    $http.get("../Data/GetProvince").success(function (data) { $scope.ProvinceList = data; });
    $http.get("../Data/GetCarProvince").success(function (data) {
        $scope.CarProvinceList = data;
        applyRegisteredProvFromCarProv();
    });
    //$http.get("../Data/GetBenefit").success(function (data) { $scope.BenefitList = data; });

    $scope.isNumber = function (val) {
        return !isNaN(parseFloat(val.replace(',', '')));
    };

    function updateRegisteredProvLock() {
        $scope.IsRegisteredProvLocked = false;
        if (!$scope.Form || !$scope.CarProvinceList || !$scope.Form.IsEsanCampaign || !$scope.Form.RegisteredProvCd) {
            return;
        }
        var res = $scope.CarProvinceList.filter(function (el) { return (el.PrvShort === $scope.Form.RegisteredProvCd); });
        if (res.length > 0 && res[0].Region === 'ESAN') {
            $scope.IsRegisteredProvLocked = true;
        }
    }

    function applyRegisteredProvFromCarProv() {
        if (!$scope.Form || !$scope.CarProvinceList) {
            return;
        }
        if ((!$scope.Form.RegisteredProvCd || $scope.Form.RegisteredProvCd === '') && $scope.Filter && $scope.Filter.CarProv) {
            var match = $scope.CarProvinceList.filter(function (el) { return (String(el.PrvId) === String($scope.Filter.CarProv)); });
            if (match.length > 0) {
                $scope.Form.RegisteredProvCd = match[0].PrvShort;
                $scope.Form.PrvId = match[0].PrvId;
            }
        }
        updateRegisteredProvLock();
    }

    function getVoluntaryNetPrem() {
        if ($scope.Package && $scope.Package.NetPremium != null) {
            return parseFloat($scope.Package.NetPremium) || 0;
        }
        return 0;
    }

    function updateNetPremTotal() {
        if (!$scope.Form) { return; }
        if (!$scope.Form.BuyCompulsory) {
            $scope.Form.NetPremTotal = getVoluntaryNetPrem();
            return;
        }
        var cp = parseFloat(String($scope.Form.CPNetPrem || '').replace(/,/g, '')) || 0;
        $scope.Form.NetPremTotal = getVoluntaryNetPrem() + cp;
    }

    function refreshCpPremiumFlags() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) {
            $scope.IsCPPremiumPending = false;
            return;
        }
        $scope.IsCPPremiumPending = $scope.IsCPPremiumLoading || !!$scope.CPDateError || !$scope.IsCPPremiumReady || !!$scope.CPPremiumError;
    }

    function clearCpCoverageDates() {
        if (!$scope.Form) { return; }
        $scope.Form.CPEffectiveDt = '';
        $scope.Form.CPExpirationDt = '';
        $scope.Form.CPNetPrem = '';
        $scope.CPCoverageDays = 0;
        $scope.IsCPPremiumPending = false;
        $scope.IsCPPremiumLoading = false;
        $scope.IsCPPremiumReady = false;
        $scope.CPPremiumError = '';
        $scope.CPDateError = '';
        updateNetPremTotal();
    }

    function syncCpDatesFromVoluntary() {
        if (!$scope.Form) { return; }
        $scope.Form.CPEffectiveDt = $scope.Form.EffectiveDt || '';
        $scope.Form.CPExpirationDt = $scope.Form.ExpirationDt || '';
    }

    function isCpSameAsVoluntary() {
        if (!$scope.Form) { return true; }
        var cpEff = pageService.parseAppDate($scope.Form.CPEffectiveDt);
        var cpExp = pageService.parseAppDate($scope.Form.CPExpirationDt);
        var volEff = pageService.parseAppDate($scope.Form.EffectiveDt);
        var volExp = pageService.parseAppDate($scope.Form.ExpirationDt);
        if (!cpEff || !cpExp || !volEff || !volExp) {
            return ($scope.Form.CPEffectiveDt || '') === ($scope.Form.EffectiveDt || '') &&
                ($scope.Form.CPExpirationDt || '') === ($scope.Form.ExpirationDt || '');
        }
        return cpEff.getTime() === volEff.getTime() && cpExp.getTime() === volExp.getTime();
    }

    function refreshCpCoverageState() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) {
            $scope.CPCoverageDays = 0;
            $scope.CPDateError = '';
            refreshCpPremiumFlags();
            return;
        }
        $scope.CPCoverageDays = pageService.getCoverageDays($scope.Form.CPEffectiveDt, $scope.Form.CPExpirationDt);
        $scope.CPDateError = getCpCoverageDateError();
        refreshCpPremiumFlags();
    }

    function requestCpPremium() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) { return; }
        refreshCpCoverageState();
        if ($scope.CPDateError) {
            $scope.IsCPPremiumReady = false;
            $scope.CPPremiumError = $scope.CPDateError;
            $scope.Form.CPNetPrem = '';
            updateNetPremTotal();
            refreshCpPremiumFlags();
            return;
        }

        var reqId = ++cpPremiumRequestId;
        $scope.IsCPPremiumLoading = true;
        $scope.IsCPPremiumReady = false;
        $scope.CPPremiumError = '';
        refreshCpPremiumFlags();

        var vehicleCode = $scope.Form.RateGroup || ($scope.Package && $scope.Package.VehicleCode) || '';
        $http({
            method: "post",
            url: "../CheckCar/BuyInsure_GetCompulsoryPremium",
            data: {
                vehicleCode: vehicleCode,
                effectiveDt: $scope.Form.CPEffectiveDt,
                expirationDt: $scope.Form.CPExpirationDt
            }
        }).success(function (data) {
            if (reqId !== cpPremiumRequestId) { return; }
            $scope.IsCPPremiumLoading = false;
            if (pageService.checkInSession(data) && data.Action) {
                $scope.Form.CPNetPrem = data.CPNetPrem;
                $scope.IsCPPremiumReady = true;
                $scope.CPPremiumError = '';
                updateNetPremTotal();
            }
            else {
                $scope.IsCPPremiumReady = false;
                $scope.CPPremiumError = (data && data.Message) ? data.Message : "คำนวณเบี้ย พ.ร.บ. ไม่สำเร็จ";
                $scope.Form.CPNetPrem = '';
                updateNetPremTotal();
                pageService.alertWarning($scope.CPPremiumError);
            }
            refreshCpPremiumFlags();
        }).error(function () {
            if (reqId !== cpPremiumRequestId) { return; }
            $scope.IsCPPremiumLoading = false;
            $scope.IsCPPremiumReady = false;
            $scope.CPPremiumError = "ไม่สามารถคำนวณเบี้ย พ.ร.บ. ได้ในขณะนี้";
            $scope.Form.CPNetPrem = '';
            updateNetPremTotal();
            refreshCpPremiumFlags();
            pageService.alertWarning($scope.CPPremiumError);
        });
    }

    function getCpCoverageDateError() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) { return ''; }
        var startDt = pageService.parseAppDate($scope.Form.CPEffectiveDt);
        var endDt = pageService.parseAppDate($scope.Form.CPExpirationDt);
        if (!startDt || !endDt) {
            return 'โปรดระบุวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ.';
        }
        var today = new Date();
        today.setHours(0, 0, 0, 0);
        var maxStart = new Date(today.getFullYear(), today.getMonth() + 6, today.getDate());
        if (startDt < today) {
            return 'วันเริ่มคุ้มครอง พ.ร.บ. ห้ามย้อนหลัง';
        }
        if (startDt > maxStart) {
            return 'วันเริ่มคุ้มครอง พ.ร.บ. เลือกได้ล่วงหน้าสูงสุด 6 เดือน';
        }
        if (endDt <= startDt) {
            return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องมากกว่าวันเริ่มต้น';
        }
        var maxEnd = new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate());
        if (endDt > maxEnd) {
            return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องไม่เกิน 2 ปีนับจากวันเริ่มคุ้มครอง';
        }
        return '';
    }

    function initCpDatePickers() {
        $timeout(function () {
            var $eff = $('.datepicker-cpeffdate');
            var $exp = $('.datepicker-cpexpdate');
            if ($eff.length === 0) { return; }
            try { $eff.datepicker('destroy'); } catch (e1) { }
            try { $exp.datepicker('destroy'); } catch (e2) { }
            var common = {
                dateFormat: 'dd/mm/yy',
                isBuddhist: true,
                changeMonth: true,
                changeYear: true,
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.'],
                beforeShow: function () {
                    setTimeout(function () { $('.ui-datepicker').css('z-index', 99990); }, 0);
                }
            };
            $eff.datepicker($.extend({}, common, {
                minDate: 0,
                maxDate: '+6m',
                onSelect: function (dateText) {
                    $scope.$apply(function () {
                        $scope.Form.CPEffectiveDt = dateText;
                        $scope.Form_CPEffectiveDt_Change();
                    });
                }
            }));
            var startDt = pageService.parseAppDate($scope.Form.CPEffectiveDt);
            var minExp = startDt ? new Date(startDt.getFullYear(), startDt.getMonth(), startDt.getDate() + 1) : 1;
            var maxExp = startDt ? new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate()) : '+2y';
            $exp.datepicker($.extend({}, common, {
                minDate: minExp,
                maxDate: maxExp,
                onSelect: function (dateText) {
                    $scope.$apply(function () {
                        $scope.Form.CPExpirationDt = dateText;
                        $scope.Form_CPExpirationDt_Change();
                    });
                }
            }));
        }, 0);
    }

    function initCpCoverageFromForm() {
        if (!$scope.Form) { return; }
        if (!$scope.Form.BuyCompulsory) {
            $scope.CPCoverageMode = '1';
            clearCpCoverageDates();
            return;
        }
        if (!$scope.Form.CPEffectiveDt && !$scope.Form.CPExpirationDt) {
            $scope.CPCoverageMode = '1';
            syncCpDatesFromVoluntary();
        }
        else if (isCpSameAsVoluntary()) {
            $scope.CPCoverageMode = '1';
        }
        else {
            $scope.CPCoverageMode = '2';
            initCpDatePickers();
        }
        requestCpPremium();
    }
    
    function setLoginForm() {
        $scope.Login = { Email: '', Password: '' };
    };

    function setRegisForm() {
        $scope.Regis = { FullName: '', Email: '', Password: '', ConfPassword: '' };
    };

    $scope.Filter = filterService.getData();
    //if ($scope.Filter.CarBrand === undefined && $routeParams.quotationNo === undefined) { $window.location.href = '../'; }

    $scope.Form_EffectiveDt_Change = function () {
        $http.get("../Data/GetExpirationDate?date=" + $scope.Form.EffectiveDt).success(function (data) {
            $scope.Form.ExpirationDt = data;
            if ($scope.Form.BuyCompulsory && $scope.CPCoverageMode === '1') {
                syncCpDatesFromVoluntary();
                requestCpPremium();
            }
            else {
                refreshCpCoverageState();
            }
        });
    };

    $scope.Form_CPCoverageModeChange = function (mode) {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) { return; }
        $scope.CPCoverageMode = mode || $scope.CPCoverageMode;
        if ($scope.CPCoverageMode === '1') {
            syncCpDatesFromVoluntary();
        }
        else {
            if (!$scope.Form.CPEffectiveDt || !$scope.Form.CPExpirationDt) {
                syncCpDatesFromVoluntary();
            }
            initCpDatePickers();
        }
        requestCpPremium();
    };

    $scope.Form_CPEffectiveDt_Change = function () {
        var startDt = pageService.parseAppDate($scope.Form.CPEffectiveDt);
        var endDt = pageService.parseAppDate($scope.Form.CPExpirationDt);
        if (startDt) {
            var maxEnd = new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate());
            if (!endDt || endDt <= startDt || endDt > maxEnd) {
                $http.get("../Data/GetExpirationDate?date=" + $scope.Form.CPEffectiveDt).success(function (data) {
                    $scope.Form.CPExpirationDt = data;
                    initCpDatePickers();
                    requestCpPremium();
                });
                return;
            }
        }
        initCpDatePickers();
        requestCpPremium();
    };

    $scope.Form_CPExpirationDt_Change = function () {
        requestCpPremium();
    };

    $scope.Form_InsuredTitleChange = function () {
        //var data = ["นาย", "นาง", "นางสาว", "คุณ", "เจ้า", "เจ้าอธิการ", "ดร.", "ดร.ม.ล.", "ทหารพราน", "น.อ.ดร.", "น.อ.รศ.", "นรต.", "ผศ.", "ผศ.ดร.", "พ.อ.ม.ร.ว.", "พล.ต.ม.ร.ว.", "ม.จ.", "ร.ต.ม.ล.", "ร.ต.อ.", "ร.ต.อ.ดร.", "ร.อ.ม.ร.ว.", "รศ.", "รศ.ดร.", "ศจ.", "ศจ.ดร.", "ส.อ.ม.ล.", "หม่อม", "อาจารย์"];
        var res = pageService.titlePersonData.filter(function (el) { return el === $scope.Form.InsuredTitle; });
        $scope.InsuredTitleType = res.length.toString();
        if (($scope.InsuredTitleType === '0' && $scope.Form.InsuredType !== '2') || ($scope.InsuredTitleType === '1' && $scope.Form.InsuredType === '2')) { $scope.Form.InsuredType = ''; }
    };

    $scope.Form_NationalityIDChange = function () {
        $scope.Form.NationalityName = '';
        if ($scope.Form.NationalityID !== '') {
            var res = $scope.NationalityList.filter(function (el) { return (el.Code === $scope.Form.NationalityID); });
            if (res.length > 0) {
                $scope.Form.NationalityName = res[0].Name;
            }
        }
    };

    $scope.Form_OccupationIDChange = function () {
        $scope.Form.OccupationName = '';
        $scope.Form.OccupationDesc = '';
        if ($scope.Form.OccupationID !== '') {
            var res = $scope.OccupationList.filter(function (el) { return (el.ID === $scope.Form.OccupationID); });
            if (res.length > 0) {
                $scope.Form.OccupationName = res[0].Name;
                $scope.Form.OccupationDesc = res[0].Desc;
            }
        }
    };

    $scope.Form_BirthDtChange = function () {
        var age = '';
        if (pageService.isDateFormat($scope.Form.BirthDt)) {
            var birthArr = $scope.Form.BirthDt.split("/");
            var birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
            age = pageService.getAge(birthday, new Date()).years;
        }
        $scope.Form.Age = age;
    };

    $scope.Form_Driver1_OccupationIDChange = function () {
        $scope.Form.Driver1_OccupationName = '';
        if ($scope.Form.Driver1_OccupationID !== '') {
            var res = $scope.OccupationList.filter(function (el) { return (el.ID === $scope.Form.Driver1_OccupationID); });
            if (res.length > 0) {
                $scope.Form.Driver1_OccupationName = res[0].Name;
            }
        }
    };

    $scope.Form_Driver1BirthDtChange = function () {
        var age = '';
        if (pageService.isDateFormat($scope.Form.Driver1_BirthDt)) {
            var birthArr = $scope.Form.Driver1_BirthDt.split("/");
            var birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
            age = pageService.getAge(birthday, new Date()).years;
        }
        $scope.Form.Driver1_Age = age;
    };

    $scope.Form_Driver2_OccupationIDChange = function () {
        $scope.Form.Driver2_OccupationName = '';
        if ($scope.Form.Driver2_OccupationID !== '') {
            var res = $scope.OccupationList.filter(function (el) { return (el.ID === $scope.Form.Driver2_OccupationID); });
            if (res.length > 0) {
                $scope.Form.Driver2_OccupationName = res[0].Name;
            }
        }
    };

    $scope.Form_Driver2BirthDtChange = function () {
        var age = '';
        if (pageService.isDateFormat($scope.Form.Driver2_BirthDt)) {
            var birthArr = $scope.Form.Driver1_BirthDt.split("/");
            var birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
            age = pageService.getAge(birthday, new Date()).years;
        }
        $scope.Form.Driver2_Age = age;
    };
    
    $scope.chbCopyAddressChange = function () {
        if ($scope.chbCopyAddress === true) {
            $scope.Form.Cont_HouseNo = $scope.Form.HouseNo;
            $scope.Form.Cont_VillageName = $scope.Form.VillageName;
            $scope.Form.Cont_VillageNo = $scope.Form.VillageNo;
            $scope.Form.Cont_Lane = $scope.Form.Lane;
            $scope.Form.Cont_Road = $scope.Form.Road;
            $scope.Form.Cont_SubDistrict = $scope.Form.SubDistrict;
            $scope.Form.Cont_District = $scope.Form.District;
            $scope.Form.Cont_Province = $scope.Form.Province;
            $scope.Form.Cont_PostalCode = $scope.Form.PostalCode;
            $scope.Form.Cont_MobilePhone = $scope.Form.MobilePhoneNumber;
            $scope.Form.Cont_PhoneNumber = $scope.Form.PhoneNumber;
            $scope.Form.Cont_OfficePhone = $scope.Form.OfficePhoneNumber;
            $scope.Form.Cont_EmailAddr = $scope.Form.EmailAddr;
            formGetContDistrict();
            formGetContSubDistrict();
            formGetContZipcode();
        }
        else {
            $scope.Form.Cont_HouseNo = '';
            $scope.Form.Cont_VillageName = '';
            $scope.Form.Cont_VillageNo = '';
            $scope.Form.Cont_Lane = '';
            $scope.Form.Cont_Road = '';
            $scope.Form.Cont_SubDistrict = '';
            $scope.Form.Cont_District = '';
            $scope.Form.Cont_Province = '';
            $scope.Form.Cont_PostalCode = '';
            $scope.Form.Cont_MobilePhone = '';
            $scope.Form.Cont_PhoneNumber = '';
            $scope.Form.Cont_OfficePhone = '';
            $scope.Form.Cont_EmailAddr = '';
            $scope.DistrictList = [];
            $scope.SubDistrictList = [];
            $scope.PostalCodeList = [];
        }
    };

    // --
    $scope.DistrictList = [];
    $scope.SubDistrictList = [];
    $scope.PostalCodeList = [];

    $scope.Form_Province_Change = function () {
        $scope.Form.District = '';
        $scope.DistrictList = [];
        $scope.Form.SubDistrict = '';
        $scope.SubDistrictList = [];
        $scope.Form.PostalCode = '';
        $scope.PostalCodeList = [];
        //if ($scope.Form.Province !== '') {
        //    $http.get("../Data/GetDistrict?province=" + $scope.Form.Province).success(function (data) {
        //        $scope.DistrictList = data;
        //    });
        //}
        $http({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: $scope.Form.Province }
        }).success(function (data, status) {
            $scope.DistrictList = data;
        });
    };

    $scope.Form_District_Change = function () {
        $scope.Form.SubDistrict = '';
        $scope.SubDistrictList = [];
        $scope.Form.PostalCode = '';
        $scope.PostalCodeList = [];
        if ($scope.Form.District !== '') {
            //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Province + "&district=" + $scope.Form.District).success(function (data) {
            //    $scope.SubDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetSubDistrict",
                data: { province: $scope.Form.Province, district: $scope.Form.District }
            }).success(function (data, status) {
                $scope.SubDistrictList = data;
            });
        }
    };

    $scope.Form_SubDistrict_Change = function () {
        $scope.Form.PostalCode = '';
        $scope.PostalCodeList = [];
        if ($scope.Form.SubDistrict !== '') {
            //$http.get("../Data/GetZipcode?province=" + $scope.Form.Province + "&district=" + $scope.Form.District + "&subdist=" + $scope.Form.SubDistrict).success(function (data) {
            //    $scope.PostalCodeList = data;
            //    if (data.length === 1) {
            //        $scope.Form.PostalCode = data[0];
            //    }
            //});
            $http({
                method: "post",
                url: "../Data/GetZipcode",
                data: { province: $scope.Form.Province, district: $scope.Form.District, subdist: $scope.Form.SubDistrict }
            }).success(function (data, status) {
                $scope.PostalCodeList = data;
                if (data.length === 1) {
                    $scope.Form.PostalCode = data[0];
                }
            });
        }
    };

    // --
    $scope.ContDistrictList = [];
    $scope.ContSubDistrictList = [];
    $scope.ContPostalCodeList = [];

    $scope.Form_ContProvince_Change = function () {
        $scope.Form.Cont_District = '';
        $scope.ContDistrictList = [];
        $scope.Form.Cont_SubDistrict = '';
        $scope.ContSubDistrictList = [];
        $scope.Form.Cont_PostalCode = '';
        $scope.ContPostalCodeList = [];
        formGetContDistrict();
    };

    function formGetContDistrict() {
        if ($scope.Form.Cont_Province !== '') {
            //$http.get("../Data/GetDistrict?province=" + $scope.Form.Cont_Province).success(function (data) {
            //    $scope.ContDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetDistrict",
                data: { province: $scope.Form.Cont_Province }
            }).success(function (data, status) {
                $scope.ContDistrictList = data;
            });
        }
    }

    $scope.Form_ContDistrict_Change = function () {
        $scope.Form.Cont_SubDistrict = '';
        $scope.ContSubDistrictList = [];
        $scope.Form.Cont_PostalCode = '';
        $scope.ContPostalCodeList = [];
        formGetContSubDistrict();
    };

    function formGetContSubDistrict() {
        if ($scope.Form.Cont_District !== '') {
            //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Cont_Province + "&district=" + $scope.Form.Cont_District).success(function (data) {
            //    $scope.ContSubDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetSubDistrict",
                data: { province: $scope.Form.Cont_Province, district: $scope.Form.Cont_District }
            }).success(function (data, status) {
                $scope.ContSubDistrictList = data;
            });
        }
    }

    $scope.Form_ContSubDistrict_Change = function () {
        $scope.Form.Cont_PostalCode = '';
        $scope.ContPostalCodeList = [];
        formGetContZipcode();
    };

    function formGetContZipcode() {
        if ($scope.Form.Cont_SubDistrict !== '') {
            //$http.get("../Data/GetZipcode?province=" + $scope.Form.Cont_Province + "&district=" + $scope.Form.Cont_District + "&subdist=" + $scope.Form.Cont_SubDistrict).success(function (data) {
            //    $scope.ContPostalCodeList = data;
            //    if (data.length === 1) {
            //        $scope.Form.Cont_PostalCode = data[0];
            //    }
            //});
            $http({
                method: "post",
                url: "../Data/GetZipcode",
                data: { province: $scope.Form.Cont_Province, district: $scope.Form.Cont_District, subdist: $scope.Form.Cont_SubDistrict }
            }).success(function (data, status) {
                $scope.ContPostalCodeList = data;
                if (data.length === 1) {
                    $scope.Form.Cont_PostalCode = data[0];
                }
            });
        }
    }

    // --
    $scope.WorkDistrictList = [];
    $scope.WorkSubDistrictList = [];
    $scope.WorkPostalCodeList = [];
    $scope.BeneficiariesList = [];

    $scope.Form_WorkProvince_Change = function () {
        $scope.Form.Work_District = '';
        $scope.WorkDistrictList = [];
        $scope.Form.Work_SubDistrict = '';
        $scope.WorkSubDistrictList = [];
        $scope.Form.Work_PostalCode = '';
        $scope.WorkPostalCodeList = [];
        if ($scope.Form.Work_Province !== '') {
            //$http.get("../Data/GetDistrict?province=" + $scope.Form.Work_Province).success(function (data) {
            //    $scope.WorkDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetDistrict",
                data: { province: $scope.Form.Work_Province }
            }).success(function (data, status) {
                $scope.WorkDistrictList = data;
            });
        }
    };

    $scope.Form_WorkDistrict_Change = function () {
        $scope.Form.Work_SubDistrict = '';
        $scope.WorkSubDistrictList = [];
        $scope.Form.Work_PostalCode = '';
        $scope.WorkPostalCodeList = [];
        if ($scope.Form.Work_District !== '') {
            //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Work_Province + "&district=" + $scope.Form.Work_District).success(function (data) {
            //    $scope.WorkSubDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetSubDistrict",
                data: { province: $scope.Form.Work_Province, district: $scope.Form.Work_District }
            }).success(function (data, status) {
                $scope.WorkSubDistrictList = data;
            });
        }
    };

    $scope.Form_WorkSubDistrict_Change = function () {
        $scope.Form.Work_PostalCode = '';
        $scope.WorkPostalCodeList = [];
        if ($scope.Form.Work_SubDistrict !== '') {
            //$http.get("../Data/GetZipcode?province=" + $scope.Form.Work_Province + "&district=" + $scope.Form.Work_District + "&subdist=" + $scope.Form.Work_SubDistrict).success(function (data) {
            //    $scope.WorkPostalCodeList = data;
            //    if (data.length === 1) {
            //        $scope.Form.Work_PostalCode = data[0];
            //    }
            //});
            $http({
                method: "post",
                url: "../Data/GetZipcode",
                data: { province: $scope.Form.Work_Province, district: $scope.Form.Work_District, subdist: $scope.Form.Work_SubDistrict }
            }).success(function (data, status) {
                $scope.WorkPostalCodeList = data;
                if (data.length === 1) {
                    $scope.Form.Work_PostalCode = data[0];
                }
            });
        }
    };

    $scope.Form_Registration_Blur = function () {
        if ($scope.Form.Registration !== '' && $scope.Form.Registration !== null) {
            $http({
                method: "post",
                url: "../Data/CheckCarRegistration",
                data: { license: $scope.Form.Registration }
            }).success(function (data, status) {
                if (!data) {
                    pageService.alertWarning("รูปแบบทะเบียนรถที่ถูกต้อง ควรเว้นวรรคตัวอย่างเช่น\n กก 8888, 1ก 8888, 1กก 8888 เป็นต้น");
                }
            });
        }
    };

    $scope.Form_RegisteredProvCd_Change = function () {
        $scope.Form.PrvId = 0;
        if ($scope.Form.RegisteredProvCd !== '') {
            var res = $scope.CarProvinceList.filter(function (el) { return (el.PrvShort === $scope.Form.RegisteredProvCd); });
            if (res.length > 0) {
                $scope.Form.PrvId = res[0].PrvId;
            }
        }
        updateRegisteredProvLock();
    };

    $scope.hideMorningContactTime = false;

    $scope.Form_SendImageDate_Change = function () {
        $scope.hideMorningContactTime = false;
        if ($scope.Form.SendImageDate !== '') {
            var dateImg = $scope.Form.SendImageDate.split("/");
            if (dateImg.length === 3) {
                var transactionDate = (typeof window.getSendImageTransactionDate === 'function')
                    ? window.getSendImageTransactionDate()
                    : new Date();
                var firstSelectableDate = new Date(transactionDate.getTime());
                firstSelectableDate.setHours(0, 0, 0, 0);
                firstSelectableDate.setDate(firstSelectableDate.getDate() + 1);
                var selectedDate = new Date(dateImg[1] + '/' + dateImg[0] + '/' + (parseInt(dateImg[2]) - 543));
                selectedDate.setHours(0, 0, 0, 0);
                if (selectedDate.getTime() === firstSelectableDate.getTime()) {
                    $scope.hideMorningContactTime = true;
                    // if ($scope.Form.ContactTime === "08.30 - 11.00") {
                    //     $scope.Form.ContactTime = "";
                    // }
                }
            }
        }
    };

    // --
    $scope.Driver1DistrictList = [];
    $scope.Driver1SubDistrictList = [];
    $scope.Driver1PostalCodeList = [];

    $scope.Form_Driver1_Province_Change = function () {
        $scope.Form.Driver1_District = '';
        $scope.Driver1DistrictList = [];
        $scope.Form.Driver1_SubDistrict = '';
        $scope.Driver1SubDistrictList = [];
        $scope.Form.Driver1_PostalCode = '';
        $scope.Driver1PostalCodeList = [];
        if ($scope.Form.Driver1_Province !== '') {
            //$http.get("../Data/GetDistrict?province=" + $scope.Form.Driver1_Province).success(function (data) {
            //    $scope.Driver1DistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetDistrict",
                data: { province: $scope.Form.Driver1_Province }
            }).success(function (data, status) {
                $scope.Driver1DistrictList = data;
            });
        }
    };

    $scope.Form_Driver1_District_Change = function () {
        $scope.Form.Driver1_SubDistrict = '';
        $scope.Driver1SubDistrictList = [];
        $scope.Form.Driver1_PostalCode = '';
        $scope.Driver1PostalCodeList = [];
        if ($scope.Form.Driver1_District !== '') {
            //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Driver1_Province + "&district=" + $scope.Form.Driver1_District).success(function (data) {
            //    $scope.Driver1SubDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetSubDistrict",
                data: { province: $scope.Form.Driver1_Province, district: $scope.Form.Driver1_District }
            }).success(function (data, status) {
                $scope.Driver1SubDistrictList = data;
            });
        }
    };

    $scope.Form_Driver1_SubDistrict_Change = function () {
        $scope.Form.Driver1_PostalCode = '';
        $scope.Driver1PostalCodeList = [];
        if ($scope.Form.Driver1_SubDistrict !== '') {
            //$http.get("../Data/GetZipcode?province=" + $scope.Form.Driver1_Province + "&district=" + $scope.Form.Driver1_District + "&subdist=" + $scope.Form.Driver1_SubDistrict).success(function (data) {
            //    $scope.Driver1PostalCodeList = data;
            //    if (data.length === 1) {
            //        $scope.Form.Driver1_PostalCode = data[0];
            //    }
            //});
            $http({
                method: "post",
                url: "../Data/GetZipcode",
                data: { province: $scope.Form.Driver1_Province, district: $scope.Form.Driver1_District, subdist: $scope.Form.Driver1_SubDistrict }
            }).success(function (data, status) {
                $scope.Driver1PostalCodeList = data;
                if (data.length === 1) {
                    $scope.Form.Driver1_PostalCode = data[0];
                }
            });
        }
    };

    // --
    $scope.Driver2DistrictList = [];
    $scope.Driver2SubDistrictList = [];
    $scope.Driver2PostalCodeList = [];

    $scope.Form_Driver2_Province_Change = function () {
        $scope.Form.Driver2_District = '';
        $scope.Driver2DistrictList = [];
        $scope.Form.Driver2_SubDistrict = '';
        $scope.Driver2SubDistrictList = [];
        $scope.Form.Driver2_PostalCode = '';
        $scope.Driver2PostalCodeList = [];
        if ($scope.Form.Driver2_Province !== '') {
            //$http.get("../Data/GetDistrict?province=" + $scope.Form.Driver2_Province).success(function (data) {
            //    $scope.Driver2DistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetDistrict",
                data: { province: $scope.Form.Driver2_Province }
            }).success(function (data, status) {
                $scope.Driver2DistrictList = data;
            });
        }
    };

    $scope.Form_Driver2_District_Change = function () {
        $scope.Form.Driver2_SubDistrict = '';
        $scope.Driver2SubDistrictList = [];
        $scope.Form.Driver2_PostalCode = '';
        $scope.Driver2PostalCodeList = [];
        if ($scope.Form.Driver2_District !== '') {
            //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Driver2_Province + "&district=" + $scope.Form.Driver2_District).success(function (data) {
            //    $scope.Driver2SubDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetSubDistrict",
                data: { province: $scope.Form.Driver2_Province, district: $scope.Form.Driver2_District }
            }).success(function (data, status) {
                $scope.Driver2SubDistrictList = data;
            });
        }
    };

    $scope.Form_Driver2_SubDistrict_Change = function () {
        $scope.Form.Driver2_PostalCode = '';
        $scope.Driver2PostalCodeList = [];
        if ($scope.Form.Driver2_SubDistrict !== '') {
            //$http.get("../Data/GetZipcode?province=" + $scope.Form.Driver2_Province + "&district=" + $scope.Form.Driver2_District + "&subdist=" + $scope.Form.Driver2_SubDistrict).success(function (data) {
            //    $scope.Driver2PostalCodeList = data;
            //    if (data.length === 1) {
            //        $scope.Form.Driver2_PostalCode = data[0];
            //    }
            //});
            $http({
                method: "post",
                url: "../Data/GetZipcode",
                data: { province: $scope.Form.Driver2_Province, district: $scope.Form.Driver2_District, subdist: $scope.Form.Driver2_SubDistrict }
            }).success(function (data, status) {
                $scope.Driver2PostalCodeList = data;
                if (data.length === 1) {
                    $scope.Form.Driver2_PostalCode = data[0];
                }
            });
        }
    };

    $scope.Form_BuyCompulsoryClick = function () {
        $scope.Form.BuyCompulsory = $scope.Form.BuyCompulsory ? false : true;
    };

    $scope.$watch('Form.BuyCompulsory', function (newVal, oldVal) {
        if (!$scope.Form || newVal === oldVal) { return; }
        if (newVal) {
            $scope.CPCoverageMode = '1';
            syncCpDatesFromVoluntary();
            requestCpPremium();
        }
        else {
            $scope.CPCoverageMode = '1';
            clearCpCoverageDates();
        }
    });

    $scope.getFileAttach = function () {
        $http.get("../CheckCar/BuyInsure_GetAttach")
            .success(function (res) {
                pageService.checkInSession(res);
                $scope.FileAttach = res.Data;
            });
    };

    $scope.fileAttachDelClick = function (fname) {
        $.post(pageURL + "Data/FileUpload", { method: 'Delete', fileName: fname, key: $scope.UploadKey })
            .done(function (res) {
                $scope.getFileAttach();
            });
    };
    // --
    $scope.btnBackClick = function () {
        if ($routeParams.quotationNo !== undefined) { }
        else {
            var polType = '';
            for (i = 0; i < $scope.Filter.PolTypeList.length; i++) {
                if ($scope.Filter.PolTypeList[i]['ItemChecked'])
                    polType += (polType !== '' ? ',' : '|cp=') + $scope.Filter.PolTypeList[i]['ItemID'];
            }
            var renovType = '';
            for (i = 0; i < $scope.Filter.RenovTypeList.length; i++) {
                if ($scope.Filter.RenovTypeList[i]['ItemChecked'])
                    renovType += (renovType !== '' ? ',' : '|rt=') + $scope.Filter.RenovTypeList[i]['ItemID'];
            }
            // --
            var param = 'jt=' + $scope.Filter.JobType + '|cb=' + $scope.Filter.CarBrand + '|cbn=' + $scope.Filter.CarBrandName + '|cm=' + $scope.Filter.CarModel + '|cmn=' + $scope.Filter.CarModelName + '|cbd=' + $scope.Filter.CarBody + '|cus=' + $scope.Filter.CarUse + '|cpv=' + $scope.Filter.CarProv + '|cy=' + $scope.Filter.CarYear + '|es=' + $scope.Filter.EngineSize +
                '|ds=' + $scope.Filter.DoorSize + '|ts=' + $scope.Filter.Transmission + '|ft=' + $scope.Filter.FuelType + '|si=' + $scope.Filter.SumInsure + polType + renovType + ($scope.Filter.SaleType ? '|st=' + $scope.Filter.SaleType : '');
            //$window.location = '../checkcar/#/search/' + param;
            $window.location.href = '#/search/' + param;
        }
    };

    function refreshSendImageDatePicker() {
        if (typeof window.initSendImageDatePicker === 'function') {
            $timeout(window.initSendImageDatePicker, 0);
        }
    }

    $http.get("../Data/GetBenefit").success(function (data) {
        $scope.BenefitList = data;
        var dataBenefit = $scope.BenefitList.filter(function (el) { return el.BenefitName.indexOf('เงินให้ใจ') >= 0; });    
    if ($routeParams.quotationNo !== undefined) {
        $scope.JobType = $routeParams.jobType;
        //$http.get("../CheckCar/BuyInsure_GetData?jobType=" + $routeParams.jobType + "&carBrand=" + $routeParams.carBrand + "&carModel=" + $routeParams.carModel + "&carYear=" + $routeParams.carYear + "&engineSize=" + $routeParams.engineSize + "&id=" + $routeParams.key + '&quotationNo=' + $routeParams.quotationNo)
        $http({
            method: "post",
            url: "../CheckCar/BuyInsure_GetData",
            data: {
                jobType: $routeParams.jobType,
                carBrand: $routeParams.carBrand,
                carModel: $routeParams.carModel,
                carYear: $routeParams.carYear,
                engineSize: $routeParams.engineSize,
                id: $routeParams.key,
                quotationNo: $routeParams.quotationNo
            }
        }).success(function (data) {
                if (pageService.checkInSession(data)) {
                    $scope.Form = data.Model;
                    $scope.Form.SaleType = $scope.Filter.SaleType || '';
                    if ($scope.JobType === '2') {
                        var dataBenefit = $scope.BenefitList.filter(function (el) { return el.BenefitName.indexOf('เงินให้ใจ') >= 0; });
                        if (dataBenefit.length > 0) {
                            $scope.Form.Beneficiaries = dataBenefit[0].ClientNo;
                        }
                    }
                    $scope.Package = data.Package;
                    $scope.IsAgent = data.IsAgent;
                    $scope.CarBrandName = data.CarBrandName;
                    $scope.CarModelName = data.CarModelName;
                    $scope.CarYear = data.CarYear;
                    $scope.RateGroupName = data.RateGroupName;
                    applyRegisteredProvFromCarProv();
                    refreshSendImageDatePicker();
                    initCpCoverageFromForm();
                }
            });
    }
    else {
        $scope.JobType = $scope.Filter.JobType;
        $scope.CarBrandName = $scope.Filter.CarBrandName;
        $scope.CarModelName = $scope.Filter.CarModelName;
        $scope.CarYear = $scope.Filter.CarYear;
        //$http.get("../CheckCar/BuyInsure_GetData?jobType=" + $scope.Filter.JobType + "&carBrand=" + $scope.Filter.CarBrand + "&carModel=" + $scope.Filter.CarModel + "&carYear=" + $scope.Filter.CarYear + "&engineSize=" + $routeParams.engineSize + "&id=" + $routeParams.key + '&quotationNo=')
        $http({
            method: "post",
            url: "../CheckCar/BuyInsure_GetData",
            data: {
                jobType: $routeParams.jobType,
                carBrand: $routeParams.carBrand,
                carModel: $routeParams.carModel,
                carYear: $routeParams.carYear,
                engineSize: $routeParams.engineSize,
                id: $routeParams.key,
                quotationNo: $routeParams.quotationNo
            }
        }).success(function (data) {
                if (pageService.checkInSession(data)) {
                    $scope.Form = data.Model;
                    $scope.Form.SaleType = $scope.Filter.SaleType || '';
                    if ($scope.JobType === '2') {
                        var dataBenefit = $scope.BenefitList.filter(function (el) { return el.BenefitName.indexOf('เงินให้ใจ') >= 0; });
                        if (dataBenefit.length > 0) {
                            $scope.Form.Beneficiaries = dataBenefit[0].ClientNo;
                        }
                    }
                    $scope.Package = data.Package;
                    $scope.IsAgent = data.IsAgent;
                    $scope.RateGroupName = data.RateGroupName;
                    applyRegisteredProvFromCarProv();
                    refreshSendImageDatePicker();
                    initCpCoverageFromForm();
                }
            });
        }
    });

    function checkInsuredType() {
        var insuredTitleType = pageService.titlePersonData.filter(function (el) { return el === $scope.Form.InsuredTitle; }).length.toString();
        if (($scope.InsuredTitleType === '0' && $scope.Form.InsuredType === '2') || ($scope.InsuredTitleType === '1' && $scope.Form.InsuredType !== '2')) {
            return true;
        }
        else {
            return false;
        }

    }

    function prepareSubmitModel() {
        var model = angular.copy($scope.Form);
        if (!model.BuyCompulsory) {
            model.CPEffectiveDt = '';
            model.CPExpirationDt = '';
        }
        return model;
    }

    function captureCpConfirmSnapshot() {
        return {
            volEff: $scope.Form.EffectiveDt || '',
            volExp: $scope.Form.ExpirationDt || '',
            cpEff: $scope.Form.CPEffectiveDt || '',
            cpExp: $scope.Form.CPExpirationDt || '',
            cpPrem: String($scope.Form.CPNetPrem || ''),
            total: String($scope.Form.NetPremTotal || '')
        };
    }

    function isCpConfirmSnapshotCurrent() {
        var snap = $scope.CPConfirmSnapshot;
        if (!snap || !$scope.Form) { return false; }
        var current = captureCpConfirmSnapshot();
        return snap.volEff === current.volEff &&
            snap.volExp === current.volExp &&
            snap.cpEff === current.cpEff &&
            snap.cpExp === current.cpExp &&
            snap.cpPrem === current.cpPrem &&
            snap.total === current.total;
    }

    function openCpConfirmModal() {
        refreshCpCoverageState();
        $scope.VoluntaryCoverageDays = pageService.getCoverageDays($scope.Form.EffectiveDt, $scope.Form.ExpirationDt);
        $scope.VoluntaryCoverageLabel = formatCoverageDaysLabel($scope.VoluntaryCoverageDays);
        $scope.CPConfirmSnapshot = captureCpConfirmSnapshot();
        $('#modalCPConfirm').modal('show');
    }

    function submitBuyInsure() {
        if ($scope.TextBuyAction !== $scope.TextBuy) { return; }
        $scope.TextBuyAction = $routeParams.jobType === '2' ? 'กำลังสร้างใบเสนอเบี้ย' : 'กำลังสร้างใบคำขอ';
        $http({
            method: "post",
            url: "../CheckCar/BuyInsure_Submit",
            data: {
                model: prepareSubmitModel(),
                uploadKey: $scope.UploadKey,
                carBrand: $scope.CarBrandName,
                carModel: $scope.CarModelName,
                carYear: $scope.CarYear,
                engineSize: $routeParams.engineSize,
                id: $routeParams.key
            }
        }).success(function (data, status) {
            if (pageService.checkInSession(data)) {
                if (data.Action) {
                    $scope.BtnSaveHide = true;
                    var html = '<div class="row">' +
                        '<div onclick="goToListPage()" class="col-sm-6"><p><button class="btn btn-primary btn-lg btn-block"><i class="fa fa-reply"></i> ' + ($routeParams.jobType === '2' ? 'ไปหน้ารายงานการขาย' : 'ไปหน้ารายการใบคำขอ') + '</button></p></div>' +
                        '<div onclick="goToPrint(\'' + data.PolOrderKey + '\')" class="col-sm-6"><p><button class="btn btn-success btn-lg btn-block"><i class="fa fa-print"></i> ' + ($routeParams.jobType === '2' ? 'พิมพ์ใบเสนอเบี้ย' : 'พิมพ์ใบคำขอ') + '</button></p></div>' +
                        '</div>';
                    pageService.alertHtmlSuccess($routeParams.jobType === '2' ? 'สร้างใบเสนอเบี้ยเรียบร้อยแล้ว' : 'สร้างใบคำขอเรียบร้อยแล้ว', html, false);
                }
                else {
                    $scope.TextBuyAction = $scope.TextBuy;
                    if (data.Message === 'err1') {
                        pageService.alertError('โปรดติดต่อผู้ดูแลระบบหรือเจ้าหน้าที่');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            }
        }).error(function () {
            $scope.TextBuyAction = $scope.TextBuy;
        });
    }

    $scope.btnConfirmCPSubmit = function () {
        if ($scope.IsCPPremiumLoading || $scope.IsCPPremiumPending || $scope.CPDateError || !$scope.IsCPPremiumReady || $scope.CPPremiumError) {
            pageService.alertWarning($scope.CPPremiumError || $scope.CPDateError || "ยังไม่สามารถยืนยันเบี้ย พ.ร.บ. ได้");
            return;
        }
        if (!isCpConfirmSnapshotCurrent()) {
            pageService.alertWarning("ข้อมูลวันที่หรือเบี้ยมีการเปลี่ยนแปลง กรุณายืนยันสรุปอีกครั้ง");
            openCpConfirmModal();
            return;
        }
        $('#modalCPConfirm').modal('hide');
        submitBuyInsure();
    };

    $scope.btnSubmitClick = function () {
        if ($scope.Form.PolicyStatus === 'R' && $scope.Form.Renewyr === '') {
            pageService.alertWarning("โปรดระบุต่ออายุปีที่");
        }
        else if ($scope.Form.PolicyStatus === 'R' && $scope.Form.PreviousPolicyNumber === '') {
            pageService.alertWarning("โปรดระบุเลข กธ. ปีที่แล้ว");
        }
        else if ($scope.Form.JobType !== '2' && $scope.Form.EffectiveDt === '') {
            pageService.alertWarning("โปรดระบุวันเริ่มคุ้มครอง");
        }
        else if ($scope.Form.InsuredTitle === '') {
            pageService.alertWarning("โปรดระบุคำนำหน้า");
        }
        else if ($scope.Form.InsuredName === '') {
            pageService.alertWarning("โปรดระบุชื่อผู้ประกัน");
        }
        //else if ($scope.Form.InsuredSurname === '' && $scope.Form.InsuredType !== '2') {
        //    pageService.alertWarning("โปรดระบุนามสกุลผู้ประกัน");
        //}
        else if (($scope.Form.InsuredType === '1' || $scope.Form.InsuredType === '3') && ($scope.Form.InsuredSurname === null || $scope.Form.InsuredSurname === '')) {
            pageService.alertWarning("โปรดระบุนามสกุลผู้ประกัน");
        }
        else if ($scope.Form.InsuredUniqueID === '') {
            switch ($scope.Form.InsuredType) {
                case '1':
                    pageService.alertWarning("โปรดระบุเลขบัตรประชาชน");
                    break;
                case '2':
                    pageService.alertWarning("โปรดระบุเลขที่นิติบุคคล");
                    break;
                case '3':
                    pageService.alertWarning("โปรดระบุ Passport No");
                    break;
            }
        }
        else if ($scope.Form.InsuredType === '') {
            pageService.alertWarning("โปรดระบุประเภทผู้ประกัน");
        }
        else if (!checkInsuredType()) {
            pageService.alertWarning("โปรดระบุคำนำหน้าให้สอดคล้องกับประเภทผู้ประกัน");
        }
        else if (($scope.Form.BirthDt === '' || $scope.Form.BirthDt === null) && ($scope.Form.InsuredType === '1' || $scope.Form.InsuredType === '3')) {
            pageService.alertWarning("โปรดระบุวันเกิด");
        }
        else if (($scope.Form.OccupationID === '' || $scope.Form.OccupationID === null) && ($scope.Form.InsuredType === '1' || $scope.Form.InsuredType === '3')) {
            pageService.alertWarning("โปรดระบุอาชีพ");
        }
        else if ($scope.Form.EmailAddr !== '' && $scope.Form.EmailAddr !== null && !pageService.isEmail($scope.Form.EmailAddr)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.MobilePhoneNumber, 10, false) ||
            !pageService.isPhoneNumber($scope.Form.PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง");
        }
        else if ($scope.Form.Cont_HouseNo === '' || $scope.Form.Cont_HouseNo === null) {
            pageService.alertWarning("โปรดระบุเลขที่ในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_Province === '' || $scope.Form.Cont_Province === null) {
            pageService.alertWarning("โปรดระบุจังหวัดในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_District === '' || $scope.Form.Cont_District === null) {
            pageService.alertWarning("โปรดระบุเขต/อำเภอในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_SubDistrict === '' || $scope.Form.Cont_SubDistrict === null) {
            pageService.alertWarning("โปรดระบุแขวง/ตำบลในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_PostalCode === '' || $scope.Form.Cont_PostalCode === null) {
            pageService.alertWarning("โปรดระบุรหัสไปรษณีย์ในที่อยู่ปัจจุบัน");
        }
        else if (!pageService.isPhoneNumber($scope.Form.Cont_MobilePhone, 10, true) ||
            !pageService.isPhoneNumber($scope.Form.Cont_PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ปัจจุบันให้ถูกต้อง");
        }
        //else if ($scope.Form.Cont_EmailAddr === '' || $scope.Form.Cont_EmailAddr === null) {
        //    pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ปัจจุบัน");
        //}
        else if ($scope.Form.Cont_EmailAddr !== '' && $scope.Form.Cont_EmailAddr !== null && !pageService.isEmail($scope.Form.Cont_EmailAddr)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ปัจจุบันให้ถูกต้อง");
        }
        else if ($scope.CarBrandName === '') {
            pageService.alertWarning("โปรดระบุยี่ห้อรถ");
        }
        else if ($scope.CarModelName === '') {
            pageService.alertWarning("โปรดระบุรุ่นรถ");
        }
        else if ($scope.Form.SeatingCapacity === '') {
            pageService.alertWarning("โปรดระบุจำนวนที่นั่ง");
        }
        else if ($scope.Form.ChassisSerialNumber === '') {
            pageService.alertWarning("โปรดระบุเลขตัวถัง");
        }
        else if ($scope.Form.Registration === '') {
            pageService.alertWarning("โปรดระบุเลขทะเบียน");
        }
        else if ($scope.Form.RegisteredProvCd === '') {
            pageService.alertWarning("โปรดระบุทะเบียนจังหวัด");
        }
        else if ($scope.Form.LicensePlateType === '') {
            pageService.alertWarning("โปรดระบุประเภททะเบียน");
        }
        else if ($scope.Form.Driver1_Email !== '' && $scope.Form.Driver1_Email !== null && !pageService.isEmail($scope.Form.Driver1_Email)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.Driver1_MobilePhoneNumber, 10, false) ||
            !pageService.isPhoneNumber($scope.Form.Driver1_PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง");
        }
        else if ($scope.Form.Driver2_Email !== '' && $scope.Form.Driver2_Email !== null && !pageService.isEmail($scope.Form.Driver2_Email)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.Driver2_MobilePhoneNumber, 10, false) ||
            !pageService.isPhoneNumber($scope.Form.Driver2_PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.CarInspectionContract, 10, false)) {
            pageService.alertWarning("โปรดระบุเบอร์โทรผู้ติดต่อให้ถูกต้อง");
        }
        else if ($scope.Package.CampaignCode == 'KB2PG' && $scope.FileAttach.length == 0) {
            pageService.alertWarning("โปรดแนบเอกสารสำเนาสมุดบัญชีเงินฝากธนาคาร");
        }
        else if ($scope.Package.ClassNo === 1 && $scope.JobType !== '2' && ($scope.Form.TypeSendImage === '' || $scope.Form.TypeSendImage === null)) {
            pageService.alertWarning("โปรดระบุวิธีการส่งรูปรถยนต์");
        }
        else if ($scope.Package.ClassNo === 1 && $scope.JobType !== '2' && $scope.Form.TypeSendImage === '1' && $scope.Form.SendImageDate === '') {
            pageService.alertWarning("โปรดระบุวันที่เพื่อให้เจ้าหน้าที่ติดต่อกลับ");
        }
        else if ($scope.Package.ClassNo === 1 && $scope.JobType !== '2' && $scope.Form.TypeSendImage === '1' && $scope.Form.ContactTime === '') {
            pageService.alertWarning("โปรดระบุช่วงเวลาเพื่อให้เจ้าหน้าที่ติดต่อกลับ");
        }
        else if ($scope.Form.IsAccept !== 'Y') {
            pageService.alertWarning("กรุณาคลิกยืนยันการพิสูจน์ทราบตัวตนลูกค้า");
        }
        else if ($scope.Form.BuyCompulsory && getCpCoverageDateError()) {
            pageService.alertWarning(getCpCoverageDateError());
        }
        else if ($scope.Form.BuyCompulsory && $scope.IsCPPremiumLoading) {
            pageService.alertWarning("ระบบกำลังคำนวณเบี้ย พ.ร.บ. กรุณารอสักครู่");
        }
        else if ($scope.Form.BuyCompulsory && (!$scope.IsCPPremiumReady || $scope.CPPremiumError)) {
            pageService.alertWarning($scope.CPPremiumError || "ยังไม่สามารถยืนยันเบี้ย พ.ร.บ. ได้ กรุณาคำนวณเบี้ยใหม่");
        }
        else if ($scope.Form.BuyCompulsory) {
            openCpConfirmModal();
        }
        else {
            clearCpCoverageDates();
            submitBuyInsure();
        }
    };

    $scope.goToListPage = function () {
        swal.closeModal();
        $window.location.href = $routeParams.jobType == "2" ? '../Member/#/report-order/k-car' : '../Member/#/order';
    };

    $scope.goToPrint = function (id) {
        $window.open('../Reports/Preview.aspx?report=application&jobtype=' + $routeParams.jobType + '&id=' + id);
    };

    $scope.btnGotoRegister = function () {
        setRegisForm();
        $('#modalLogin').modal('hide');
        $('#modalRegis').modal('show');
    };

    $scope.btnBackToLogin = function () {
        setLoginForm();
        $('#modalRegis').modal('hide');
        $('#modalLogin').modal('show');
    };

    $scope.btnLoginSubmit = function () {
        if ($scope.Login.Email === '') {
            pageService.alertWarning("โปรดระบุอีเมล์หรือรหัสผู้ใช้");
        }
        else if ($scope.Form.Password === '') {
            pageService.alertWarning("โปรดระบุรหัสผ่าน");
        }
        else {
            $scope.BtnLoginText = 'กำลังตรวจสอบ';
            $http({
                method: "post",
                url: "BuyInsure_Login",
                data: { username: $scope.Login.Email, password: $scope.Login.Password }
            }).success(function (data, status) {
                $scope.BtnLoginText = 'เข้าสู่ระบบ';
                if (data.Action) {
                    $scope.Form.IsMember = data.Action;
                    $scope.Form.Agent = data.Agent.toString();
                    $scope.Form.Email = data.Email;
                    $scope.Form.Name = data.Name;

                    $('#modalLogin').modal('hide');
                }
                else {
                    if (data.Message === 'err1') {
                        pageService.alertError('รหัสผู้ใช้หรือรหัสผ่านไม่ถูกต้อง');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

    $scope.btnRegisSubmit = function () {
        if ($scope.Regis.FullName === '') {
            pageService.alertWarning("โปรดระบุชื่อ-นามสกุล");
        }
        else if ($scope.Regis.Email === '') {
            pageService.alertWarning("โปรดระบุอีเมล์");
        }
        else if (!pageService.isEmail($scope.Regis.Email)) {
            pageService.alertWarning("โปรดระบุอีเมล์ให้ถูกต้อง");
        }
        else if ($scope.Regis.Password === '') {
            pageService.alertWarning("โปรดระบุรหัสผ่าน");
        }
        else if ($scope.Regis.Password !== $scope.Regis.ConfPassword) {
            pageService.alertWarning("โปรดระบุยืนยันรหัสผ่านให้ถูกต้อง");
        }
        else {
            $scope.BtnRegisText = 'กำลังสมัครสมาชิก';
            $http({
                method: "post",
                url: "BuyInsure_Register",
                data: { fullname: $scope.Regis.FullName, email: $scope.Regis.Email, password: $scope.Regis.Password }
            }).success(function (data, status) {
                $scope.BtnRegisText = 'สมัครสมาชิก';
                if (data.Action) {
                    $scope.Form.IsMember = data.Action;
                    $scope.Form.Agent = data.Agent.toString();
                    $scope.Form.Name = $scope.Regis.FullName;
                    $scope.Form.Email = $scope.Regis.Email;
                    $scope.Login.Email = $scope.Regis.Email;
                    $scope.Login.Password = $scope.Regis.Password;
                    $('#modalRegis').modal('hide');
                    $('#modalLogin').modal('show');
                    //pageService.alertSendSuccess('คุณได้ทำการสมัครสมาชิกและเข้าระบบเรียบร้อยแล้ว');
                }
                else {
                    if (data.Message === 'err1') {
                        pageService.alertError('มีอีเมล์นี้เป็นสมาชิกอยู่ในระบบแล้ว กรุณาตรวจสอบใหม่อีกครั้ง');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

});

app.controller('Payment', function ($scope, $http, $window, $anchorScroll, $routeParams) {
    $anchorScroll();
    if ($routeParams.key !== undefined) {
        $scope.CarBrand = $routeParams.carBrand;
        $scope.CarModel = $routeParams.carModel;
        $scope.CarYear = $routeParams.carYear;
        $http.get("../CheckCar/BuyInsure_GetData?carBrand=" + $routeParams.carBrand + "&carModel=" + $routeParams.carModel + "&carYear=" + $routeParams.carYear + "&engineSize=" + $routeParams.engineSize + "&id=" + $routeParams.key)
            .success(function (data) {
                $scope.Package = data.Package;
            });
    }

    $http.get("../Data/GetBank")
        .success(function (data) {
            $scope.BankList = data.Bank;
            $scope.Pay = data.Pay;
        });

});

app.controller('NewsList', function ($scope, $http, $window, pageService) {

    $scope.btnModalSubmitText = 'บันทึก';

    $scope.maxSize = 10;
    $scope.totalItems = $scope.maxSize;
    $scope.currentPage = 1;

    function getNewsData() {
        $http.get("../News/News_GetData?pageSize=" + $scope.maxSize + "&pageNumber=" + $scope.currentPage)
            .success(function (res) {
                $scope.DataList = res.Data;
                $scope.totalItems = res.TotalCount;
            });
    }

    getNewsData();


    $scope.Regex = function (text) {
        return pageService.setRegex(text);
    };

    $scope.btnDetailClick = function (id) {
        window.open('../news/detail/' + id);
    };

    var slimOption = {
        label: 'คลิ๊กเลือกรูปภาพ',
        ratio: '480:341',
        //size: { width: 1920, height: 763 },
        minSize: { width: 480, height: 341 }
    };

    function slimCreate(pic) {
        $('#slimNewsPic').remove();
        var data = '<div id="slimNewsPic">';
        if (pic !== '') { data += '<img src="../../' + pic + '" alt="">'; }
        data += '<input type="file" name="NewsPic" /></div>';
        $("#divNewsPic").append(data);
        $('#slimNewsPic').slim(slimOption);
    }

    $scope.btnAddClick = function () {
        slimCreate('');
        $scope.Form = { FormType: 'add', NewsID: 0, HeadText: '', DetailText: '' };
        $('#modalNewsForm').modal('show');
    };

    $scope.btnEditClick = function (id) {
        var data = $scope.DataList;
        for (i = 0; i < data.length; i++) {
            if (data[i].NewsID === id) {
                slimCreate(data[i].NewsPic);
                $scope.Form = { FormType: 'edit', NewsID: data[i].NewsID, HeadText: data[i].NewsHeader, DetailText: data[i].NewsDetail };
                break;
            }
        }
        $('#modalNewsForm').modal('show');
    };

    $scope.btnDelClick = function (id) {
        pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', function (isConfirmed) {
            if (isConfirmed) {
                $http({
                    method: "post",
                    url: "../News/News_Delete",
                    data: { row: id }
                }).success(function (data) {
                    if (pageService.checkInSession(data)) {
                        if (data.Action) {
                            getNewsData();
                        }
                        else {
                            pageService.alertError(data.Message);
                        }
                    }
                }).error(function (data, status) {
                    pageService.alertError(status);
                });
            }
        });
    };

    $scope.btnModalSubmitClick = function () {
        var picture = $('input[name=NewsPic]').val();
        if (picture === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกรูปภาพ');
        }
        else {
            $scope.btnModalSubmitText = 'กำลังบันทึก';
            $http({
                method: "post",
                url: "../News/NewsForm_Submit",
                data: { formType: $scope.Form.FormType, newsID: $scope.Form.NewsID, newsHeader: $scope.Form.HeadText, newsDetail: $scope.Form.DetailText, picture: picture }
            }).success(function (data) {
                if (pageService.checkInSession(data)) {
                    $('#modalNewsForm').modal('hide');
                    $scope.btnModalSubmitText = 'บันทึก';
                    if (data.Action) {
                        pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                        getNewsData();
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

});

app.controller('About', function ($scope, $http, $window, pageService) {

    $scope.btnModalSubmitText = 'บันทึก';

    function getAboutData() {
        $http.get("../Home/About_GetData")
            .success(function (res) {
                $scope.DataList = res;
            });
    }

    getAboutData();

    $scope.btnEditClick = function (id) {
        for (i = 0; i < $scope.DataList.length; i++) {
            if ($scope.DataList[i].RowID === id) {
                $scope.RowID = id;
                $scope.FormDetail = $scope.DataList[i].AboutDetail;
                break;
            }
        }
        $('#modalAbout').modal('show');
    };

    $scope.btnModalSubmitClick = function () {

        $scope.btnModalSubmitText = 'กำลังบันทึก';
        $http({
            method: "post",
            url: "../Home/About_Submit",
            data: { rowID: $scope.RowID, aboutDetail: $scope.FormDetail }
        }).success(function (data) {
            if (pageService.checkInSession(data)) {
                $('#modalAbout').modal('hide');
                $scope.btnModalSubmitText = 'บันทึก';
                if (data.Action) {
                    pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                    getAboutData();
                }
                else {
                    pageService.alertError(data.Message);
                }
            }
        });
    };

});

app.controller('Contact', function ($scope, $http, $window, pageService) {

    $scope.btnModalSubmitText = 'บันทึก';
    $scope.btnCFormSubmitText = 'ส่งข้อความ';
    $scope.Data = [];
    $scope.CForm = { Name: '', Email: '', Subject: '', Message: '' };

    function setGMap() {
        if ($('.google-map').length) {
            var map;
            map = new GMaps({
                div: '#contact-google-map',
                scrollwheel: false,
                lat: $scope.Data.Latitude,
                lng: $scope.Data.Longitude,
                zoom: 16
            });
            map.addMarker({
                icon: 'Content/images/blue-map-marker.png',
                lat: $scope.Data.Latitude,
                lng: $scope.Data.Longitude,
                title: ''
            });
        };
    }

    $http.get("../Home/Contact_GetData").success(function (res) {
        $scope.Data = res;
        setGMap();
    });

    $scope.btnEditClick = function () {
        $scope.Form = $scope.Data;
        $('#modalContact').modal('show');
    };

    $scope.btnModalSubmitClick = function () {
        if ($scope.Form.CompName === '') {
            pageService.alertWarning('โปรดระบุชื่อบริษัท');
        }
        else if ($scope.Form.Address_1 === '') {
            pageService.alertWarning('โปรดระบุที่อยู่ 1');
        }
        else if ($scope.Form.Telephone === '') {
            pageService.alertWarning('โปรดระบุโทรศัพท์');
        }
        else if ($scope.Form.Email === '') {
            pageService.alertWarning('โปรดระบุอีเมล์');
        }
        else if (!pageService.isEmail($scope.Form.Email)) {
            pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
        }
        else if ($scope.Form.CompName === '') {
            pageService.alertWarning('โปรดระบุ');
        }
        else if ($scope.Form.OfficeTime_1 === '') {
            pageService.alertWarning('โปรดระบุวันเวลาทำการ 1');
        }
        else if ($scope.Form.Latitude === '') {
            pageService.alertWarning('โปรดระบุละติจูด');
        }
        else if ($scope.Form.Longitude === '') {
            pageService.alertWarning('โปรดระบุลองจิจูด');
        }
        else {
            $scope.btnModalSubmitText = 'กำลังบันทึก';
            $http({
                method: "post",
                url: "../Home/Contact_Submit",
                data: { model: $scope.Form }
            }).success(function (data) {
                if (pageService.checkInSession(data)) {
                    $('#modalContact').modal('hide');
                    $scope.btnModalSubmitText = 'บันทึก';
                    if (data.Action) {
                        pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                        $scope.Data = $scope.Form;
                        setGMap();
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

    $scope.btnContFormSubmit = function () {
        if ($scope.CForm.Name === '') {
            pageService.alertWarning('โปรดระบุชื่อ-นามสกุล');
        }
        else if ($scope.CForm.Email === '') {
            pageService.alertWarning('โปรดระบุอีเมล์');
        }
        else if (!pageService.isEmail($scope.CForm.Email)) {
            pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
        }
        else if ($scope.CForm.Subject === '') {
            pageService.alertWarning('โปรดระบุชื่อเรื่อง');
        }
        else if ($scope.CForm.Message === '') {
            pageService.alertWarning('โปรดระบุข้อความ');
        }
        else {
            $scope.btnCFormSubmitText = 'กำลังส่งข้อความ';
            $http({
                method: "post",
                url: "../Home/Contact_SendForm",
                data: { name: $scope.CForm.Name, email: $scope.CForm.Email, subject: $scope.CForm.Subject, message: $scope.CForm.Message }
            }).success(function (data) {
                $scope.btnCFormSubmitText = 'ส่งข้อความ';
                if (data.Action) {
                    $scope.CForm = { Name: '', Email: '', Subject: '', Message: '' };
                    pageService.alertSendSuccess('คุณได้ทำการส่งข้อความเรียบร้อยแล้ว');
                }
                else {
                    if (data.Message === 'err1') {
                        pageService.alertError('ไม่สามารถส่งข้อความได้ในขณะนี้');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

});

app.controller('ContactFooter', function ($scope, $http, $window, pageService) {

    $scope.btnFormSubmitText = 'ส่งข้อมูลหาเรา';
    $scope.Form = { Name: '', Email: '', Mobile: '' };


    $scope.btnFormSubmit = function () {
        if ($scope.Form.Name === '') {
            pageService.alertWarning('โปรดระบุชื่อ-นามสกุล');
        }
        else if ($scope.Form.Mobile === '') {
            pageService.alertWarning('โปรดระบุเบอร์มือถือ');
        }
        else if ($scope.Form.Email !== '' && !pageService.isEmail($scope.Form.Email)) {
            pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
        }
        else {
            $scope.btnCFormSubmitText = 'กำลังส่งข้อมูล';
            $http({
                method: "post",
                url: "../Home/Contact_SendMail",
                data: { name: $scope.Form.Name, email: $scope.Form.Email, mobile: $scope.Form.Mobile }
            }).success(function (data) {
                $scope.btnCFormSubmitText = 'ส่งข้อมูลหาเรา';
                if (data.Action) {
                    $scope.Form = { Name: '', Email: '', Mobile: '' };
                    pageService.alertSendSuccess('คุณได้ทำการส่งข้อมูลเรียบร้อยแล้ว');
                }
                else {
                    if (data.Message === 'err1') {
                        pageService.alertError('ไม่สามารถส่งข้อมูลได้ในขณะนี้');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };


});

app.controller('PageFooter', function ($scope, $http, $window, pageService) {

    $http.get("../Home/Contact_GetData").success(function (res) {
        $scope.CompData = res;
    });

    $http.get("../Data/GetNews?count=3")
        .success(function (data) {
            $scope.NewsList = data;
        });

    $scope.Regex = function (html) {
        return pageService.setRegex(html);
    };

});

app.controller('WA_Login', function ($scope, $http, $window, pageService) {

    $scope.Username = '';
    $scope.Password = '';
    $scope.btnSubmitText = 'เข้าสู่ระบบ';

    $scope.formSubmit = function () {
        if ($scope.Username === '') {
            pageService.alertWarning('โปรดระบุรหัสผู้ใช้');
        }
        else if ($scope.Password === '') {
            pageService.alertWarning('โปรดระบุรหัสผ่าน');
        }
        else {
            $scope.btnSubmitText = 'กำลังตรวจสอบ';
            $http({
                method: "post",
                url: "Login_Submit",
                data: { username: $scope.Username, password: $scope.Password }
            }).success(function (data) {
                if (data.Action) {
                    $window.location.href = '../../';
                }
                else {
                    $scope.btnSubmitText = 'เข้าสู่ระบบ';
                    if (data.Message === 'err1') {
                        pageService.alertError('อีเมล์หรือรหัสผ่านไม่ถูกต้อง');
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

});

app.controller('WA_WhyMake', function ($scope, $http, $window, pageService) {

    $scope.btnFHDSubmitText = 'บันทึกหัวข้อ';
    $scope.btnFCTSubmitText = 'บันทึกเนื้อหา';

    var slimOption = {
        label: 'คลิ๊กเลือกรูปภาพ',
        ratio: '77:71',
        size: { width: 154, height: 142 },
        minSize: { width: 154, height: 142 }
    };

    function slimCreate(pic) {
        $('#slimCTFormPicture').remove();
        var data = '<div id="slimCTFormPicture">';
        if (pic !== '') { data += '<img src="../../' + pic + '" alt="">'; }
        data += '<input type="file" name="CTForm_Picture" /></div>';
        $("#divCTFormPicture").append(data);
        $('#slimCTFormPicture').slim(slimOption);
    }

    $http.get("../Data/GetWhyMakeHeader")
        .success(function (data) { $scope.DataHD = data[0]; });

    $scope.formDataHDSubmit = function () {
        $scope.btnFHDSubmitText = 'กำลังบันทึก';
        $http({
            method: "post",
            url: "WhyMake_HeaderSubmit",
            data: { textNormal: $scope.DataHD.TextNormal, textLarge: $scope.DataHD.TextLarge }
        }).success(function (data) {
            if (pageService.checkInSession(data)) {
                $scope.btnFHDSubmitText = 'บันทึกหัวข้อ';
                if (data.Action) {
                    pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                }
                else {
                    pageService.alertError(data.Message);
                }
            }
        });
    };


    function getDataContent() {
        $http.get("../Data/GetWhyMakeContent")
            .success(function (data) {
                $scope.DataContList = data;
            });
    }

    getDataContent();

    $scope.btnCTAddClick = function () {
        $scope.CTForm = { FormType: 'add', RowID: 0, TextHeader: '', TextContent: '', Picture: '' };
        slimCreate('');
        $('#modalWhyMakeCont').modal('show');
    };

    $scope.btnCTEditClick = function (id, head, cont, pic) {
        $scope.CTForm = { FormType: 'edit', RowID: id, TextHeader: head, TextContent: cont, Picture: pic };
        slimCreate(pic);
        $('#modalWhyMakeCont').modal('show');
    };

    $scope.btnCTDelClick = function (id) {
        pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', function (isConfirmed) {
            if (isConfirmed) {
                $http({
                    method: "post",
                    url: "WhyMake_ContentDel",
                    data: { row: id }
                }).success(function (data) {
                    if (pageService.checkInSession(data)) {
                        if (data.Action) {
                            getDataContent();
                        }
                        else {
                            pageService.alertError(data.Message);
                        }
                    }
                }).error(function (data, status) {
                    pageService.alertError(status);
                });
            }
        });
    };

    $scope.btnFCTSubmitClick = function () {
        if ($scope.CTForm.TextHeader === '') {
            pageService.alertWarning('คุณยังไม่ได้ระบุหัวข้อ');
        }
        else if ($scope.CTForm.TextContent === '') {
            pageService.alertWarning('คุณยังไม่ได้ระบุเนื้อหา');
        }
        else {
            $scope.btnFCTSubmitText = 'กำลังบันทึก';
            $http({
                method: "post",
                url: "WhyMake_ContentSubmit",
                data: { formType: $scope.CTForm.FormType, rowID: $scope.CTForm.RowID, textHeader: $scope.CTForm.TextHeader, textContent: $scope.CTForm.TextContent, picture: $('input[name=CTForm_Picture]').val() }
            }).success(function (data) {
                if (pageService.checkInSession(data)) {
                    $('#modalWhyMakeCont').modal('hide');
                    $scope.btnFCTSubmitText = 'บันทึกเนื้อหา';
                    if (data.Action) {
                        pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                        getDataContent();
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

});

app.controller('WA_InsureComp', function ($scope, $http, $window, pageService) {

    $scope.btnModalSubmitText = 'บันทึก';

    function getInsCompData() {
        $http.get("../Data/GetInsCompany").success(function (data) { $scope.DataList = data; });
    }

    getInsCompData();

    var slimOption = {
        label: 'คลิ๊กเลือกรูปภาพ',
        ratio: '34:25',
        size: { width: 170, height: 125 },
        minSize: { width: 170, height: 125 }
    };

    function slimCreate() {
        $('#slimInsCompPicture').remove();
        var data = '<div id="slimInsCompPicture">';
        data += '<input type="file" name="InsCompPicture" /></div>';
        $("#divInsCompPicture").append(data);
        $('#slimInsCompPicture').slim(slimOption);
    }

    $scope.btnAddClick = function () {
        slimCreate();
        $('#modalInsComp').modal('show');
    };

    $scope.btnDelClick = function (id) {
        pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', function (isConfirmed) {
            if (isConfirmed) {
                $http({
                    method: "post",
                    url: "InsureCompany_Delete",
                    data: { row: id }
                }).success(function (data) {
                    if (pageService.checkInSession(data)) {
                        if (data.Action) {
                            getInsCompData();
                        }
                        else {
                            pageService.alertError(data.Message);
                        }
                    }
                }).error(function (data, status) {
                    pageService.alertError(status);
                });
            }
        });
    };

    $scope.btnModalSubmitClick = function () {
        var picture = $('input[name=InsCompPicture]').val();
        if (picture === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกรูปภาพ');
        }
        else {
            $scope.btnModalSubmitText = 'กำลังบันทึก';
            $http({
                method: "post",
                url: "InsureCompany_Submit",
                data: { picture: picture }
            }).success(function (data) {
                if (pageService.checkInSession(data)) {
                    $('#modalInsComp').modal('hide');
                    $scope.btnModalSubmitText = 'บันทึก';
                    if (data.Action) {
                        pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                        getInsCompData();
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

});

app.controller('WA_SlideHome', function ($scope, $http, $window, pageService) {

    $scope.btnModalSubmitText = 'บันทึก';

    function getSlideHomeData() {
        $http.get("../Data/GetSlideHome").success(function (data) { $scope.DataList = data; });
    }

    getSlideHomeData();

    var slimOption = {
        label: 'คลิ๊กเลือกรูปภาพ',
        ratio: '1920:763',
        size: { width: 1920, height: 763 },
        minSize: { width: 800, height: 318 }
    };

    function slimCreate(pic) {
        $('#slimSlideHomePic').remove();
        var data = '<div id="slimSlideHomePic">';
        if (pic !== '') { data += '<img src="../../' + pic + '" alt="">'; }
        data += '<input type="file" name="SlideHomePic" /></div>';
        $("#divSlideHomePic").append(data);
        $('#slimSlideHomePic').slim(slimOption);
    }

    $scope.btnAddClick = function () {
        slimCreate('');
        $scope.Form = { FormType: 'add', RowID: 0, HeadText1: '', HeadText2: '', DetailText1: '', DetailText2: '' };
        $('#modalSlideHome').modal('show');
    };

    $scope.btnEditClick = function (id) {
        var data = $scope.DataList;
        for (i = 0; i < data.length; i++) {
            if (data[i].RowID === id) {
                slimCreate(data[i].SlidePic);
                $scope.Form = { FormType: 'edit', RowID: data[i].RowID, HeadText1: data[i].SlideHeadText_1, HeadText2: data[i].SlideHeadText_2, DetailText1: data[i].SlideDetailText_1, DetailText2: data[i].SlideDetailText_2 };
                break;
            }
        }
        $('#modalSlideHome').modal('show');
    };

    $scope.btnDelClick = function (id) {
        pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', function (isConfirmed) {
            if (isConfirmed) {
                $http({
                    method: "post",
                    url: "SlideHome_Delete",
                    data: { row: id }
                }).success(function (data) {
                    if (pageService.checkInSession(data)) {
                        if (data.Action) {
                            getSlideHomeData();
                        }
                        else {
                            pageService.alertError(data.Message);
                        }
                    }
                }).error(function (data, status) {
                    pageService.alertError(status);
                });
            }
        });
    };

    $scope.btnModalSubmitClick = function () {
        var picture = $('input[name=SlideHomePic]').val();
        if (picture === '') {
            pageService.alertWarning('คุณยังไม่ได้เลือกรูปภาพ');
        }
        else {
            $scope.btnModalSubmitText = 'กำลังบันทึก';
            $http({
                method: "post",
                url: "SlideHome_Submit",
                data: { formType: $scope.Form.FormType, rowID: $scope.Form.RowID, headText1: $scope.Form.HeadText1, headText2: $scope.Form.HeadText2, detailText1: $scope.Form.DetailText1, detailText2: $scope.Form.DetailText2, picture: picture }
            }).success(function (data) {
                if (pageService.checkInSession(data)) {
                    $('#modalSlideHome').modal('hide');
                    $scope.btnModalSubmitText = 'บันทึก';
                    if (data.Action) {
                        pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                        getSlideHomeData();
                    }
                    else {
                        pageService.alertError(data.Message);
                    }
                }
            });
        }
    };

});

app.controller('MigrationLoginCtrl', function ($scope, $http, $window, pageService) {
    $scope.Password = '';
    $scope.BtnSubmitText = 'เข้าสู่ระบบ';

    $scope.formSubmit = function () {
        if ($scope.Password === '') {
            pageService.alertWarning('โปรดระบุรหัสผ่าน');
        } else {
            $scope.BtnSubmitText = 'กำลังตรวจสอบ';
            $http({
                method: 'POST',
                url: '/Migration/ValidatePassword',
                data: { password: $scope.Password }
            }).success(function (data) {
                if (data.success) {
                    $window.location.href = '/Migration/Dashboard';
                } else {
                    $scope.BtnSubmitText = 'เข้าสู่ระบบ';
                    pageService.alertError(data.message || 'รหัสผ่านไม่ถูกต้อง');
                }
            }).error(function () {
                $scope.BtnSubmitText = 'เข้าสู่ระบบ';
                pageService.alertError('เกิดข้อผิดพลาด กรุณาลองใหม่');
            });
        }
    };
});

app.controller('MigrationDashboardCtrl', function ($scope, $http, pageService) {
    $scope.running = false;
    $scope.message = '';
    $scope.success = false;
    $scope.applied = [];
    $scope.errors = [];

    $scope.runMigrations = function () {
        $scope.running = true;
        $scope.message = '';
        $scope.success = false;
        $scope.applied = [];
        $scope.errors = [];
        $http({
            method: 'POST',
            url: '/Migration/RunMigrations'
        }).success(function (data) {
            $scope.running = false;
            $scope.success = data.success;
            $scope.applied = data.applied || [];
            $scope.errors = data.errors || [];
            if (data.success) {
                $scope.message = $scope.applied.length > 0
                    ? 'รัน Migration สำเร็จ ' + $scope.applied.length + ' ไฟล์'
                    : 'ไม่มีสคริปต์ที่ค้างอยู่ (รันครบแล้ว)';
            } else {
                $scope.message = data.message || 'เกิดข้อผิดพลาด';
            }
        }).error(function () {
            $scope.running = false;
            $scope.success = false;
            $scope.message = 'เกิดข้อผิดพลาดในการเชื่อมต่อ';
            pageService.alertError('เกิดข้อผิดพลาด กรุณาลองใหม่');
        });
    };
});

app.controller('MemLogin', function ($scope, $http, $window, pageService) {
    $scope.Email = '';
    $scope.Password = '';
    $scope.BtnSubmitText = 'เข้าสู่ระบบ';

    $scope.formSubmit = function () {
        if ($scope.Email === '') {
            pageService.alertWarning('โปรดระบุรหัสผู้ใช้');
        }
        else if ($scope.Password === '') {
            pageService.alertWarning('โปรดระบุรหัสผ่าน');
        }
        else {
            $scope.BtnSubmitText = 'กำลังตรวจสอบ';
            $http({
                method: "post",
                url: "Login_Submit",
                data: { email: $scope.Email, password: $scope.Password }
            }).success(function (data) {
                if (data.Action) {
                    $window.location.href = '../#check_prem';
                }
                else {
                    $scope.BtnSubmitText = 'เข้าสู่ระบบ';
                    pageService.alertError(data.Message);
                }
            });
        }
    };

});

app.controller('MemRegister', function ($scope, $http, $window, pageService) {
    $scope.FullName = '';
    $scope.Email = '';
    $scope.Password = '';
    $scope.ConfPassword = '';
    $scope.BtnSubmitText = 'สมัครสมาชิก';

    $scope.formSubmit = function () {
        if ($scope.FullName === '') {
            pageService.alertWarning('โปรดระบุชื่อ-นามสกุล');
        }
        else if ($scope.Email === '') {
            pageService.alertWarning('โปรดระบุอีเมล์');
        }
        else if (!pageService.isEmail($scope.Email)) {
            pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
        }
        else if ($scope.Password === '') {
            pageService.alertWarning('โปรดระบุรหัสผ่าน');
        }
        else if ($scope.Password !== $scope.ConfPassword) {
            pageService.alertWarning('โปรดระบุยืนยันรหัสผ่านให้ถูกต้อง');
        }
        else {
            $scope.BtnSubmitText = 'กำลังสมัคร';
            $http({
                method: "post",
                url: "Register_Submit",
                data: { fullname: $scope.FullName, email: $scope.Email, password: $scope.Password }
            }).success(function (data) {
                $scope.BtnSubmitText = 'สมัครสมาชิก';
                if (data.Action) {
                    pageService.alertSaveSuccess('คุณได้ทำการสมัครสมาชิกเรียบร้อยแล้ว', '#/login');
                }
                else {
                    if (data.Message === 'err1') { pageService.alertError('อีเมล์นี้ถูกนำมาใช้งานในระบบแล้ว กรุณาเปลี่ยนใหม่'); }
                    else { pageService.alertError(data.Message); }
                }
            });
        }
    };

});

app.controller('MemForget', function ($scope, $http, $window, pageService) {

    $scope.Email = '';
    $scope.BtnSubmitText = 'ส่งรหัสผ่าน';

    $scope.formSubmit = function () {
        if ($scope.Email === '') {
            pageService.alertWarning('โปรดระบุอีเมล์');
        }
        else if (!pageService.isEmail($scope.Email)) {
            pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
        }
        else {
            $scope.BtnSubmitText = 'กำลังส่งรหัสผ่าน';
            $http({
                method: "post",
                url: "Forget_Submit",
                data: { email: $scope.Email }
            }).success(function (data) {
                $scope.BtnSubmitText = 'ส่งรหัสผ่าน';
                if (data.Action) {
                    pageService.alertSaveSuccess('ระบบได้ทำการส่งรหัสผ่านไปทางอีเมล์เรียบร้อยแล้ว', '#/login');
                }
                else {
                    if (data.Message === 'err1') { pageService.alertError('ไม่มีอีเมล์นี้อยู่ในระบบ กรุณาตรวจสอบใหม่อีกครั้ง'); }
                    else { pageService.alertError(data.Message); }
                }
            });
        }
    };
});

app.controller('MemProfile', function ($scope, $http, $window, pageService) {

    $scope.BtnSubmitText = 'บันทึกข้อมูล';
    $scope.Form = { FullName: '', Email: '', OldUser: '', OldPassw: '', NewUser: '', NewPassw: '' };

    $http.get("EditProfile_GetData")
        .success(function (res) {
            if (pageService.checkInSession(res)) {
                $scope.Form.FullName = res.Data.FullName;
                $scope.Form.Email = res.Data.Email;
                $scope.Form.OldUser = res.Data.UserName;
            }
        });

    //$scope.formSubmit = function () {
    //    if ($scope.Form.FullName === '') {
    //        pageService.alertWarning('โปรดระบุชื่อ-นามสกุล');
    //    }
    //    else if ($scope.Form.Email === '') {
    //        pageService.alertWarning('โปรดระบุอีเมล์');
    //    }
    //    else if (!pageService.isEmail($scope.Form.Email)) {
    //        pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
    //    }
    //    else if ($scope.Form.OldPassw === '') {
    //        pageService.alertWarning('โปรดระบุยืนยันรหัสผ่านเดิม');
    //    }
    //    else {
    //        $scope.BtnSubmitText = 'กำลังบันทึก';
    //        $http({
    //            method: "post",
    //            url: "EditProfile_Submit",
    //            data: {
    //                fullName: $scope.Form.FullName,
    //                email: $scope.Form.Email,
    //                oldPassw: $scope.Form.OldPassw,
    //                newUser: $scope.Form.NewUser,
    //                newPassw: $scope.Form.NewPassw,
    //            }
    //        }).success(function (data) {
    //            $scope.BtnSubmitText = 'บันทึกข้อมูล';
    //            if (pageService.checkInSession(data)) {
    //                if (data.Action) {
    //                    $scope.Form.OldUser = $scope.Form.NewUser;
    //                    $scope.Form.OldPassw = '';
    //                    $scope.Form.NewUser = '';
    //                    $scope.Form.NewPassw = '';
    //                    pageService.alertSuccess('บันทึกข้อมูลเรียบร้อยแล้ว');
    //                }
    //                else {
    //                    pageService.alertError(data.Message);
    //                }
    //            }
    //        });
    //    }
    //};
});

app.controller('MemOrder', function ($scope, $http, $window, pageService) {
    var fileKey = '';
    $scope.FileList = [];
    $scope.itemsPage = 10;
    $scope.currentPage = 1;
    $scope.textSearch = '';
    $scope.btnMailSubmitText = 'ส่งใบเสนอเบี้ย';
    // --

    $http.get("../CheckCar/Quotation_GetFormMail").success(function (res) {
        if (pageService.checkInSession(res)) {
            $scope.MailMaster = angular.copy(res.Data);
        }
    });

    $scope.isNumber = function (val) {
        return !isNaN(parseFloat(val.replace(',', '')));
    };

    $scope.getGridData = function () {
        $http({
            method: "post",
            url: "Order_GetData",
            data: { textSearch: $scope.textSearch, pageSize: $scope.itemsPage, pageNumber: $scope.currentPage }
        }).success(function (res) {
            pageService.checkInSession(res);
            $scope.OrderList = res.Data;
            $scope.totalItems = res.TotalCount;
        }).error(function (res, status) {
            pageService.alertError(status);
        });
    };

    $scope.getGridData();

    $scope.gridOptions = {
        showBorders: true,
        keyExpr: "PolOrderKey",
        bindingOptions: { dataSource: 'OrderList' },
        paging: {
            pageSize: 15
        },
        columnAutoWidth: true,
        showBorders: true,
        rowAlternationEnabled: true,
        rowAlternationInterval: 2,
        focusedRowEnabled: true,
        sorting: { mode: 'none' },
        columns: [
            { dataField: 'CreateDate', caption: 'สร้างรายการ' },
            {
                caption: 'ประเภทงาน',
                cellTemplate: function (container, options) {
                    container.append(options.data.JobType == '2' ? "Car to cash" : "Non Car to cash");
                }
            },
            { dataField: 'QNumPremium', caption: 'เลขที่ข้อเสนอ', },
            { dataField: 'PropId', caption: 'เลขที่ใบคำขอ' },
            { dataField: 'OrderStatusText', caption: 'สถานะ', },
            { dataField: 'CustName', caption: 'ชื่อผู้เอาประกัน', },
            { dataField: 'PolTypeAlias', caption: 'ประเภทกรมธรรม์', },
            { dataField: 'InsuredBranchName', caption: 'สาขา', },
            { dataField: 'SaleCode', caption: 'รหัสพนักงาน', },
            { dataField: 'OrderPrice', caption: 'ราคา (บาท)', format: '#,##0.00' },
            {
                caption: 'จัดการข้อมูล',
                cellTemplate: "cellManage"
            },
            //{
            //    caption: 'เอกสารแนบ',
            //    cellTemplate: "cellFile"
            //},
            {
                caption: 'ส่งอีเมล์',
                cellTemplate: "cellSendMail"
            },
        ]
    };

    $scope.btnViewClick = function (id) {
        $scope.DetailList = [];
        $('#modalView').modal('show');
        $http.get("Order_GetDetail?packid=" + id)
            .success(function (data) {
                $scope.DetailList = data;
            }).error(function (data, status) { });
    };

    $scope.btnEditOrder = function (id) {
        $window.location.href = '#/order-detail/edit/' + id;
    };

    $scope.btnDeleteOrder = function (id) {
        var html = '<div class="row">' +
            '<div class="col-sm-1"></div><div class="col-sm-10 text-danger"><p>** โปรดระบุเหตุผลในการยกเลิก **</P><textarea id="orderCancelRemark" class="form-control"></textarea></div><div class="col-sm-1"></div>' +
            '</div>';
        //pageService.alertHtml('ยืนยันยกเลิกรายการ', 'โปรดระบุเหตุผลในการยกเลิก', html);
        pageService.confirmHTML('ยืนยันยกเลิกรายการ', html, function (isConfirmed) {
            if (isConfirmed) {
                var remark = $('#orderCancelRemark').val();
                if (remark !== '' && remark !== null) {
                    $('#modalCancelOrder').modal('show');
                    $http({
                        method: "post",
                        url: "Order_Cancel",
                        data: { key: id, remark: remark }
                    }).success(function (data) {
                        if (pageService.checkInSession(data)) {
                            if (data.Action) {
                                $scope.getGridData();
                                $('#modalCancelOrder').modal('hide');
                                pageService.alertSendSuccess(data.Message);
                            }
                            else {
                                $('#modalCancelOrder').modal('hide');
                                pageService.alertError(data.Message);
                            }
                        }
                    }).error(function (data, status) { });
                }
                else {
                    $scope.btnDeleteOrder(id);
                }
            }
        });
    };

    $scope.btnAddPolicy = function (id) {
        pageService.confirm('ยืนยันรายการ', 'คุณต้องการออกกรมธรรม์ใบคำขอนี้ใช่หรือไม่ ?', function (isConfirmed) {
            if (isConfirmed) {
                $('#modalSendPolicy').modal('show');
                $http({
                    method: "post",
                    url: "Order_GetPolicy",
                    data: { key: id }
                }).success(function (res) {
                    if (pageService.checkInSession(res)) {
                        $('#modalSendPolicy').modal('hide');
                        if (res.Action) {
                            if (res.Url !== '') {
                                pageService.alertSendSuccess('คุณได้ทำการออกกรมธรรม์เรียบร้อยแล้ว');
                                //$window.open(res.Url);
                            }
                            else {
                                pageService.alertSendSuccess('คุณได้ทำรายการเรียบร้อยแล้ว ..\n' + res.Message);
                            }
                        }
                        else {
                            pageService.alertError(res.Message);
                        }
                    }
                }).error(function (res, status) { });
            }
        });
    };

    $scope.btnUploadFileClick = function (id, propId) {
        fileKey = id;
        $scope.FileList = [];
        $('#FulFileAttach').data('uploadifive').settings.formData = { 'key': fileKey, 'propId': propId }, $('#FulFileAttach').uploadifive('upload');
        $('#modalUpload').modal('show');
        getFileUpload();
    };

    $scope.setUploadFileComplete = function () {
        getFileUpload(fileKey);
        //$scope.getGridData();
        //$('#modalUpload').modal('hide');
    };

    $scope.btnDownloadClick = function (name, url) {
        pageService.saveFile(name,'../' + url);
    };

    $scope.btnFileDeleteClick = function (id) {
        pageService.confirm('ยืนยันรายการ', 'คุณต้องการลบไฟล์แนบนี้ใช่หรือไม่ ?', function (isConfirmed) {
            if (isConfirmed) {
                $http({
                    method: "post",
                    url: "Order_DeleteFile",
                    data: { key: id }
                }).success(function (res) {
                    //if (pageService.checkInSession(res)) {
                        if (res.Action) {
                            getFileUpload(fileKey);
                        }
                        else {
                            pageService.alertError(res.Message);
                        }
                    //}
                }).error(function (res, status) { });
            }
        });
    };

    function getFileUpload() {
        $http({
            method: "post",
            url: "Order_GetFiles",
            data: { key: fileKey }
        }).success(function (res) {
            if (pageService.checkInSession(res)) {
                $scope.FileList = res.Data;
            }
        }).error(function (res, status) { });
    }

    $scope.showAlert = function (text) { pageService.alertWarning(text); };

    $scope.btnSendMailClick = function (jobType, docno, key) {
        $scope.MailKey = key;
        $scope.MailDocNo = docno;
        $scope.MailJobType = jobType;
        $scope.btnMailSubmitText = (jobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา');
        $scope.Mail = angular.copy($scope.MailMaster);
        if (jobType === '2') {
            $scope.Mail.Subject = $scope.Mail.Subject.replace('ข้อเสนอ', 'ใบเสนอเบี้ย');
        }
        $('#sendMailModal').modal('show');
    };

    $scope.btnMailSubmit = function () {
        if ($scope.Mail.To === '' || $scope.Mail.To === null) {
            pageService.alertWarning('โปรดระบุอีเมล์ผู้รับ');
        }
        else if (!pageService.isEmail($scope.Mail.To)) {
            pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
        }
        else if ($scope.Mail.Subject === '') {
            pageService.alertWarning('โปรดระบุชื่อเรื่อง');
        }
        else {
            $scope.btnMailSubmitText = 'กำลังส่งข้อมูล';
            $http({
                method: "post",
                url: "Order_SendMail",
                data: {
                    id: $scope.MailKey,
                    jobType: $scope.MailJobType,
                    docNo: $scope.MailDocNo,
                    mailFrom: $scope.Mail.From,
                    mailTo: $scope.Mail.To,
                    mailSubject: $scope.Mail.Subject,
                    mailMessage: $scope.Mail.Message
                }
            }).success(function (res) {
                $scope.btnMailSubmitText = ($scope.MailJobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา');
                if (pageService.checkInSession(res)) {
                    if (res.Action) {
                        $scope.Send = angular.copy($scope.SendMaster);
                        $('#sendMailModal').modal('hide');
                        pageService.alertSendSuccess('คุณได้' + ($scope.MailJobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา') + 'เรียบร้อยแล้ว');
                    }
                    else { pageService.alertError(res.Message); }
                }
            });
        }
    };


});

app.controller('MemOrderDetail', function ($scope, $http, $routeParams, $window, $timeout, pageService, SweetAlert) {

    $scope.btnSaveText = 'บันทึกรายการ';
    $scope.IsDisable = $routeParams.formType !== 'edit';
    $scope.chbCopyAddress = false;
    $scope.InsuredTitleType = '1';
    $scope.InsuredTypeList = pageService.insuredTypeList;
    $scope.BenefitList = [];
    $scope.IsRegisteredProvLocked = false;
    $scope.CPCoverageMode = '1';
    $scope.CPCoverageDays = 0;
    $scope.VoluntaryCoverageDays = 0;
    $scope.VoluntaryCoverageLabel = '';
    $scope.IsCPPremiumPending = false;
    $scope.IsCPPremiumLoading = false;
    $scope.IsCPPremiumReady = false;
    $scope.CPPremiumError = '';
    $scope.CPDateError = '';
    $scope.CPConfirmSnapshot = null;
    var cpPremiumRequestId = 0;
    var voluntaryNetPremBase = 0;

    function formatCoverageDaysLabel(days) {
        var n = parseInt(days, 10) || 0;
        if (n <= 0) { return '0 วัน'; }
        var years = Math.round(n / 365);
        if (years >= 1 && Math.abs(n - (years * 365)) <= 1) {
            return n + ' วัน (' + years + ' ปี)';
        }
        return n + ' วัน';
    }

    function updateRegisteredProvLock() {
        $scope.IsRegisteredProvLocked = false;
        if (!$scope.Form || !$scope.CarProvinceList || !$scope.Form.IsEsanCampaign || !$scope.Form.RegisteredProvCd) {
            return;
        }
        var res = $scope.CarProvinceList.filter(function (el) { return (el.PrvShort === $scope.Form.RegisteredProvCd); });
        if (res.length > 0 && res[0].Region === 'ESAN') {
            $scope.IsRegisteredProvLocked = true;
        }
    }

    function getVoluntaryNetPrem() {
        return voluntaryNetPremBase || (parseFloat(String(($scope.Form && $scope.Form.CurrentTermAmt) || '').replace(/,/g, '')) || 0);
    }

    function updateNetPremTotal() {
        if (!$scope.Form) { return; }
        if (!$scope.Form.BuyCompulsory) {
            $scope.Form.NetPremTotal = getVoluntaryNetPrem();
            return;
        }
        var cp = parseFloat(String($scope.Form.CPNetPrem || '').replace(/,/g, '')) || 0;
        $scope.Form.NetPremTotal = getVoluntaryNetPrem() + cp;
    }

    function refreshCpPremiumFlags() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) {
            $scope.IsCPPremiumPending = false;
            return;
        }
        $scope.IsCPPremiumPending = $scope.IsCPPremiumLoading || !!$scope.CPDateError || !$scope.IsCPPremiumReady || !!$scope.CPPremiumError;
    }

    function syncCpDatesFromVoluntary() {
        if (!$scope.Form) { return; }
        $scope.Form.CPEffectiveDt = $scope.Form.EffectiveDt || '';
        $scope.Form.CPExpirationDt = $scope.Form.ExpirationDt || '';
    }

    function isCpSameAsVoluntary() {
        if (!$scope.Form) { return true; }
        var cpEff = pageService.parseAppDate($scope.Form.CPEffectiveDt);
        var cpExp = pageService.parseAppDate($scope.Form.CPExpirationDt);
        var volEff = pageService.parseAppDate($scope.Form.EffectiveDt);
        var volExp = pageService.parseAppDate($scope.Form.ExpirationDt);
        if (!cpEff || !cpExp || !volEff || !volExp) {
            return ($scope.Form.CPEffectiveDt || '') === ($scope.Form.EffectiveDt || '') &&
                ($scope.Form.CPExpirationDt || '') === ($scope.Form.ExpirationDt || '');
        }
        return cpEff.getTime() === volEff.getTime() && cpExp.getTime() === volExp.getTime();
    }

    function getCpCoverageDateError() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) { return ''; }
        var startDt = pageService.parseAppDate($scope.Form.CPEffectiveDt);
        var endDt = pageService.parseAppDate($scope.Form.CPExpirationDt);
        if (!startDt || !endDt) {
            return 'โปรดระบุวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ.';
        }
        var today = new Date();
        today.setHours(0, 0, 0, 0);
        var maxStart = new Date(today.getFullYear(), today.getMonth() + 6, today.getDate());
        if (startDt < today) {
            return 'วันเริ่มคุ้มครอง พ.ร.บ. ห้ามย้อนหลัง';
        }
        if (startDt > maxStart) {
            return 'วันเริ่มคุ้มครอง พ.ร.บ. เลือกได้ล่วงหน้าสูงสุด 6 เดือน';
        }
        if (endDt <= startDt) {
            return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องมากกว่าวันเริ่มต้น';
        }
        var maxEnd = new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate());
        if (endDt > maxEnd) {
            return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องไม่เกิน 2 ปีนับจากวันเริ่มคุ้มครอง';
        }
        return '';
    }

    function refreshCpCoverageState() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) {
            $scope.CPCoverageDays = 0;
            $scope.CPDateError = '';
            refreshCpPremiumFlags();
            return;
        }
        $scope.CPCoverageDays = pageService.getCoverageDays($scope.Form.CPEffectiveDt, $scope.Form.CPExpirationDt);
        $scope.CPDateError = getCpCoverageDateError();
        refreshCpPremiumFlags();
    }

    function applyStoredCpPremium() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) { return; }
        refreshCpCoverageState();
        // Show premium from OrderDetail_GetData; do not call GetCompulsoryPremium
        $scope.IsCPPremiumLoading = false;
        $scope.IsCPPremiumReady = !!String($scope.Form.CPNetPrem || '').replace(/,/g, '');
        $scope.CPPremiumError = '';
        $scope.IsCPPremiumPending = false;
        updateNetPremTotal();
        refreshCpPremiumFlags();
    }

    function requestCpPremium() {
        if (!$scope.Form || !$scope.Form.BuyCompulsory) { return; }
        if ($scope.IsDisable) {
            // View mode: show stored premium; do not re-call GetCoverage
            applyStoredCpPremium();
            return;
        }
        refreshCpCoverageState();
        if ($scope.CPDateError) {
            $scope.IsCPPremiumReady = false;
            $scope.CPPremiumError = $scope.CPDateError;
            $scope.Form.CPNetPrem = '';
            updateNetPremTotal();
            refreshCpPremiumFlags();
            return;
        }

        var reqId = ++cpPremiumRequestId;
        $scope.IsCPPremiumLoading = true;
        $scope.IsCPPremiumReady = false;
        $scope.CPPremiumError = '';
        refreshCpPremiumFlags();

        $http({
            method: "post",
            url: "../Member/OrderDetail_GetCompulsoryPremium",
            data: {
                id: $routeParams.id,
                effectiveDt: $scope.Form.CPEffectiveDt,
                expirationDt: $scope.Form.CPExpirationDt
            }
        }).success(function (data) {
            if (reqId !== cpPremiumRequestId) { return; }
            $scope.IsCPPremiumLoading = false;
            if (pageService.checkInSession(data) && data.Action) {
                $scope.Form.CPNetPrem = data.CPNetPrem;
                $scope.IsCPPremiumReady = true;
                $scope.CPPremiumError = '';
                updateNetPremTotal();
            }
            else {
                $scope.IsCPPremiumReady = false;
                $scope.CPPremiumError = (data && data.Message) ? data.Message : "คำนวณเบี้ย พ.ร.บ. ไม่สำเร็จ";
                $scope.Form.CPNetPrem = '';
                updateNetPremTotal();
                pageService.alertWarning($scope.CPPremiumError);
            }
            refreshCpPremiumFlags();
        }).error(function () {
            if (reqId !== cpPremiumRequestId) { return; }
            $scope.IsCPPremiumLoading = false;
            $scope.IsCPPremiumReady = false;
            $scope.CPPremiumError = "ไม่สามารถคำนวณเบี้ย พ.ร.บ. ได้ในขณะนี้";
            $scope.Form.CPNetPrem = '';
            updateNetPremTotal();
            refreshCpPremiumFlags();
            pageService.alertWarning($scope.CPPremiumError);
        });
    }

    function initCpDatePickers() {
        $timeout(function () {
            var $eff = $('.datepicker-cpeffdate');
            var $exp = $('.datepicker-cpexpdate');
            if ($eff.length === 0) { return; }
            try { $eff.datepicker('destroy'); } catch (e1) { }
            try { $exp.datepicker('destroy'); } catch (e2) { }
            var common = {
                dateFormat: 'dd/mm/yy',
                isBuddhist: true,
                changeMonth: true,
                changeYear: true,
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.'],
                beforeShow: function () {
                    setTimeout(function () { $('.ui-datepicker').css('z-index', 99990); }, 0);
                }
            };
            $eff.datepicker($.extend({}, common, {
                minDate: 0,
                maxDate: '+6m',
                onSelect: function (dateText) {
                    $scope.$apply(function () {
                        $scope.Form.CPEffectiveDt = dateText;
                        $scope.Form_CPEffectiveDt_Change();
                    });
                }
            }));
            var startDt = pageService.parseAppDate($scope.Form.CPEffectiveDt);
            var minExp = startDt ? new Date(startDt.getFullYear(), startDt.getMonth(), startDt.getDate() + 1) : 1;
            var maxExp = startDt ? new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate()) : '+2y';
            $exp.datepicker($.extend({}, common, {
                minDate: minExp,
                maxDate: maxExp,
                onSelect: function (dateText) {
                    $scope.$apply(function () {
                        $scope.Form.CPExpirationDt = dateText;
                        $scope.Form_CPExpirationDt_Change();
                    });
                }
            }));
        }, 0);
    }

    function initCpCoverageFromForm() {
        if (!$scope.Form) { return; }
        voluntaryNetPremBase = parseFloat(String($scope.Form.CurrentTermAmt || '').replace(/,/g, '')) || 0;
        if (!$scope.Form.BuyCompulsory) {
            $scope.CPCoverageMode = '1';
            $scope.CPCoverageDays = 0;
            $scope.IsCPPremiumPending = false;
            $scope.IsCPPremiumLoading = false;
            $scope.IsCPPremiumReady = false;
            $scope.CPPremiumError = '';
            $scope.CPDateError = '';
            updateNetPremTotal();
            return;
        }
        if (!$scope.Form.CPEffectiveDt && !$scope.Form.CPExpirationDt) {
            $scope.CPCoverageMode = '1';
            syncCpDatesFromVoluntary();
        }
        else if (isCpSameAsVoluntary()) {
            $scope.CPCoverageMode = '1';
        }
        else {
            $scope.CPCoverageMode = '2';
            if (!$scope.IsDisable) {
                initCpDatePickers();
            }
        }
        applyStoredCpPremium();
    }

    $http.get("../Data/GetPrefix").success(function (data) { $scope.PrefixList = data; });
    $http.get("../Data/GetOccupation").success(function (data) { $scope.OccupationList = data; });
    $http.get("../Data/GetNationality").success(function (data) { $scope.NationalityList = data; });
    $http.get("../Data/GetProvince").success(function (data) { $scope.ProvinceList = data; });
    $http.get("../Data/GetCarProvince").success(function (data) {
        $scope.CarProvinceList = data;
        updateRegisteredProvLock();
    });
    $http.get("../Data/GetBenefit").success(function (data) { $scope.BenefitList = data; });


    $http.get("../Member/OrderDetail_GetData?id=" + $routeParams.id)
        .success(function (res) {
            $scope.Form = res;
            if ($routeParams.formType === 'edit') {
                $scope.IsDisable = !res.IsEdit;
                $scope.Form.IsAccept = 'N';
            }
            updateRegisteredProvLock();
            // --
            formGetDistrict();
            formGetSubDistrict();
            formGetZipcode();
            formGetContDistrict();
            formGetContSubDistrict();
            formGetContZipcode();
            formGetWorkDistrict();
            formGetWorkSubDistrict();
            formGetWorkZipcode();
            formDriver1GetDistrict();
            formDriver1GetSubDistrict();
            formDriver1GetZipcode();
            formDriver2GetDistrict();
            formDriver2GetSubDistrict();
            formDriver2GetZipcode();
            // $scope.Form_SendImageDate_Change();
            if (typeof window.initSendImageDatePicker === 'function') {
                $timeout(window.initSendImageDatePicker, 0);
            }
            initCpCoverageFromForm();
            //if ($scope.Form.BuyCompulsory) { $scope.IsDisable = true; }
        });


    $scope.btnPrintApplicationClick = function () {
        $window.open('../Reports/Preview.aspx?report=application&jobtype=' + $scope.Form.JobType + '&id=' + $routeParams.id);
    };


    $scope.Form_EffectiveDt_Change = function () {
        $http.get("../Data/GetExpirationDate?date=" + $scope.Form.EffectiveDt).success(function (data) {
            $scope.Form.ExpirationDt = data;
            if ($scope.Form.BuyCompulsory && $scope.CPCoverageMode === '1') {
                syncCpDatesFromVoluntary();
                requestCpPremium();
            }
            else {
                refreshCpCoverageState();
            }
        });
    };

    $scope.Form_CPCoverageModeChange = function (mode) {
        if (!$scope.Form || !$scope.Form.BuyCompulsory || $scope.IsDisable) { return; }
        $scope.CPCoverageMode = mode || $scope.CPCoverageMode;
        if ($scope.CPCoverageMode === '1') {
            syncCpDatesFromVoluntary();
        }
        else {
            if (!$scope.Form.CPEffectiveDt || !$scope.Form.CPExpirationDt) {
                syncCpDatesFromVoluntary();
            }
            initCpDatePickers();
        }
        requestCpPremium();
    };

    $scope.Form_CPEffectiveDt_Change = function () {
        var startDt = pageService.parseAppDate($scope.Form.CPEffectiveDt);
        var endDt = pageService.parseAppDate($scope.Form.CPExpirationDt);
        if (startDt) {
            var maxEnd = new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate());
            if (!endDt || endDt <= startDt || endDt > maxEnd) {
                $http.get("../Data/GetExpirationDate?date=" + $scope.Form.CPEffectiveDt).success(function (data) {
                    $scope.Form.CPExpirationDt = data;
                    initCpDatePickers();
                    requestCpPremium();
                });
                return;
            }
        }
        initCpDatePickers();
        requestCpPremium();
    };

    $scope.Form_CPExpirationDt_Change = function () {
        requestCpPremium();
    };

    $scope.Form_InsuredTitleChange = function () {
        var res = pageService.titlePersonData.filter(function (el) { return el === $scope.Form.InsuredTitle; });
        $scope.InsuredTitleType = res.length.toString();
        if (($scope.InsuredTitleType === '0' && $scope.Form.InsuredType !== '2') || ($scope.InsuredTitleType === '1' && $scope.Form.InsuredType === '2')) { $scope.Form.InsuredType = ''; }
    };

    $scope.Form_BirthDtChange = function () {
        var age = '';
        if (pageService.isDateFormat($scope.Form.BirthDt)) {
            var birthArr = $scope.Form.BirthDt.split("/");
            var birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
            age = pageService.getAge(birthday, new Date()).years;
        }
        $scope.Form.Age = age;
    };

    $scope.Form_NationalityIDChange = function () {
        $scope.Form.NationalityName = '';
        if ($scope.Form.NationalityID !== '') {
            var res = $scope.NationalityList.filter(function (el) { return (el.Code === $scope.Form.NationalityID); });
            if (res.length > 0) {
                $scope.Form.NationalityName = res[0].Name;
            }
        }
    };

    $scope.Form_OccupationIDChange = function () {
        $scope.Form.OccupationName = '';
        $scope.Form.OccupationDesc = '';
        if ($scope.Form.OccupationID !== '') {
            var res = $scope.OccupationList.filter(function (el) { return (el.ID === $scope.Form.OccupationID); });
            if (res.length > 0) {
                $scope.Form.OccupationName = res[0].Name;
                $scope.Form.OccupationDesc = res[0].Desc;
            }
        }
    };

    $scope.Form_Driver1BirthDtChange = function () {
        var age = '';
        if (pageService.isDateFormat($scope.Form.Driver1_BirthDt)) {
            var birthArr = $scope.Form.Driver1_BirthDt.split("/");
            var birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
            age = pageService.getAge(birthday, new Date()).years;
        }
        $scope.Form.Driver1_Age = age;
    };

    $scope.Form_Driver1_OccupationIDChange = function () {
        $scope.Form.Driver1_OccupationName = '';
        if ($scope.Form.Driver1_OccupationID !== '') {
            var res = $scope.OccupationList.filter(function (el) { return (el.ID === $scope.Form.Driver1_OccupationID); });
            if (res.length > 0) {
                $scope.Form.Driver1_OccupationName = res[0].Name;
            }
        }
    };

    $scope.Form_Driver2BirthDtChange = function () {
        var age = '';
        if (pageService.isDateFormat($scope.Form.Driver2_BirthDt)) {
            var birthArr = $scope.Form.Driver2_BirthDt.split("/");
            var birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
            age = pageService.getAge(birthday, new Date()).years;
        }
        $scope.Form.Driver2_Age = age;
    };

    $scope.Form_Driver2_OccupationIDChange = function () {
        $scope.Form.Driver2_OccupationName = '';
        if ($scope.Form.Driver2_OccupationID !== '') {
            var res = $scope.OccupationList.filter(function (el) { return (el.ID === $scope.Form.Driver2_OccupationID); });
            if (res.length > 0) {
                $scope.Form.Driver2_OccupationName = res[0].Name;
            }
        }
    };

    $scope.chbCopyAddressChange = function () {
        if ($scope.chbCopyAddress === true) {
            $scope.Form.Cont_HouseNo = $scope.Form.HouseNo;
            $scope.Form.Cont_VillageName = $scope.Form.VillageName;
            $scope.Form.Cont_VillageNo = $scope.Form.VillageNo;
            $scope.Form.Cont_Lane = $scope.Form.Lane;
            $scope.Form.Cont_Road = $scope.Form.Road;
            $scope.Form.Cont_SubDistrict = $scope.Form.SubDistrict;
            $scope.Form.Cont_District = $scope.Form.District;
            $scope.Form.Cont_Province = $scope.Form.Province;
            $scope.Form.Cont_PostalCode = $scope.Form.PostalCode;
            $scope.Form.Cont_MobilePhone = $scope.Form.MobilePhoneNumber;
            $scope.Form.Cont_PhoneNumber = $scope.Form.PhoneNumber;
            $scope.Form.Cont_OfficePhone = $scope.Form.OfficePhoneNumber;
            $scope.Form.Cont_EmailAddr = $scope.Form.EmailAddr;
            formGetContDistrict();
            formGetContSubDistrict();
            formGetContZipcode();
        }
        else {
            $scope.Form.Cont_HouseNo = '';
            $scope.Form.Cont_VillageName = '';
            $scope.Form.Cont_VillageNo = '';
            $scope.Form.Cont_Lane = '';
            $scope.Form.Cont_Road = '';
            $scope.Form.Cont_SubDistrict = '';
            $scope.Form.Cont_District = '';
            $scope.Form.Cont_Province = '';
            $scope.Form.Cont_PostalCode = '';
            $scope.Form.Cont_MobilePhone = '';
            $scope.Form.Cont_PhoneNumber = '';
            $scope.Form.Cont_OfficePhone = '';
            $scope.Form.Cont_EmailAddr = '';
            $scope.DistrictList = [];
            $scope.SubDistrictList = [];
            $scope.PostalCodeList = [];
        }
    };

    // --
    $scope.DistrictList = [];
    $scope.SubDistrictList = [];
    $scope.PostalCodeList = [];

    $scope.Form_Province_Change = function () {
        $scope.Form.District = '';
        $scope.DistrictList = [];
        $scope.Form.SubDistrict = '';
        $scope.SubDistrictList = [];
        $scope.Form.PostalCode = '';
        $scope.PostalCodeList = [];
        if ($scope.Form.Province !== '') {
            formGetDistrict();
        }
    };

    function formGetDistrict() {
        if ($scope.Form.Province !== '') {
            //$http.get("../Data/GetDistrict?province=" + $scope.Form.Province).success(function (data) {
            //    $scope.DistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetDistrict",
                data: { province: $scope.Form.Province }
            }).success(function (data, status) {
                $scope.DistrictList = data;
            });
        }
    }

    $scope.Form_District_Change = function () {
        $scope.Form.SubDistrict = '';
        $scope.SubDistrictList = [];
        $scope.Form.PostalCode = '';
        $scope.PostalCodeList = [];
        if ($scope.Form.District !== '') {
            formGetSubDistrict();
        }
    };

    function formGetSubDistrict() {
        //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Province + "&district=" + $scope.Form.District).success(function (data) {
        //    $scope.SubDistrictList = data;
        //});
        $http({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: $scope.Form.Province, district: $scope.Form.District }
        }).success(function (data, status) {
            $scope.SubDistrictList = data;
        });
    }

    $scope.Form_SubDistrict_Change = function () {
        $scope.Form.PostalCode = '';
        $scope.PostalCodeList = [];
        if ($scope.Form.SubDistrict !== '') {
            formGetZipcode();
        }
    };

    function formGetZipcode() {
        //$http.get("../Data/GetZipcode?province=" + $scope.Form.Province + "&district=" + $scope.Form.District + "&subdist=" + $scope.Form.SubDistrict).success(function (data) {
        //    $scope.PostalCodeList = data;
        //    if (data.length === 1) {
        //        $scope.Form.PostalCode = data[0];
        //    }
        //});
        $http({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: $scope.Form.Province, district: $scope.Form.District, subdist: $scope.Form.SubDistrict }
        }).success(function (data, status) {
            $scope.PostalCodeList = data;
            if (data.length === 1) {
                $scope.Form.PostalCode = data[0];
            }
        });
    }

    // --
    $scope.ContDistrictList = [];
    $scope.ContSubDistrictList = [];
    $scope.ContPostalCodeList = [];

    $scope.Form_ContProvince_Change = function () {
        $scope.Form.Cont_District = '';
        $scope.ContDistrictList = [];
        $scope.Form.Cont_SubDistrict = '';
        $scope.ContSubDistrictList = [];
        $scope.Form.Cont_PostalCode = '';
        $scope.ContPostalCodeList = [];
        if ($scope.Form.Cont_Province !== '') {
            formGetContDistrict();
        }
    };

    function formGetContDistrict() {
        if ($scope.Form.Cont_Province !== '') {
            //$http.get("../Data/GetDistrict?province=" + $scope.Form.Cont_Province).success(function (data) {
            //    $scope.ContDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetDistrict",
                data: { province: $scope.Form.Cont_Province }
            }).success(function (data, status) {
                $scope.ContDistrictList = data;
            });
        }
    }

    $scope.Form_ContDistrict_Change = function () {
        $scope.Form.Cont_SubDistrict = '';
        $scope.ContSubDistrictList = [];
        $scope.Form.Cont_PostalCode = '';
        $scope.ContPostalCodeList = [];
        if ($scope.Form.Cont_District !== '') {
            formGetContSubDistrict();
        }
    };

    function formGetContSubDistrict() {
        //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Cont_Province + "&district=" + $scope.Form.Cont_District).success(function (data) {
        //    $scope.ContSubDistrictList = data;
        //});
        $http({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: $scope.Form.Cont_Province, district: $scope.Form.Cont_District }
        }).success(function (data, status) {
            $scope.ContSubDistrictList = data;
        });
    }

    $scope.Form_ContSubDistrict_Change = function () {
        $scope.Form.Cont_PostalCode = '';
        $scope.ContPostalCodeList = [];
        if ($scope.Form.Cont_SubDistrict !== '') {
            formGetContZipcode();
        }
    };

    function formGetContZipcode() {
        //$http.get("../Data/GetZipcode?province=" + $scope.Form.Cont_Province + "&district=" + $scope.Form.Cont_District + "&subdist=" + $scope.Form.Cont_SubDistrict).success(function (data) {
        //    $scope.ContPostalCodeList = data;
        //    if (data.length === 1) {
        //        $scope.Form.Cont_PostalCode = data[0];
        //    }
        //});
        $http({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: $scope.Form.Cont_Province, district: $scope.Form.Cont_District, subdist: $scope.Form.Cont_SubDistrict }
        }).success(function (data, status) {
            $scope.ContPostalCodeList = data;
            if (data.length === 1) {
                $scope.Form.Cont_PostalCode = data[0];
            }
        });
    }

    // --
    $scope.WorkDistrictList = [];
    $scope.WorkSubDistrictList = [];
    $scope.WorkPostalCodeList = [];
    $scope.BeneficiariesList = [];

    $scope.Form_WorkProvince_Change = function () {
        $scope.Form.Work_District = '';
        $scope.WorkDistrictList = [];
        $scope.Form.Work_SubDistrict = '';
        $scope.WorkSubDistrictList = [];
        $scope.Form.Work_PostalCode = '';
        $scope.WorkPostalCodeList = [];
        if ($scope.Form.Work_Province !== '') {
            formGetWorkDistrict();
        }
    };

    function formGetWorkDistrict() {
        if ($scope.Form.Work_Province !== '') {
            //$http.get("../Data/GetDistrict?province=" + $scope.Form.Work_Province).success(function (data) {
            //    $scope.WorkDistrictList = data;
            //});
            $http({
                method: "post",
                url: "../Data/GetDistrict",
                data: { province: $scope.Form.Work_Province }
            }).success(function (data, status) {
                $scope.WorkDistrictList = data;
            });
        }
    }

    $scope.Form_WorkDistrict_Change = function () {
        $scope.Form.Work_SubDistrict = '';
        $scope.WorkSubDistrictList = [];
        $scope.Form.Work_PostalCode = '';
        $scope.WorkPostalCodeList = [];
        if ($scope.Form.Work_District !== '') {
            formGetWorkSubDistrict();
        }
    };

    function formGetWorkSubDistrict() {
        //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Work_Province + "&district=" + $scope.Form.Work_District).success(function (data) {
        //    $scope.WorkSubDistrictList = data;
        //});
        $http({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: $scope.Form.Work_Province, district: $scope.Form.Work_District }
        }).success(function (data, status) {
            $scope.WorkSubDistrictList = data;
        });
    }

    $scope.Form_WorkSubDistrict_Change = function () {
        $scope.Form.Work_PostalCode = '';
        $scope.WorkPostalCodeList = [];
        if ($scope.Form.Work_SubDistrict !== '') {
            formGetWorkZipcode();
        }
    };

    $scope.Form_Registration_Blur = function () {
        if ($scope.Form.Registration !== '' && $scope.Form.Registration !== null) {
            $http({
                method: "post",
                url: "../Data/CheckCarRegistration",
                data: { license: $scope.Form.Registration }
            }).success(function (data, status) {
                if (!data) {
                    pageService.alertWarning("รูปแบบทะเบียนรถที่ถูกต้อง ควรเว้นวรรคตัวอย่างเช่น\n กก 8888, 1ก 8888, 1กก 8888 เป็นต้น");
                }
            });
        }
    };

    $scope.Form_RegisteredProvCd_Change = function () {
        $scope.Form.PrvId = 0;
        if ($scope.Form.RegisteredProvCd !== '') {
            var res = $scope.CarProvinceList.filter(function (el) { return (el.PrvShort === $scope.Form.RegisteredProvCd); });
            if (res.length > 0) {
                $scope.Form.PrvId = res[0].PrvId;
            }
        }
        updateRegisteredProvLock();
    };

    $scope.hideMorningContactTime = false;

    $scope.Form_SendImageDate_Change = function () {
        $scope.hideMorningContactTime = false;
        if ($scope.Form.SendImageDate !== '') {
            var dateImg = $scope.Form.SendImageDate.split("/");
            if (dateImg.length === 3) {
                var transactionDate = (typeof window.getSendImageTransactionDate === 'function')
                    ? window.getSendImageTransactionDate()
                    : new Date();
                var firstSelectableDate = new Date(transactionDate.getTime());
                firstSelectableDate.setHours(0, 0, 0, 0);
                firstSelectableDate.setDate(firstSelectableDate.getDate() + 1);
                var selectedDate = new Date(dateImg[1] + '/' + dateImg[0] + '/' + (parseInt(dateImg[2]) - 543));
                selectedDate.setHours(0, 0, 0, 0);
                if (selectedDate.getTime() === firstSelectableDate.getTime()) {
                    $scope.hideMorningContactTime = true;
                    // if ($scope.Form.ContactTime === "08.30 - 11.00") {
                    //     $scope.Form.ContactTime = "";
                    // }
                }
            }
        }
    };

    function formGetWorkZipcode() {
        //$http.get("../Data/GetZipcode?province=" + $scope.Form.Work_Province + "&district=" + $scope.Form.Work_District + "&subdist=" + $scope.Form.Work_SubDistrict).success(function (data) {
        //    $scope.WorkPostalCodeList = data;
        //    if (data.length === 1) {
        //        $scope.Form.Work_PostalCode = data[0];
        //    }
        //});
        $http({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: $scope.Form.Work_Province, district: $scope.Form.Work_District, subdist: $scope.Form.Work_SubDistrict }
        }).success(function (data, status) {
            $scope.WorkPostalCodeList = data;
            if (data.length === 1) {
                $scope.Form.Work_PostalCode = data[0];
            }
        });
    }


    // --
    $scope.Driver1DistrictList = [];
    $scope.Driver1SubDistrictList = [];
    $scope.Driver1PostalCodeList = [];

    $scope.Form_Driver1_Province_Change = function () {
        $scope.Form.Driver1_District = '';
        $scope.Driver1DistrictList = [];
        $scope.Form.Driver1_SubDistrict = '';
        $scope.Driver1SubDistrictList = [];
        $scope.Form.Driver1_PostalCode = '';
        $scope.Driver1PostalCodeList = [];
        if ($scope.Form.Driver1_Province !== '') {
            formDriver1GetDistrict();
        }
    };

    function formDriver1GetDistrict() {
        //$http.get("../Data/GetDistrict?province=" + $scope.Form.Driver1_Province).success(function (data) {
        //    $scope.Driver1DistrictList = data;
        //});
        $http({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: $scope.Form.Driver1_Province }
        }).success(function (data, status) {
            $scope.Driver1DistrictList = data;
        });
    }

    $scope.Form_Driver1_District_Change = function () {
        $scope.Form.Driver1_SubDistrict = '';
        $scope.Driver1SubDistrictList = [];
        $scope.Form.Driver1_PostalCode = '';
        $scope.Driver1PostalCodeList = [];
        if ($scope.Form.Driver1_District !== '') {
            formDriver1GetSubDistrict();
        }
    };

    function formDriver1GetSubDistrict() {
        //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Driver1_Province + "&district=" + $scope.Form.Driver1_District).success(function (data) {
        //    $scope.Driver1SubDistrictList = data;
        //});
        $http({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: $scope.Form.Driver1_Province, district: $scope.Form.Driver1_District }
        }).success(function (data, status) {
            $scope.Driver1SubDistrictList = data;
        });
    }

    $scope.Form_Driver1_SubDistrict_Change = function () {
        $scope.Form.Driver1_PostalCode = '';
        $scope.Driver1PostalCodeList = [];
        if ($scope.Form.Driver1_SubDistrict !== '') {
            formDriver1GetZipcode();
        }
    };

    function formDriver1GetZipcode() {
        //$http.get("../Data/GetZipcode?province=" + $scope.Form.Driver1_Province + "&district=" + $scope.Form.Driver1_District + "&subdist=" + $scope.Form.Driver1_SubDistrict).success(function (data) {
        //    $scope.Driver1PostalCodeList = data;
        //    if (data.length === 1) {
        //        $scope.Form.Driver1_PostalCode = data[0];
        //    }
        //});
        $http({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: $scope.Form.Driver1_Province, district: $scope.Form.Driver1_District, subdist: $scope.Form.Driver1_SubDistrict }
        }).success(function (data, status) {
            $scope.Driver1PostalCodeList = data;
            if (data.length === 1) {
                $scope.Form.Driver1_PostalCode = data[0];
            }
        });
    }

    // --
    $scope.Driver2DistrictList = [];
    $scope.Driver2SubDistrictList = [];
    $scope.Driver2PostalCodeList = [];

    $scope.Form_Driver2_Province_Change = function () {
        $scope.Form.Driver2_District = '';
        $scope.Driver2DistrictList = [];
        $scope.Form.Driver2_SubDistrict = '';
        $scope.Driver2SubDistrictList = [];
        $scope.Form.Driver2_PostalCode = '';
        $scope.Driver2PostalCodeList = [];
        if ($scope.Form.Driver2_Province !== '') {
            formDriver2GetDistrict();
        }
    };

    function formDriver2GetDistrict() {
        //$http.get("../Data/GetDistrict?province=" + $scope.Form.Driver2_Province).success(function (data) {
        //    $scope.Driver2DistrictList = data;
        //});
        $http({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: $scope.Form.Driver2_Province }
        }).success(function (data, status) {
            $scope.Driver2DistrictList = data;
        });
    }

    $scope.Form_Driver2_District_Change = function () {
        $scope.Form.Driver2_SubDistrict = '';
        $scope.Driver2SubDistrictList = [];
        $scope.Form.Driver2_PostalCode = '';
        $scope.Driver2PostalCodeList = [];
        if ($scope.Form.Driver2_District !== '') {
            formDriver2GetSubDistrict();
        }
    };

    function formDriver2GetSubDistrict() {
        //$http.get("../Data/GetSubDistrict?province=" + $scope.Form.Driver2_Province + "&district=" + $scope.Form.Driver2_District).success(function (data) {
        //    $scope.Driver2SubDistrictList = data;
        //});
        $http({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: $scope.Form.Driver2_Province, district: $scope.Form.Driver2_District }
        }).success(function (data, status) {
            $scope.Driver2SubDistrictList = data;
        });
    }

    $scope.Form_Driver2_SubDistrict_Change = function () {
        $scope.Form.Driver2_PostalCode = '';
        $scope.Driver2PostalCodeList = [];
        if ($scope.Form.Driver2_SubDistrict !== '') {
            formDriver2GetZipcode();
        }
    };

    function formDriver2GetZipcode() {
        //$http.get("../Data/GetZipcode?province=" + $scope.Form.Driver2_Province + "&district=" + $scope.Form.Driver2_District + "&subdist=" + $scope.Form.Driver2_SubDistrict).success(function (data) {
        //    $scope.Driver2PostalCodeList = data;
        //    if (data.length === 1) {
        //        $scope.Form.Driver2_PostalCode = data[0];
        //    }
        //});
        $http({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: $scope.Form.Driver2_Province, district: $scope.Form.Driver2_District, subdist: $scope.Form.Driver2_SubDistrict }
        }).success(function (data, status) {
            $scope.Driver2PostalCodeList = data;
            if (data.length === 1) {
                $scope.Form.Driver2_PostalCode = data[0];
            }
        });
    }

    function checkInsuredType() {
        var insuredTitleType = pageService.titlePersonData.filter(function (el) { return el === $scope.Form.InsuredTitle; }).length.toString();
        if (($scope.InsuredTitleType === '0' && $scope.Form.InsuredType === '2') || ($scope.InsuredTitleType === '1' && $scope.Form.InsuredType !== '2')) {
            return true;
        }
        else {
            return false;
        }

    }

    $scope.btnSaveClick = function () {
        if ($scope.Form.PolicyStatus === 'R' && $scope.Form.Renewyr === '') {
            pageService.alertWarning("โปรดระบุต่ออายุปีที่");
        }
        else if ($scope.Form.PolicyStatus === 'R' && $scope.Form.PreviousPolicyNumber === '') {
            pageService.alertWarning("โปรดระบุเลข กธ. ปีที่แล้ว");
        }
        else if ($scope.Form.EffectiveDt === '') {
            pageService.alertWarning("โปรดระบุวันเริ่มคุ้มครอง");
        }
        else if ($scope.Form.InsuredTitle === '') {
            pageService.alertWarning("โปรดระบุคำนำหน้า");
        }
        else if ($scope.Form.InsuredName === '') {
            pageService.alertWarning("โปรดระบุชื่อผู้ประกัน");
        }
        //else if ($scope.Form.InsuredSurname === '') {

        //        pageService.alertWarning("โปรดระบุนามสกุลผู้ประกัน");
        //    }
        //else if ($scope.Form.InsuredSurname === '' && $scope.Form.InsuredType !== '2') {
        //    pageService.alertWarning("โปรดระบุนามสกุลผู้ประกัน");
        //}
        else if (($scope.Form.InsuredType === '1' || $scope.Form.InsuredType === '3') && ($scope.Form.InsuredSurname === null || $scope.Form.InsuredSurname === '')) {
            pageService.alertWarning("โปรดระบุนามสกุลผู้ประกัน");
        }
        else if ($scope.Form.InsuredType === '') {
            pageService.alertWarning("โปรดระบุประเภทผู้ประกัน");
        }
        else if (!checkInsuredType()) {
            pageService.alertWarning("โปรดระบุคำนำหน้าให้สอดคล้องกับประเภทผู้ประกัน");
        }
        else if ($scope.Form.InsuredUniqueID === '') {
            switch ($scope.Form.InsuredType) {
                case '1':
                    pageService.alertWarning("โปรดระบุเลขบัตรประชาชน");
                    break;
                case '2':
                    pageService.alertWarning("โปรดระบุเลขที่นิติบุคคล");
                    break;
                case '3':
                    pageService.alertWarning("โปรดระบุ Passport No");
                    break;
            }
        }
        else if (($scope.Form.BirthDt === '' || $scope.Form.BirthDt === null) && ($scope.Form.InsuredType === '1' || $scope.Form.InsuredType === '3')) {
            pageService.alertWarning("โปรดระบุวันเกิด");
        }
        else if (($scope.Form.OccupationID === '' || $scope.Form.OccupationID === null) && ($scope.Form.InsuredType === '1' || $scope.Form.InsuredType === '3')) {
            pageService.alertWarning("โปรดระบุอาชีพ");
        }
        else if ($scope.Form.EmailAddr !== '' && $scope.Form.EmailAddr !== null && !pageService.isEmail($scope.Form.EmailAddr)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.MobilePhoneNumber, 10, false) ||
            !pageService.isPhoneNumber($scope.Form.PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง");
        }
        else if ($scope.Form.Cont_HouseNo === '' || $scope.Form.Cont_HouseNo === null) {
            pageService.alertWarning("โปรดระบุเลขที่ในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_Province === '' || $scope.Form.Cont_Province === null) {
            pageService.alertWarning("โปรดระบุจังหวัดในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_District === '' || $scope.Form.Cont_District === null) {
            pageService.alertWarning("โปรดระบุเขต/อำเภอในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_SubDistrict === '' || $scope.Form.Cont_SubDistrict === null) {
            pageService.alertWarning("โปรดระบุแขวง/ตำบลในที่อยู่ปัจจุบัน");
        }
        else if ($scope.Form.Cont_PostalCode === '' || $scope.Form.Cont_PostalCode === null) {
            pageService.alertWarning("โปรดระบุรหัสไปรษณีย์ในที่อยู่ปัจจุบัน");
        }
        else if (!pageService.isPhoneNumber($scope.Form.Cont_MobilePhone, 10, true) ||
            !pageService.isPhoneNumber($scope.Form.Cont_PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ปัจจุบันให้ถูกต้อง");
        }
        //else if ($scope.Form.Cont_EmailAddr == '' || $scope.Form.Cont_EmailAddr == null) {
        //    pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ปัจจุบัน");
        //}
        else if ($scope.Form.Cont_EmailAddr !== '' && $scope.Form.Cont_EmailAddr !== null && !pageService.isEmail($scope.Form.Cont_EmailAddr)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ปัจจุบันให้ถูกต้อง");
        }
        else if ($scope.Form.Manufacturer === '') {
            pageService.alertWarning("โปรดระบุยี่ห้อรถ");
        }
        else if ($scope.Form.Model === '') {
            pageService.alertWarning("โปรดระบุรุ่นรถ");
        }
        else if ($scope.Form.SeatingCapacity === '') {
            pageService.alertWarning("โปรดระบุจำนวนที่นั่ง");
        }
        else if ($scope.Form.ChassisSerialNumber === '') {
            pageService.alertWarning("โปรดระบุเลขตัวถัง");
        }
        else if ($scope.Form.Registration === '') {
            pageService.alertWarning("โปรดระบุเลขทะเบียน");
        }
        else if ($scope.Form.RegisteredProvCd === '') {
            pageService.alertWarning("โปรดระบุทะเบียนจังหวัด");
        }
        else if ($scope.Form.LicensePlateType === '') {
            pageService.alertWarning("โปรดระบุประเภททะเบียน");
        }
        else if ($scope.Form.Driver1_Email !== '' && $scope.Form.Driver1_Email !== null && !pageService.isEmail($scope.Form.Driver1_Email)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.Driver1_MobilePhoneNumber, 10, false) ||
            !pageService.isPhoneNumber($scope.Form.Driver1_PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง");
        }
        else if ($scope.Form.Driver2_Email !== '' && $scope.Form.Driver2_Email !== null && !pageService.isEmail($scope.Form.Driver2_Email)) {
            pageService.alertWarning("โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.Driver2_MobilePhoneNumber, 10, false) ||
            !pageService.isPhoneNumber($scope.Form.Driver2_PhoneNumber, 9, false)) {
            pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง");
        }
        else if (!pageService.isPhoneNumber($scope.Form.CarInspectionContract, 10, false)) {
            pageService.alertWarning("โปรดระบุเบอร์โทรผู้ติดต่อให้ถูกต้อง");
        }
        else if ($scope.Form.PolicyTypeCd === '1' && $scope.Form.JobType !== '2' && ($scope.Form.TypeSendImage === '' || $scope.Form.TypeSendImage === null)) {
            pageService.alertWarning("โปรดระบุวิธีการส่งรูปรถยนต์");
        }
        else if ($scope.Form.PolicyTypeCd === '1' && $scope.Form.JobType !== '2' && $scope.Form.TypeSendImage === '1' && $scope.Form.SendImageDate === '') {
            pageService.alertWarning("โปรดระบุวันที่เพื่อให้เจ้าหน้าที่ติดต่อกลับ");
        }
        else if ($scope.Form.PolicyTypeCd === '1' && $scope.Form.JobType !== '2' && $scope.Form.TypeSendImage === '1' && $scope.Form.ContactTime === '') {
            pageService.alertWarning("โปรดระบุช่วงเวลาเพื่อให้เจ้าหน้าที่ติดต่อกลับ");
        }
        else if ($scope.Form.IsAccept !== 'Y') {
            pageService.alertWarning("กรุณาคลิกยืนยันการพิสูจน์ทราบตัวตนลูกค้า");
        }
        else if ($scope.Form.BuyCompulsory && getCpCoverageDateError()) {
            pageService.alertWarning(getCpCoverageDateError());
        }
        else if ($scope.Form.BuyCompulsory && $scope.IsCPPremiumLoading) {
            pageService.alertWarning("ระบบกำลังคำนวณเบี้ย พ.ร.บ. กรุณารอสักครู่");
        }
        else if ($scope.Form.BuyCompulsory && (!$scope.IsCPPremiumReady || $scope.CPPremiumError)) {
            pageService.alertWarning($scope.CPPremiumError || "ยังไม่สามารถยืนยันเบี้ย พ.ร.บ. ได้ กรุณาคำนวณเบี้ยใหม่");
        }
        else if ($scope.Form.BuyCompulsory) {
            openCpConfirmModalOrder();
        }
        else {
            submitOrderDetail();
        }
    };

    function captureCpConfirmSnapshotOrder() {
        return {
            volEff: $scope.Form.EffectiveDt || '',
            volExp: $scope.Form.ExpirationDt || '',
            cpEff: $scope.Form.CPEffectiveDt || '',
            cpExp: $scope.Form.CPExpirationDt || '',
            cpPrem: String($scope.Form.CPNetPrem || ''),
            total: String($scope.Form.NetPremTotal || '')
        };
    }

    function isCpConfirmSnapshotCurrentOrder() {
        var snap = $scope.CPConfirmSnapshot;
        if (!snap || !$scope.Form) { return false; }
        var current = captureCpConfirmSnapshotOrder();
        return snap.volEff === current.volEff &&
            snap.volExp === current.volExp &&
            snap.cpEff === current.cpEff &&
            snap.cpExp === current.cpExp &&
            snap.cpPrem === current.cpPrem &&
            snap.total === current.total;
    }

    function openCpConfirmModalOrder() {
        refreshCpCoverageState();
        $scope.VoluntaryCoverageDays = pageService.getCoverageDays($scope.Form.EffectiveDt, $scope.Form.ExpirationDt);
        $scope.VoluntaryCoverageLabel = formatCoverageDaysLabel($scope.VoluntaryCoverageDays);
        $scope.CPConfirmSnapshot = captureCpConfirmSnapshotOrder();
        $('#modalCPConfirmOrder').modal('show');
    }

    function submitOrderDetail() {
        if ($scope.btnSaveText !== 'บันทึกรายการ') { return; }
        var submitModel = angular.copy($scope.Form);
        if (!submitModel.BuyCompulsory) {
            submitModel.CPEffectiveDt = '';
            submitModel.CPExpirationDt = '';
        }
        $scope.btnSaveText = 'กำลังบันทึกรายการ';
        $http({
            method: "post",
            url: "../Member/OrderDetail_Submit",
            data: { id: $routeParams.id, model: submitModel }
        }).success(function (data) {
            if (data.Action === true) {
                var html = '<div class="row">' +
                    '<div onclick="goToListPage()" class="col-sm-6"><p><button class="btn btn-primary btn-lg btn-block"><i class="fa fa-reply"></i> ไปหน้ารายการใบคำขอ</button></p></div>' +
                    '<div onclick="goToPrint()" class="col-sm-6"><p><button class="btn btn-success btn-lg btn-block"><i class="fa fa-print"></i> ' + ($scope.Form.JobType === '2' ? 'พิมพ์ใบเสนอเบี้ย' : 'พิมพ์ใบคำขอ') + '</button></p></div>' +
                    '</div>';
                pageService.alertHtmlSuccess('บันทึกเรียบร้อยแล้ว', html, false);
            }
            else {
                pageService.alertError(data.Message);
            }
            $scope.btnSaveText = 'บันทึกรายการ';
        }).error(function (data, status) {
            $scope.btnSaveText = 'บันทึกรายการ';
            pageService.alertError(status);
        });
    }

    $scope.btnConfirmCPSave = function () {
        if ($scope.IsCPPremiumLoading || $scope.IsCPPremiumPending || $scope.CPDateError || !$scope.IsCPPremiumReady || $scope.CPPremiumError) {
            pageService.alertWarning($scope.CPPremiumError || $scope.CPDateError || "ยังไม่สามารถยืนยันเบี้ย พ.ร.บ. ได้");
            return;
        }
        if (!isCpConfirmSnapshotCurrentOrder()) {
            pageService.alertWarning("ข้อมูลวันที่หรือเบี้ยมีการเปลี่ยนแปลง กรุณายืนยันสรุปอีกครั้ง");
            openCpConfirmModalOrder();
            return;
        }
        $('#modalCPConfirmOrder').modal('hide');
        submitOrderDetail();
    };

    $scope.goToListPage = function () {
        swal.closeModal();
        $window.location.href = '../Member/#/order';
    };

    $scope.sendimagecarShow1 === false;
    $scope.sendimagecarShow2 === false;
});

app.controller('MemQuotation', function ($scope, $http, $window, pageService) {

    $scope.itemsPage = 10;
    $scope.currentPage = 1;
    $scope.startDate = '';
    $scope.endDate = '';
    $scope.textSearch = '';
    // --

    $scope.isNumber = function (val) {
        return !isNaN(parseFloat(val.replace(',', '')));
    };

    $scope.btnExportClick = function () {
        if ($scope.QuotationList.length > 0) {
            $window.location.href = 'ReportQuotation_ExportData?textSearch=' + $scope.textSearch + '&startDate=' + $scope.startDate + '&endDate=' + $scope.endDate;
        }
    };

    $scope.getGridData = function () {
        $http({
            method: "post",
            url: "Quotation_GetData",
            data: { textSearch: $scope.textSearch, startDate: $scope.startDate, endDate: $scope.endDate, pageSize: $scope.itemsPage, pageNumber: $scope.currentPage }
        }).success(function (res) {
            if (pageService.checkInSession(res)) {
                $scope.QuotationList = res.Data;
                $scope.totalItems = res.TotalCount;
            }
        }).error(function (res, status) {
            pageService.alertError(status);
        });
    };

    $scope.getGridData();

    $scope.gridOptions = {
        showBorders: true,
        keyExpr: "QuoKey",
        bindingOptions: { dataSource: 'QuotationList' },
        paging: {
            pageSize: 15
        },
        columnAutoWidth: true,
        showBorders: true,
        rowAlternationEnabled: true,
        rowAlternationInterval: 2,
        focusedRowEnabled: true,
        columns: [
            { dataField: 'QuotationDate', caption: 'สร้างรายการ' },
            { dataField: 'QuotationNo', caption: 'ข้อเสนอ', },
            {
                caption: 'ประเภทงาน',
                cellTemplate: function (container, options) {
                    container.append("Non Car to cash");
                }
            },
            { dataField: 'QuotationNo', caption: 'เลขที่ข้อเสนอ', },
            {
                caption: 'ข้อมูลรถ',
                cellTemplate: function (container, options) {
                    container.append(options.data.CarBrandName + " " + options.data.CarModelName + " " + options.data.CarYear);
                }
            },
            { dataField: 'AgentGroupName', caption: 'สาขา', },
            { dataField: 'EmployeeCode', caption: 'รหัสพนักงาน', },
            {
                caption: '#',
                cellTemplate: "cellManage"
            },
        ]
    };

    $scope.btnPrintOrder = function (id) {
        var res = $scope.QuotationList.filter(function (el) { return (el.QuoKey === id); });
        if (res.length > 0) {
            var compare = '';
            for (i = 0; i < res[0].PackageList.length; i++) {
                if (compare !== '') { compare += ','; }
                compare += res[0].PackageList[i];
            }
            $window.open('../Reports/Quotation.aspx?cb=' + res[0].CarBrand + '&cbn=' + res[0].CarBrandName + '&cm=' + res[0].CarModel + '&cmn=' + res[0].CarModelName + '&cy=' + res[0].CarYear + '&es=' + res[0].EngineSize + '&cpv=' + res[0].CarProv + '&ds=' + res[0].DoorSize + '&ts=' + res[0].Transmission + '&ft=' + res[0].FuelType + '&cp=&qn=' + res[0].QuotationNo);
        }
    };

    $scope.btnViewOrder = function (id) {
        var res = $scope.QuotationList.filter(function (el) { return (el.QuoKey === id); });
        if (res.length > 0) {
            var compare = '';
            for (i = 0; i < res[0].PackageList.length; i++) {
                if (compare !== '') { compare += ','; }
                compare += res[0].PackageList[i];
            }
            $window.open('../checkcar/#/compare/1/null/' + res[0].QuotationNo);
            //$window.open('../checkcar/#/compare/1/' + res[0].CarBrand + '/' + res[0].CarModel + '/' + res[0].CarYear + '/' + res[0].EngineSize + '/' + compare + '/null/' + res[0].QuotationNo);
        }
    };

    $scope.btnDeleteOrder = function (id) {
        pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', function (isConfirmed) {
            if (isConfirmed) {
                $http({
                    method: "post",
                    url: "Quotation_Delete",
                    data: { key: id }
                }).success(function (data) {
                    if (pageService.checkInSession(data)) {
                        if (data.Action) {
                            $scope.getGridData();
                        }
                        else {
                            pageService.alertError(data.Message);
                        }
                    }
                }).error(function (data, status) { });

            }
        });
    };

});

app.controller('ReportQuotation', function ($scope, $http, $window, pageService) {
    $scope.btnSubmitText = 'ส่งใบเสนอราคา';
    $http.get("../CheckCar/Quotation_GetFormMail").success(function (res) {
        if (pageService.checkInSession(res)) {
            $scope.SendMaster = angular.copy(res.Data);
        }
    });

    $scope.btnOpenMail = function () {
        $scope.Send = angular.copy($scope.SendMaster);
        $('#sendMailModal').modal('show');
    };

    $scope.btnSubmit = function () {
        if ($scope.Send.To === '') {
            pageService.alertWarning('โปรดระบุอีเมล์ผู้รับ');
        }
        else if (!pageService.isEmail($scope.Send.To)) {
            pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
        }
        else if ($scope.Send.Subject === '') {
            pageService.alertWarning('โปรดระบุชื่อเรื่อง');
        }
        else {
            $scope.btnSubmitText = 'กำลังส่ง';
            $http({
                method: "post",
                url: "../CheckCar/Quotation_SendMail",
                data: {
                    mailFrom: $scope.Send.From,
                    mailTo: $scope.Send.To,
                    mailSubject: $scope.Send.Subject,
                    mailMessage: $scope.Send.Message,
                    quotationNo: $('#HdQuotationNo').val(),
                    carBrand: $('#HdCarBrand').val(),
                    carBrandName: $('#HdCarBrandName').val(),
                    carModel: $('#HdCarModel').val(),
                    carModelName: $('#HdCarModelName').val(),
                    carYear: $('#HdCarYear').val(),
                }
            }).success(function (res) {
                $scope.btnSubmitText = 'ส่งใบเสนอราคา';
                if (pageService.checkInSession(res)) {
                    if (res.Action) {
                        $scope.Send = angular.copy($scope.SendMaster);
                        $('#sendMailModal').modal('hide');
                        pageService.alertSendSuccess('คุณได้ส่งใบเสนอราคาเรียบร้อยแล้ว');
                    }
                    else { pageService.alertError(res.Message); }
                }
            });
        }
    };

});

app.controller('MemReportOrder', function ($scope, $http, $window, $routeParams, pageService) {

    $scope.Form = { SearchJob: '1', SearchType: '', SearchText: '', DateType: '', StartDate: '', EndDate: '', SaleType: '' };
    if ($routeParams.jobType !== undefined) { $scope.Form.SearchJob = $routeParams.jobType === 'k-car' ? '2' : '1'; }

    $scope.OrderList = [];
    $scope.itemsPage = 10;
    $scope.currentPage = 1;
    $scope.btnSearchText = 'ค้นหาข้อมูล';
    // --

    $scope.isNumber = function (val) {
        return !isNaN(parseFloat(val.replace(',', '')));
    };

    $scope.getGridData = function () {
        $scope.btnSearchText = 'กำลังค้นหาข้อมูล';
        $http({
            method: "post",
            url: "ReportOrder_GetData",
            data: { searchJob: $scope.Form.SearchJob, searchType: $scope.Form.SearchType, textSearch: $scope.Form.SearchText, dateType: $scope.Form.DateType, startDate: $scope.Form.StartDate, endDate: $scope.Form.EndDate, saleType: $scope.Form.SaleType, pageSize: $scope.itemsPage, pageNumber: $scope.currentPage }
        }).success(function (res) {
            if (pageService.checkInSession(res)) {
                $scope.OrderList = res.Data;
                $scope.totalItems = res.TotalCount;
                if (res.Data.length === 0) {
                    pageService.alertWarning('ไม่พบข้อมูลที่ค้นหา');
                }
                $scope.btnSearchText = 'ค้นหาข้อมูล';
            }
        }).error(function (res, status) {
            pageService.alertError(status);
        });
    };

    $scope.btnSearchClick = function () {
        if ($scope.Form.SearchType === '' && $scope.Form.SearchText === '' && $scope.Form.DateType === '' && $scope.Form.StartDate === '' && $scope.Form.EndDate === '') {
            pageService.alertWarning('โปรดระบุรายการค้นหา');
        }
        else if ($scope.Form.SearchType !== '' && $scope.Form.SearchText === '') {
            pageService.alertWarning('โปรดระบุคำค้นหา');
        }
        else if ($scope.Form.SearchText !== '' && $scope.Form.SearchType === '') {
            pageService.alertWarning('โปรดระบุค้นหาโดย');
        }
        else if ($scope.Form.DateType !== '' && ($scope.Form.StartDate === '' || $scope.Form.EndDate === '')) {
            pageService.alertWarning('โปรดระบุวันที่ให้ครบถ้วน');
        }
        else if ($scope.Form.StartDate !== '' && !pageService.isDateFormat($scope.Form.StartDate)) {
            pageService.alertWarning('โปรดระบุวันที่เริ่มให้ถูกต้อง');
        }
        else if ($scope.Form.EndDate !== '' && !pageService.isDateFormat($scope.Form.EndDate)) {
            pageService.alertWarning('โปรดระบุวันที่เริ่มให้ถูกต้อง');
        }
        else if ($scope.Form.DateType === '' && ($scope.Form.StartDate !== '' || $scope.Form.EndDate !== '')) {
            pageService.alertWarning('โปรดระบุประเภทช่วงเวลา');
        }
        else {
            $scope.getGridData();
        }
    };

    $scope.gridOptions = {
        showBorders: true,
        keyExpr: "PolOrderKey",
        bindingOptions: { dataSource: 'OrderList' },
        paging: {
            pageSize: 15
        },
        columnAutoWidth: true,
        showBorders: true,
        rowAlternationEnabled: true,
        rowAlternationInterval: 2,
        focusedRowEnabled: true,
        columns: [
            { dataField: 'No', caption: 'ลำดับ' },
            {
                caption: '',
                cellTemplate: function (container, options) {
                    container.append("<a href=\"../Reports/Preview.aspx?report=rp_order&id=" + options.data.PolOrderKey + "\" class=\"btn btn-info btn-xs\" target=\"_blank\"><i class=\"fa fa-search\"></i></a>");
                }
            },
            { dataField: 'JobType', caption: 'ประเภทงาน' },
            { dataField: 'CreateDate', caption: 'วันที่สร้าง' },
            { dataField: 'InsuredBranchName', caption: 'สาขา' },
            { dataField: 'SaleCode', caption: 'รหัสพนักงาน' },
            { dataField: 'QNumPremium', caption: 'เลขที่ข้อเสนอ' },
            { dataField: 'PropId', caption: 'เลขที่ใบคำขอ' },
            { dataField: 'OrderStatusText', caption: 'สถานะ' },
            { dataField: 'CampaignName', caption: 'ประเภทกรมธรรม์' },
            { dataField: 'OrderPrice', caption: 'เบี้ยประกันภัย' },
            { dataField: 'CustName', caption: 'ชื่อผู้เอาประกัน' },
            { dataField: 'CoverDate', caption: 'วันที่คุ้มครอง' },
            { dataField: 'SaleType', caption: 'วิธีการเสนอขายกรมธรรม์' },
        ]
    };

    $scope.btnExportClick = function (id) {
        if ($scope.OrderList.length > 0) {
            $window.location.href = 'ReportOrder_ExportData?jobType=' + $scope.Form.SearchJob + '&searchType=' + $scope.Form.SearchType + '&textSearch=' + $scope.Form.SearchText + '&dateType=' + $scope.Form.DateType + '&startDate=' + $scope.Form.StartDate + '&endDate=' + $scope.Form.EndDate + '&saleType=' + $scope.Form.SaleType;
        }
    };


});
