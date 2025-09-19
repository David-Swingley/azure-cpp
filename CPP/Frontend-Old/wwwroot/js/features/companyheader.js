/**
 * Component containing the topmost heading
 * of almost every page
 */
class CompanyHeader {
  /**
   * Sets the data
   */
  constructor() {
    this.init = this.init.bind(this);
    this.headerComponent = this.headerComponent.bind(this);
    this.init();
  }

  /**
   * adds the header component and adds functionality
   * to the parts of the header
   */
  init() {
    document.getElementById(
      "company-header"
    ).innerHTML = this.headerComponent();
    const { email } = new CookieHandler().getCookies();
    document.getElementById("logo-link").href = email ? "/homepage" : "/";
    document.getElementById("logout").addEventListener("click", (e) => {
      const { key } = new CookieHandler().getCookies();
      axios
        .post(app.data.config.apiUrl + "logout", {
          key: key,
        })
        .then((res) => {
          new CookieHandler().deleteAllCookies();
          window.location = window.location.origin;
        })
        .catch((err) => {
          console.log(err);
        });
    });
  };

  /**
   * Component for the header
   * @returns {string} - Component representing the header
   */
  headerComponent() {
    return `
            <div class="width-15 flex-center-v-h menu-container">
                <div class="menu-icon">
                    <div></div>
                    <div></div>
                    <div></div>
                </div>
            </div>
            <div class="logo-container">
                <a id="logo-link" style="display:flex">
                    <img src="../../images/llclogo.png" alt="LLC Logo">
                </a>
            </div>
            <span id="logout" class="logout"><div class="flex-center-v-h gray-text"><a>Logout</a></div></span>
            <span class="header-links">
                <a href="/myaccount">My Account</a> | 
                <a href="/privacypolicy">Privacy Policy</a> | 
                <a href="/support">Contact Us</a>
            </span>
        `;
  };
}
