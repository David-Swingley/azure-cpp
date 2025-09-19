var Utilities;
(function (Utilities) {
    function FormatPhoneNumber(phoneNumberString) {
        const cleaned = ('' + phoneNumberString).replace(/\D/g, '');
        const match = cleaned.match(/^(\d{3})(\d{3})(\d{4})$/);
        if (match) {
            return '(' + match[1] + ') ' + match[2] + '-' + match[3];
        }
        return null;
    }
    Utilities.FormatPhoneNumber = FormatPhoneNumber;
    function FormatMoney(amount, decimalCount = 2, decimal = ".", thousands = ",") {
        decimalCount = Math.abs(decimalCount);
        decimalCount = isNaN(decimalCount) ? 2 : decimalCount;
        const negativeSign = amount < 0 ? "-" : "";
        const i = parseInt(amount = Math.abs(Number(amount) || 0).toFixed(decimalCount)).toString();
        const j = (i.length > 3) ? i.length % 3 : 0;
        return negativeSign + "$" + (j ? i.substr(0, j) + thousands : '') + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + thousands) + (decimalCount ? decimal + Math.abs(amount - parseFloat(i)).toFixed(decimalCount).slice(2) : "");
    }
    Utilities.FormatMoney = FormatMoney;
    function FormatDateTimeString(dateString) {
        const date = new Date(dateString);
        return this.FormatDate(date) + " " + this.FormatTime(date);
    }
    Utilities.FormatDateTimeString = FormatDateTimeString;
    function FormatDateString(dateString) {
        const date = new Date(dateString);
        return this.FormatDate(date);
    }
    Utilities.FormatDateString = FormatDateString;
    function FormatDate(date) {
        const year = date.getFullYear();
        let month = (1 + date.getMonth()).toString();
        month = month.length > 1 ? month : '0' + month;
        let day = date.getDate().toString();
        day = day.length > 1 ? day : '0' + day;
        return month + '/' + day + '/' + year;
    }
    Utilities.FormatDate = FormatDate;
    function FormatTime(date, includeSeconds = true) {
        function addZero(i) {
            if (i < 10 && i >= 0) {
                i = "0" + i;
            }
            return i;
        }
        let ap = "AM";
        let h = date.getHours();
        let m = addZero(date.getMinutes());
        let s = addZero(date.getSeconds());
        if (h >= 12) {
            ap = "PM";
            h = h - 12;
        }
        if (h === 0) {
            h = 12;
        }
        h = addZero(h);
        if (includeSeconds)
            return h + ':' + m + ':' + s + " " + ap;
        else
            return h + ':' + m + " " + ap;
    }
    Utilities.FormatTime = FormatTime;
    function FormatBytes(bytes, decimals = 0) {
        if (bytes == 0)
            return '0 Bytes';
        const k = 1024, dm = decimals <= 0 ? 0 : decimals || 2, sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB'], i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(dm)) + ' ' + sizes[i];
    }
    Utilities.FormatBytes = FormatBytes;
    function IsEmptyString(str) {
        return !str.replace(/\s+/, '').length;
    }
    Utilities.IsEmptyString = IsEmptyString;
    function SaveDownload(url, fileName) {
        const a = document.createElement("a");
        document.body.appendChild(a);
        a.style.display = "none";
        a.href = url;
        a.download = fileName;
        a.click();
    }
    Utilities.SaveDownload = SaveDownload;
})(Utilities || (Utilities = {}));
