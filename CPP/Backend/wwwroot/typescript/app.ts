

class App {
    private preloader: HTMLElement;
    private nav: HTMLElement;
    private sidebar: HTMLElement;
    private pushpin: HTMLElement;
    private rightPane: HTMLElement;
    private rightSidebar: HTMLElement;
    private rightPushpin: HTMLElement;
    private menuItems: NodeListOf<Element>;

    private scrollbar: any;
    private rightScrollbar: any;

    private intervalId: number;

    private timeoutModal: Modals.TimeoutModal;
    private clock: HTMLDivElement;

    constructor() {
        this.init();
    }

    private init(): void {
        localStorage.setItem("expires", app.data.user.expires.toString());

        this.setupAxios();

        this.preloader = document.getElementById("preloader");
        this.nav = document.querySelector("nav");
        this.sidebar = document.querySelector(".sidebar");
        this.pushpin = document.querySelector(".push-pin a");
        this.rightPane = document.querySelector("#right-pane");
        this.rightSidebar = document.querySelector(".right-sidebar");
        this.rightPushpin = document.querySelector(".right-push-pin a");
        this.menuItems = document.querySelectorAll(".main-menu a");

        this.setupMenu();
        this.loadDockingConfig();
        this.setupDocking();
        this.setupScrollbars();
        this.setupSearchBar();
        this.setupTimeout();
        this.resetTimeout();

        this.setupClock();

        app.common = new Common();
        app.editors = null;
        app.notifications = new Notifications.Manager();

        this.loadQueuedScripts();

        new PixComponents.Dropdown(document.querySelector(".pix-dropdown.header-button.profile"), {});
        new PixComponents.Dropdown(document.querySelector(".pix-dropdown.header-button.alerts"), { closeOnClick: false });

        this.pageReady();
    }

    private loadQueuedScripts(): void {
        if (app.queue !== undefined) {
            for (var i = 0, n = app.queue.length; i < n; i++) {
                app.queue[i]();
            }
        }
    }

    private setupAxios(): void {
        axios.defaults.baseURL = '/';
        axios.defaults.headers.common['Authorization'] = "Bearer " + app.data.user.key;
        axios.defaults.headers.common['CPP-App'] = 'BE';
        axios.interceptors.request.use(config => {
            // if the session has timed out, redirect to login and cancel the ajax request
            let d = new Date();
            if (d >= new Date(localStorage.getItem("expires"))) {
                window.location.href = "/login?url=" + encodeURIComponent(window.location.pathname);

                return {
                    ...config,
                    cancelToken: new axios.CancelToken((cancel) => cancel('Session timed out'))
                };
            } else {
                return config;
            }
        });
        axios.interceptors.response.use((response) => {
            // if its been more than 2 minutes since a session refresh from normal channel, refresh from ajax channel
            let dLastRefresh = new Date(localStorage.getItem("expires"));
            dLastRefresh.setMinutes(dLastRefresh.getMinutes() - 28);

            let d = new Date();

            if (d >= dLastRefresh) {
                this.refreshSessionAsync();
            }

            return response;
        }, (error) => {
                if (error.response) {
                    // The request was made and the server responded with a status code
                    // that falls out of the range of 2xx
                    app.common.messages.Hide("errors");
                    app.common.messages.Add("errors", "Error", "There was an API error");
                    app.common.messages.Show("errors");

                    console.log(error.response.data);
                    console.log(error.response.status);
                    console.log(error.response.headers);
                } else if (error.request) {
                    // The request was made but no response was received
                    // `error.request` is an instance of XMLHttpRequest in the browser and an instance of
                    // http.ClientRequest in node.js
                    console.log(error.request);
                } else {
                    // Something happened in setting up the request that triggered an Error
                    console.log('Error', error.message);
                }
                console.log(error.config);
            return Promise.reject(error);
        });
    }

    private setupMenu(): void {
        if (this.menuItems.length > 0) {
            this.loadMenuConfig();

            for (const menuItem of this.menuItems) {
                menuItem.addEventListener('click', (event) => {
                    var link = event.currentTarget as HTMLElement;
                    var closestListItem = link.closest("li");

                    if (closestListItem.lastElementChild && closestListItem.lastElementChild.tagName === "UL") { //parent menu item
                        if (closestListItem.classList.contains("active")) {
                            this.storeMenuConfig(link.id, false);
                        }
                        else {
                            this.storeMenuConfig(link.id, true);
                        }

                        closestListItem.classList.toggle("active");
                        setTimeout(() => {
                            this.scrollbar.update();
                        }, 100);
                    }
                });
            }
        }
    }

    private setupBackButton() {
        let backButton = document.querySelector(".back-button") as HTMLDivElement;

        if (backButton !== null) {
            backButton.addEventListener("click", async (evt) => {
                evt.preventDefault();

                history.back();
            });
        }
    }

