class CheckIfLoggedIn {
    constructor() {
        this.init();
    }

    init = () => {
        const { email } = new CookieHandler().getCookies();
        if (email){
            console.log("hey")
            new CompanyHeader();
            document.getElementsByClassName("nav-bar")[0].style.display = "block";
            new NavBar(false, false);
        }else {
            document.getElementById("company-header").innerHTML += `
                <div class="width-15 flex-center-v-h menu-container">
                    <div class="menu-icon">
                        <div></div>
                        <div></div>
                        <div></div>
                    </div>
                </div>
                <div class="logo-container">
                    <a href="/">
                        <img src="../../images/llclogo.png" alt="LLC Logo">
                    </a>
                </div>
                <span class="header-links">
                    <a href="/privacypolicy">Privacy Policy</a> | 
                    <a href="/support">Contact Us</a>
                </span>
            `
        }
    }
}
