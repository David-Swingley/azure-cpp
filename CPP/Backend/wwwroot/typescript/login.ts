
interface LoginResponse {
    status: string;
    name: string;
    key: string;
    url: string;
}

class Login {
    private loginForm: HTMLElement;
    private passwordForm: HTMLElement;
    private actionForm: HTMLElement;
    private changePasswordForm: HTMLElement;

    constructor() {
        this.init();
    }

    private init(): void {
        const bg = document.querySelector(".login-container > .login-image") as HTMLElement;
        bg.style.backgroundImage = "url('../images/login/" + this.getRandomNumberBetweenRange(1, 2) + ".jpg')"; 

        this.loginForm = document.querySelector(".login-form");
        this.passwordForm = document.querySelector(".password-form");
        this.actionForm = document.querySelector(".action-form");
        this.changePasswordForm = document.querySelector(".change-password-form");

        const loginButton = document.querySelector(".login-button");
        loginButton.addEventListener("click", (evt) => this.loginButtonClicked(evt));

        const forgotPasswordButton = document.querySelector(".forgot-password-link");
        forgotPasswordButton.addEventListener("click", (evt) => this.forgotButtonClicked(evt));

        const recoverPasswordButton = document.querySelector(".recover-password-button");
        recoverPasswordButton.addEventListener("click", (evt) => this.recoverButtonClicked(evt));

        const backToLoginButton = document.querySelector(".back-home-link");
        backToLoginButton.addEventListener("click", (evt) => this.backToLoginClicked(evt));

        const changePasswordButton = document.querySelector(".change-password-button");
        changePasswordButton.addEventListener("click", (evt) => this.changePasswordButtonClicked(evt));

        localStorage.setItem("expires", "");
    }

    private getRandomNumberBetweenRange(min: number, max: number): number {
        return Math.floor(Math.random() * (max - min + 1) + min);
    }

    private loginButtonClicked(evt: Event): void {
        evt.preventDefault();

        if (this.validateLogin()) {
            this.loginForm.classList.add("fadeOutLeft");
            setTimeout(() => {
                this.loginForm.classList.add("hidden");
                this.loginForm.classList.remove("fadeOutLeft");

                this.clearStatusMessages();
                this.addStatusMessage("Verifying login...");

                this.actionForm.classList.remove("hidden");
                this.actionForm.classList.add("fadeInRight");

                setTimeout(() => {
                    this.verifyLogin();
                }, 500);
            }, 300);
        }
    }

    private forgotButtonClicked(evt: Event): void {
        evt.preventDefault();
        this.loginForm.classList.add("fadeOutLeft");
        setTimeout(() => {
            this.loginForm.classList.add("hidden");
            this.loginForm.classList.remove("fadeOutLeft");

            this.passwordForm.classList.remove("hidden");
            this.passwordForm.classList.add("fadeInRight");
        }, 300);
    }

    private recoverButtonClicked(evt: Event): void {
        evt.preventDefault();
        this.passwordForm.classList.add("fadeOutLeft");
        setTimeout(() => {
            this.passwordForm.classList.add("hidden");
            this.passwordForm.classList.remove("fadeOutLeft");

            this.clearStatusMessages();
            this.addStatusMessage("Sending recovery email...");
            
            this.actionForm.classList.remove("hidden");
            this.actionForm.classList.add("fadeInRight");
        }, 300);
    }

    private backToLoginClicked(evt: Event): void {
        evt.preventDefault();
        this.passwordForm.classList.add("fadeOutRight");
        setTimeout(() => {
            this.passwordForm.classList.add("hidden");
            this.passwordForm.classList.remove("fadeOutRight");

            this.clearStatusMessages();

            this.loginForm.classList.remove("hidden");
            this.loginForm.classList.add("fadeInLeft");
        }, 300);
    }


    private changePasswordButtonClicked(evt: Event): void {
        evt.preventDefault();

        if (this.validatePasswords()) {
            this.changePasswordForm.classList.add("fadeOutLeft");
            setTimeout(() => {
                this.changePasswordForm.classList.add("hidden");
                this.changePasswordForm.classList.remove("fadeOutLeft");

                this.clearStatusMessages();
                this.addStatusMessage("Updating password...");

                this.actionForm.classList.remove("hidden");
                this.actionForm.classList.add("fadeInRight");

                setTimeout(() => {
                    this.updatePassword();
                }, 500);
            }, 300);
        }
    }



    private clearStatusMessages(): void {
        this.actionForm.querySelector(".status-message").innerHTML = "";
    }

    private addStatusMessage(message: string): void {
        let msg = this.actionForm.querySelector(".status-message");

        let para = document.createElement("P");
        let t = document.createTextNode(message);
        para.appendChild(t);
        para.classList.add("animated", "fadeIn", "faster");
        msg.appendChild(para);
    }

    private clearErrorMessages(element: HTMLElement): void {
        element.innerHTML = "";
    }

    private addErrorMessage(message: string, form: HTMLElement): void {
        let msg = form.querySelector(".error-message");

        let para = document.createElement("P");
        let t = document.createTextNode(message);
        para.appendChild(t);
        msg.appendChild(para);
    }


    private validateLogin(): boolean {

        const username = this.loginForm.querySelector("input[name='username']") as HTMLInputElement;
        const password = this.loginForm.querySelector("input[name='password']") as HTMLInputElement;

        this.clearErrorMessages(this.loginForm.querySelector(".error-message"));
        username.classList.remove("error");
        password.classList.remove("error");

        let result = true;
        if (username.value === null || username.value.trim() === "") {
            username.classList.add("error");
            this.addErrorMessage("Username is required", this.loginForm);
            result = false;
        }

        if (password.value === null || password.value.trim() === "") {
            password.classList.add("error");
            this.addErrorMessage("Password is required", this.loginForm);
            result = false;
        }

        return result;
    }

