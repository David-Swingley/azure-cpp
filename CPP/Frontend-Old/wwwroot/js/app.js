class App {
  constructor() {
    this.init();
  }
  init() {
    this.setupAxios();
    this.preloader = document.getElementById("preloader");
    this.loadQueuedScripts();
    this.pageReady();
  }
  setupAxios() {
    axios.defaults.baseURL = "/";

    axios.interceptors.response.use(
      function (response) {
        // Do something with response data
        const { customerId, key } = new CookieHandler().getCookies();
        const { pathname } = window.location;
        if (
          !key &&
          !customerId &&
          pathname !== "/" &&
          pathname !== "/privacypolicy"
        ) {
          window.location = window.location.origin;
        }
        return response;
      },
      function (error) {
        // Do something with response error
        const {status} = error.response
        if (status === 401) {
          window.localStorage.clear();
          new CookieHandler().deleteAllCookies();
          window.location = window.location.origin;
        }
        console.log(error);
        // window.localStorage.clear()
        // new CookieHandler().deleteAllCookies();
        // window.location = window.location.origin;
        return Promise.reject(error);
      }
    );
  }
  loadQueuedScripts() {
    if (app.queue !== undefined) {
      for (var i = 0, n = app.queue.length; i < n; i++) {
        app.queue[i]();
      }
    }
  }
  turnOnTransitions() {
    setTimeout(() => {
      const hiddenClasses = document.querySelectorAll(".hide-transitions");
      for (const classes of hiddenClasses) {
        classes.classList.remove("hide-transitions");
      }
    }, 500);
  }
  pageReady() {
    this.preloader.style.display = "none";
    this.turnOnTransitions();
  }
}