    private loadMenuConfig(): void {
        if (localStorage.getItem("menu") !== null) {
            const menuString = localStorage.getItem("menu");
            const menuArray = menuString.split(",");

            for (const menuItem of menuArray) {
                const link = document.getElementById(menuItem) as HTMLElement;
                if (link !== null) {
                    const closestListItem = link.closest("li");
                    closestListItem.classList.add("active");
                }
            }
        }
        else {  //open first menu item and store
            const first = document.querySelector(".main-menu a") as HTMLElement;
            const closestListItem = first.closest("li");
            closestListItem.classList.add("active");

            this.storeMenuConfig(first.id, true);
        }
    }

    private storeMenuConfig(id: string, add: boolean): void {
        if (localStorage.getItem("menu")) {
            const menuString = localStorage.getItem("menu");
            const menuArray = menuString.split(",");

            if (menuArray.indexOf(id) > -1) {
                if (!add) {
                    menuArray.splice(menuArray.indexOf(id), 1);
                    localStorage.setItem("menu", menuArray.join(","));
                }
            } else {
                if (add) {
                    localStorage.setItem("menu", (localStorage.getItem("menu") + "," + id));
                }
            }
        }
        else {
            if (add) {
                localStorage.setItem("menu", id);
            }
        }
    }


    private loadDockingConfig(): void {
        if (localStorage.getItem("docked") === "false") {

            this.nav.classList.add("show-slider");
            this.sidebar.classList.add("floating");

            this.pushpin.parentElement.classList.toggle("pushed");

            this.nav.classList.remove("docked");
            this.sidebar.classList.remove("visible");

            this.sidebar.addEventListener("mouseleave", this.navMouseLeave);
            this.pushpin.addEventListener("mouseenter", this.navMouseEnter);
            this.pushpin.addEventListener("mouseleave", this.pushPinMouseLeave);
        }
        else {  // no previous setting or true, nothing to do as this is default load
            this.storeDockingConfig("true");
        }

        if (localStorage.getItem("right-docked") === "false") {
            this.rightPushpin.parentElement.classList.toggle("pushed");
            this.rightPane.classList.remove("docked");
            this.rightSidebar.classList.remove("visible");
        }
        else {  // no previous setting or true, nothing to do as this is default load
            this.storeRightDockingConfig("true");
        }
    }

    private storeDockingConfig(val: string): any {
        localStorage.setItem("docked", val);
    }

    private storeRightDockingConfig(val: string): any {
        localStorage.setItem("right-docked", val);
    }

    private pushPinMouseLeave(e: any): void {
        if (e.relatedTarget === null || e.relatedTarget.classList.contains("push-pin") || e.relatedTarget.classList.contains("sidebar") || e.relatedTarget.offsetParent.classList.contains("sidebar")) {
            //over menu system, do nothing
        }
        else {
            document.querySelector(".sidebar").classList.remove("visible");
        }
    }

    private navMouseLeave(): void {
        document.querySelector(".sidebar").classList.remove("visible");
    }

    private navMouseEnter(): void {
        document.querySelector(".sidebar").classList.add("visible");
    }

    private setupDocking(): void {
        this.pushpin.addEventListener("click", (e) => {

            if (this.pushpin.classList.contains('running'))
                return;

            this.pushpin.classList.add("running");

            if (this.nav.classList.contains("docked")) {

                this.storeDockingConfig("false");

                this.nav.classList.add("show-slider");
                this.sidebar.classList.add("floating");

                setTimeout(() => {
                    this.pushpin.parentElement.classList.toggle("pushed");

                    this.nav.classList.remove("docked");
                    this.sidebar.classList.remove("visible");

                    setTimeout(() => {
                        this.sidebar.addEventListener("mouseleave", this.navMouseLeave);
                        this.pushpin.addEventListener("mouseenter", this.navMouseEnter);
                        this.pushpin.addEventListener("mouseleave", this.pushPinMouseLeave);

                        this.pushpin.classList.remove("running");
                    }, 500);
                }, 500);
            }
            else {
                this.storeDockingConfig("true");
                this.sidebar.removeEventListener("mouseleave", this.navMouseLeave);
                this.pushpin.removeEventListener("mouseenter", this.navMouseEnter);
                this.pushpin.removeEventListener("mouseleave", this.pushPinMouseLeave);

                this.pushpin.parentElement.classList.toggle("pushed");
                this.sidebar.classList.add("visible");
                this.nav.classList.add("docked");

                setTimeout(() => {
                    this.nav.classList.remove("show-slider");
                    this.sidebar.classList.remove("floating");

                    this.pushpin.classList.remove("running");
                }, 500);
            }

        }, false);

        this.rightPushpin.addEventListener("click", (e) => {

            if (this.rightPushpin.classList.contains('running'))
                return;

            this.rightPushpin.classList.add("running");

            if (this.rightPane.classList.contains("docked")) {

                this.storeRightDockingConfig("false");

                this.rightPushpin.parentElement.classList.toggle("pushed");

                this.rightPane.classList.remove("docked");
                this.rightSidebar.classList.remove("visible");

                setTimeout(() => {
                    this.rightPushpin.classList.remove("running");
                }, 500);
            }
            else {
                this.storeRightDockingConfig("true");

                this.rightPushpin.parentElement.classList.toggle("pushed");
                this.rightSidebar.classList.add("visible");
                this.rightPane.classList.add("docked");

                setTimeout(() => {
                    this.rightPushpin.classList.remove("running");
                }, 500);
            }

        }, false);
    }