    private validatePasswords(): boolean {

        const changePassword1 = this.changePasswordForm.querySelector("input[name='new-password-1']") as HTMLInputElement;
        const changePassword2 = this.changePasswordForm.querySelector("input[name='new-password-2']") as HTMLInputElement;

        this.clearErrorMessages(this.changePasswordForm.querySelector(".error-message"));
        changePassword1.classList.remove("error");
        changePassword2.classList.remove("error");

        let result = true;
        if (changePassword1.value === null || changePassword1.value.trim() === "") {
            changePassword1.classList.add("error");
            this.addErrorMessage("New Password is required", this.changePasswordForm);
            result = false;
        }

        if (changePassword2.value === null || changePassword2.value.trim() === "") {
            changePassword2.classList.add("error");
            this.addErrorMessage("New Password 2 is required", this.changePasswordForm);
            result = false;
        }

        if (changePassword1.value !== changePassword2.value) {
            changePassword1.classList.add("error");
            changePassword2.classList.add("error");
            this.addErrorMessage("Passwords must match", this.changePasswordForm);
            result = false;
        }

        return result;
    }

    private verifyLogin(): void {
        const username = this.loginForm.querySelector("input[name='username']") as HTMLInputElement;
        const password = this.loginForm.querySelector("input[name='password']") as HTMLInputElement;


        axios.post(app.data.config.apiUrl + 'users/web-login', {
            username: username.value,
            password: password.value
        })
            .then((response) => {
                if (response.data.status === "valid") {
                    this.loginSuccess(response.data);
                }
                else if (response.data.status === "password") {
                    this.changePassword(response.data);
                }
                else {
                    this.loginFailed();
                }
            })
            .catch((error) => {
                console.log(error);
            });
    }

    private updatePassword(): void {
        const username = this.loginForm.querySelector("input[name='username']") as HTMLInputElement;
        const password = this.loginForm.querySelector("input[name='password']") as HTMLInputElement;
        const changePassword1 = this.changePasswordForm.querySelector("input[name='new-password-1']") as HTMLInputElement;
        const changePassword2 = this.changePasswordForm.querySelector("input[name='new-password-2']") as HTMLInputElement;

        axios.post(app.data.config.apiUrl + 'users/web-update-password', {
            username: username.value,
            password: password.value,
            newPasswordOne: changePassword1.value,
            newPasswordTwo: changePassword2.value
        })
            .then((response) => {
                if (response.data.status === "valid") {
                    this.passwordUpdated();
                }
                else if (response.data.status === "invalid") {
                    //this.changePassword(response.data);  ///TODO: come back and add screen for bad password reset
                    console.log("bad password request");
                }
            })
            .catch((error) => {
                console.log(error);
            });
    }

    private loginFailed(): void {
        this.clearErrorMessages(this.loginForm.querySelector(".error-message"));
        this.addErrorMessage("Invalid login attempt", this.loginForm);

        this.actionForm.classList.add("fadeOutRight");
        setTimeout(() => {
            this.actionForm.classList.add("hidden");
            this.actionForm.classList.remove("fadeOutRight");

            this.loginForm.classList.remove("hidden");
            this.loginForm.classList.add("fadeInLeft");
        }, 300);

    }

    private passwordUpdated(): void {
        this.addStatusMessage("Password Updated");
        this.addStatusMessage("Returning to Login...");

        setTimeout(() => {
            this.actionForm.classList.add("fadeOutRight");
            setTimeout(() => {
                this.actionForm.classList.add("hidden");
                this.actionForm.classList.remove("fadeOutRight");

                this.loginForm.classList.remove("hidden");
                this.loginForm.classList.add("fadeInLeft");
            }, 300);
        }, 1000);
    }

    private changePassword(data: LoginResponse): void {
        const name = this.changePasswordForm.querySelector("span.name") as HTMLElement;
        const changePassword1 = this.changePasswordForm.querySelector("input[name='new-password-1']") as HTMLInputElement;
        const changePassword2 = this.changePasswordForm.querySelector("input[name='new-password-2']") as HTMLInputElement;

        changePassword1.value = "";
        changePassword2.value = "";
        name.innerHTML = data.name;

        this.actionForm.classList.add("fadeOutLeft");

        setTimeout(() => {
            this.actionForm.classList.add("hidden");
            this.actionForm.classList.remove("fadeOutLeft");

            this.changePasswordForm.classList.remove("hidden");
            this.changePasswordForm.classList.add("fadeInRight");
        }, 300);

    }

    private loginSuccess(data: LoginResponse): void {
        this.addStatusMessage("Good afternoon, " + data.name);
        this.addStatusMessage("Setting up application...");

        let url = document.querySelector("input[name='url']") as HTMLInputElement;
        data.url = url.value;

        if (data.url == '' || data.url == '/') {
            let sys = document.querySelector("select[name='system']") as HTMLSelectElement;
            if (sys.selectedIndex == 0) {
                data.url = "/";
            }
            else {
                data.url = "/multi-order/";
            }
        }

        setTimeout(() => {
            this.postForm("login", data);
        }, 500);

    }


     
    private postForm(path: string, data: LoginResponse) {
        let form = document.createElement("form");
        form.setAttribute("method", "post");
        form.setAttribute("action", path);

        for (let key in data) {
            if (data.hasOwnProperty(key)) {
                const hiddenField = document.createElement("input");
                hiddenField.setAttribute("type", "hidden");
                hiddenField.setAttribute("name", key);
                hiddenField.setAttribute("value", data[key]);

                form.appendChild(hiddenField);
            }
        }

        document.body.appendChild(form);
        form.submit();
    }
}