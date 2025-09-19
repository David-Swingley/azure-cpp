class App {
    private preloader: HTMLElement;
    private mainMenuItems: NodeListOf<Element>;
    private subMenus: NodeListOf<Element>;
    private subMenuItems: NodeListOf<Element>;

    private selectedMainMenu: Element;
    private selectedSubMenu: Element;

    constructor(isIntranet: boolean = false) {
        if (isIntranet) {
            this.preloader = document.getElementById("preloader");

            app.common = new Common();
            app.notifications = new Notifications.Manager();

            this.loadQueuedScripts();

            if (!app.blockPageReady)
                this.preloader.style.display = "none";
        }
        else {
            this.init();
        } 
    }


    private init(): void {
        this.mainMenuItems = document.querySelectorAll(".main-menu-item");
        this.subMenus = document.querySelectorAll(".sub-menu");
        this.subMenuItems = document.querySelectorAll(".sub-menu-items");

        localStorage.setItem("expires", app.data.user.expires.toString());

        this.setupAxios();
        this.setupMenu();

        this.preloader = document.getElementById("preloader");

        app.common = new Common();
        app.notifications = new Notifications.Manager();


        this.setupRole();


        this.loadQueuedScripts();

        if(!app.blockPageReady)
            this.preloader.style.display = "none";

        this.turnOnTransitions();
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
        axios.defaults.headers.common['CPP-App'] = 'FE';
        axios.interceptors.request.use(config => {
            return config;
        });
        axios.interceptors.response.use((response) => {
            return response;
        }, (error) => {
                if (error.response) {
                    if (error.response.status === 401) {
                        window.localStorage.clear();
                        window.location.href = "/login";
                    }
                    // The request was made and the server responded with a status code
                    // that falls out of the range of 2xx
                    //console.log(error.response.data);
                    //console.log(error.response.status);
                    //console.log(error.response.headers);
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
        if (this.mainMenuItems.length > 0) {

            let intranetLink1 = document.querySelector(".main-menu-item.intranet1") as HTMLDivElement;
            let intranetLink2 = document.querySelector(".main-menu-item.intranet2") as HTMLDivElement;

            if (app.data.user.customerId === 261) {
                intranetLink1.style.display = "flex";
                intranetLink2.style.display = "flex";

                let link1 = intranetLink1.querySelector("a") as HTMLAnchorElement;
                let link2 = intranetLink2.querySelector("a") as HTMLAnchorElement;

                link1.href = link1.href + "?key=" + app.data.user.intranetKey;
                link2.href = link2.href + "?key=" + app.data.user.intranetKey;
            }
            else {
                intranetLink1.style.display = "none";
                intranetLink2.style.display = "none";
            }

            if (app.data.user.intranetKey) {
                const postersLink = document.querySelector(".sub-menu-item.posters") as HTMLDivElement;

                let link = postersLink.querySelector("a") as HTMLAnchorElement;
                link.href = link.href + "?key=" + app.data.user.intranetKey;
            }

            let telecommuteLink = document.querySelector(".main-menu-item.telecommute") as HTMLDivElement;
            if ((app.data.user.telecommuteStates === "" || app.data.user.telecommuteStates == undefined) && (app.data.user.telecommuteProvinces === "" || app.data.user.telecommuteProvinces == undefined)) {
                telecommuteLink.style.display = "none";
            }


            let telecommuteStatesLink = document.querySelector(".sub-menu-item.telecommute-states") as HTMLDivElement;
            if (app.data.user.telecommuteStates === "" || app.data.user.telecommuteStates == undefined) {
                telecommuteStatesLink.style.display = "none";
            }

            let telecommuteProvincesLink = document.querySelector(".sub-menu-item.telecommute-provinces") as HTMLDivElement;
            if (app.data.user.telecommuteProvinces === "" || app.data.user.telecommuteProvinces == undefined) {
                telecommuteProvincesLink.style.display = "none";
            }

            let employeeListLink = document.querySelector(".sub-menu-item.employee-emails") as HTMLDivElement;
            if (app.data.user.usesEmployeeEmails == undefined || app.data.user.usesEmployeeEmails === false) {
                employeeListLink.style.display = "none";
            }
            

            this.selectedSubMenu = document.querySelector(".sub-menu-item.selected").parentElement;

            for (const menuItem of this.mainMenuItems) {
                if (menuItem.getAttribute("data-idx") === this.selectedSubMenu.getAttribute("data-idx")) {
                    this.selectedMainMenu = menuItem;
                    this.selectedMainMenu.classList.add("selected");
                }

                menuItem.addEventListener('mouseenter', (event) => {
                    var item = event.currentTarget as HTMLElement;
                    var idx = item.getAttribute("data-idx");

                    item.classList.add("hover");

                    for (const subMenu of this.subMenus) {
                        if (subMenu.getAttribute("data-idx") === idx) {
                            subMenu.classList.add("hover");
                        }
                        else {
                            subMenu.classList.remove("hover");
                        }
                    }
                });

                menuItem.addEventListener('mouseleave', (event) => {
                    var item = event.currentTarget as HTMLElement;

                    var relatedItem = (event as MouseEvent).relatedTarget as HTMLElement;

                    var idx = item.getAttribute("data-idx");

                    item.classList.remove("hover");

                    if (!relatedItem.classList.contains("sub-menu") && !relatedItem.classList.contains("sub-menu-item")) {
                        for (const subMenu of this.subMenus) {
                            subMenu.classList.remove("hover");
                        }
                    }
                });
            }


            for (const subMenu of this.subMenus) {
                if (subMenu.getAttribute("data-idx") === this.selectedMainMenu.getAttribute("data-idx")) {
                    subMenu.classList.add("selected");
                }

                subMenu.addEventListener('mouseenter', (event) => {
                    var item = event.currentTarget as HTMLElement;

                    for (const menuItem of this.mainMenuItems) {
                        if (item.getAttribute("data-idx") === menuItem.getAttribute("data-idx")) {
                            menuItem.classList.add("hover");
                        }
                    }
                });

                subMenu.addEventListener('mouseleave', (event) => {
                    var item = event.currentTarget as HTMLElement;
                    item.classList.remove("hover");

                    for (const menuItem of this.mainMenuItems) {
                        menuItem.classList.remove("hover");
                    }
                });
            }

        }
    }


    private setupRole() {
        if (app.data.user.loginType === 1) {
            return
        }

        let adminOnly = document.querySelectorAll(".admin-only") as unknown as HTMLDivElement[];

        for (let item of adminOnly) {
            item.style.display = "none";
        }

        if (app.data.user.loginType === 3) {
            let userReadOnly = document.querySelectorAll(".user-read-only") as unknown as HTMLInputElement[];

            for (let item of userReadOnly) {
                item.disabled = true;
            }
        }
    }
 
    private turnOnTransitions(): void {
        setTimeout(() => {
            const hiddenClasses = document.querySelectorAll(".hide-transitions");
            for (const classes of hiddenClasses) {
                classes.classList.remove("hide-transitions");
            }
        }, 500);
    };
}