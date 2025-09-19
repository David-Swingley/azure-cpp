/** Abstracts cookie operations */
class CookieHandler {
    constructor() {
        self.cookiesSplit = document.cookie.split(';');
    }

    getCookies() {
        const cookies = {};
        for (const cookie of self.cookiesSplit) {
            const keyAndValue = cookie.split(["="]);
            cookies[keyAndValue[0].trim()] = keyAndValue[1];
        }
        return cookies;
    }

    deleteAllCookies() {
        for (let i = 0; i < self.cookiesSplit.length; i++) {
            const cookie = self.cookiesSplit[i];
            const eqPos = cookie.indexOf("=");
            const name = eqPos > -1 ? cookie.substr(0, eqPos) : cookie;
            document.cookie = name + "=;expires=Thu, 01 Jan 1970 00:00:00 GMT";
        }
    }
}