    private turnOnTransitions(): void {
        setTimeout(() => {
            const hiddenClasses = document.querySelectorAll(".hide-transitions");
            for (const classes of hiddenClasses) {
                classes.classList.remove("hide-transitions");
            }
        }, 500);
    };


    private setupScrollbars(): void {
        this.scrollbar = new PerfectScrollbar('.sidebar', {
            scrollXMarginOffset: 5,
            suppressScrollX: true
        });

        this.rightScrollbar = new PerfectScrollbar('.right-sidebar', {
            scrollXMarginOffset: 5
        });
    };

    private pageReady(): void {
        this.preloader.style.display = "none";
        this.turnOnTransitions();
    }

    private setupSearchBar(): void {
        var searchOptions = [
            { label: '@customer', value: '@customer ' },
            { label: '@location', value: '@location ' },
            { label: '@email', value: '@email ' }
        ];

        var input = document.getElementById("search-bar-input") as HTMLInputElement;

        let auto = PixComponents.Autocomplete({
            input: input,
            fetch: function (text, update) {
                text = text.toLowerCase();
                // you can also use AJAX requests instead of preloaded data
                var suggestions = searchOptions.filter(n => n.label.toLowerCase().startsWith(text))
                update(suggestions);
            },
            onSelect: function (item: any) {
                input.value = item.value;
                input.focus();
            },
            onEnter: function (value: string) {
                let lower = value.toLowerCase();
                let searchType = value.substr(0, value.indexOf(' '));
                let query = value.substr(value.indexOf(' ') + 1);

                if (searchType === "@customer") {
                    window.location.href = "/customers?q=" + encodeURIComponent(query);
                }
                else if (searchType === "@location") {
                    window.location.href = "/locations?q=" + encodeURIComponent(query);
                }
                else if (searchType === "@email") {
                    window.location.href = "/customers?q=" + encodeURIComponent(query);
                }
            }
        });
    }

    private setupTimeout(): void {
        this.timeoutModal = new Modals.TimeoutModal({
            showClose: false
        });

        this.timeoutModal.onActionFired(action => {
            if (action.logoff) {
                window.location.href = "/login?url=" + encodeURIComponent(window.location.pathname);
            }
            else {
                this.refreshSessionAsync();
            }
        });

        //test for firing timeout window
        //setTimeout(() => {
        //    let dExpire = new Date(localStorage.getItem("expires"));
        //    this.timeoutModal.ShowCountdown(dExpire);
        //}, 2000);  
    }

    private resetTimeout(): void {
        this.intervalId = setInterval(() => {
            let d = new Date();
            d.setSeconds(d.getSeconds() + 60);
            let dExpire = new Date(localStorage.getItem("expires"));
            if (d >= dExpire) {
                this.timeoutModal.ShowCountdown(dExpire);
            }
        }, 60000);  //1 minute
    }

    private async refreshSessionAsync(): Promise<void> {
        axios.post('/refreshSession', {
            withCredentials: true
        })
            .then((response) => {
                localStorage.setItem("expires", response.data);
                clearInterval(this.intervalId);
                this.resetTimeout();
            })
            .catch((error) => {
                window.location.href = "/login?url=" + encodeURIComponent(window.location.pathname);
            });
    }

    private setupClock(): void {
        this.clock = document.querySelector(".header-controls .pix-clock") as HTMLDivElement;
        let d = new Date();
        let firstPing = (60 - d.getSeconds()) * 1000;
        let options = { weekday: 'short', year: 'numeric', month: 'short', day: 'numeric' } as Intl.DateTimeFormatOptions;

        this.clock.querySelector(".date").innerHTML = d.toLocaleDateString("en-US", options);
        this.clock.querySelector(".time").innerHTML = Utilities.FormatTime(d, false);

        setTimeout(() => {
            let d = new Date();
            this.clock.querySelector(".date").innerHTML = d.toLocaleDateString("en-US", options);
            this.clock.querySelector(".time").innerHTML = Utilities.FormatTime(d, false);
            setInterval(() => {
                let d = new Date();
                this.clock.querySelector(".date").innerHTML = d.toLocaleDateString("en-US", options);
                this.clock.querySelector(".time").innerHTML = Utilities.FormatTime(d, false);
            }, 60000);  //1 minute
        }, firstPing);
    }
}