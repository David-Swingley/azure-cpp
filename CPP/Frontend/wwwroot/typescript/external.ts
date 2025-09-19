
interface LoginResponse {
    status: string;
    name: string;
    customerName: string;
    userId: number;
    customerId: number;
    key: string;
    loginType: number;
    url: string;
    intranetKey: string;
    telecommuteStates: string;
    telecommuteProvinces: string;
    usesEmployeeEmails: boolean;
} 

class Login {
    private loginButton: HTMLButtonElement;
    private emailInput: HTMLInputElement;
    private passwordInput: HTMLInputElement;
    private statusDiv: HTMLDivElement;


    constructor() {
        this.init();
    }

    private init(): void {
        this.loginButton = document.getElementById("login-button") as HTMLButtonElement;
        this.loginButton.addEventListener("click", (evt) => this.loginButtonClicked(evt));

        this.emailInput = document.getElementById("email-input") as HTMLInputElement;
        this.passwordInput = document.getElementById("password-input") as HTMLInputElement;

        this.emailInput.addEventListener("keyup", (event) => {
            if (event.key === "Enter") {
                this.tryLogin();
            }
        });

        this.passwordInput.addEventListener("keyup", (event) => {
            if (event.key === "Enter") {
                this.tryLogin();
            }
        });

        this.statusDiv = document.querySelector(".status-message") as HTMLDivElement;

        localStorage.setItem("expires", "");
    }

    private loginButtonClicked(evt: Event): void {
        this.tryLogin();
    }

    private tryLogin() {
        this.clearStatusMessages();

        if (this.validateLogin()) {

            this.loginButton.disabled = true;

            this.verifyLogin();
        }
    }

    private clearStatusMessages(): void {
        this.statusDiv.innerHTML = "";
    }

    private addStatusMessage(message: string, msgType?: string): void {
        let para = document.createElement("P");
        if (msgType === "error") {
            para.classList.add("error");
        }
        let t = document.createTextNode(message);
        para.appendChild(t);

        this.statusDiv.appendChild(para);
    }

    private validateLogin(): boolean {

        this.emailInput.classList.remove("invalid");
        this.passwordInput.classList.remove("invalid");

        if (this.emailInput.value === null || this.emailInput.value.trim() === "") {
            this.emailInput.classList.add("invalid");
            this.addStatusMessage("Username is required", "error");
            return false;
        }

        if (this.passwordInput.value === null || this.passwordInput.value.trim() === "") {
            this.passwordInput.classList.add("invalid");
            this.addStatusMessage("Password is required", "error");
            return false;
        }

        return true;
    }

    private verifyLogin(): void {
        this.addStatusMessage("Logging in. Please wait...");

        axios.post(app.data.config.apiUrl + 'login', {
            email: this.emailInput.value,
            password: this.passwordInput.value
        })
        .then((response) => {
            if (response.data.status === "valid") {
                this.loginSuccess(response.data);
            }
            else if (response.data.status === "password") {
                //this.changePassword(response.data);
                this.loginButton.disabled = false;
            }
            else {
                this.loginFailed();
            }
        })
        .catch((error) => {
            this.loginButton.disabled = false;
            console.log(error);
        });
    }

    private loginFailed(): void {
        this.clearStatusMessages();
        this.addStatusMessage("Login is invalid.  Please try again.", "error");
        this.loginButton.disabled = false;
    }

    private loginSuccess(data: LoginResponse): void {
        let prompt = "";
        let time = new Date();
        let hour = time.getHours();

        if (hour < 12) {
            prompt = "Good morning";
        }
        else if (hour < 18) {
            prompt = "Good afternoon";
        }
        else {
            prompt = "Good evening";
        }

        this.addStatusMessage(prompt + " " + data.name);

        let url = document.querySelector("input[name='url']") as HTMLInputElement;
        data.url = url.value;

        setTimeout(() => {
            this.postForm("/login", data);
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

class PasswordReset {
    private resetButton: HTMLButtonElement;
    private emailInput: HTMLInputElement;
    private statusDiv: HTMLDivElement;

    constructor() {
        this.init();
    }

    private init(): void {
        this.resetButton = document.getElementById("reset-button") as HTMLButtonElement;
        this.resetButton.addEventListener("click", (evt) => this.resetButtonClicked(evt));

        this.emailInput = document.getElementById("email-input") as HTMLInputElement;

        this.emailInput.addEventListener("keyup", (event) => {
            if (event.key === "Enter") {
                this.tryReset();
            }
        });

        this.statusDiv = document.querySelector(".status-message") as HTMLDivElement;
    }

    private resetButtonClicked(evt: Event): void {
        this.tryReset();
    }

    private tryReset() {
        this.clearStatusMessages();

        this.emailInput.classList.remove("invalid");

        if (this.emailInput.value === null || this.emailInput.value.trim() === "") {
            this.emailInput.classList.add("invalid");
            this.addStatusMessage("Email is required", "error");
            return false;
        }

        this.resetButton.disabled = true;

        this.requestReset();
    }


    private requestReset(): void {
        this.addStatusMessage("Sending reset email. Please wait...");

        axios.post(app.data.config.apiUrl + 'reset-password', {
            email: this.emailInput.value
        })
            .then((response) => {
                if (response.status === 204) {
                    this.clearStatusMessages();

                    let fe = document.querySelector(".form-element") as HTMLDivElement;
                    fe.style.display = "none";

                    this.resetButton.style.display = "none";

                    this.addStatusMessage("Thank you.  Your request has been sent");    
                    this.addStatusMessage("<a href='/'>Return to Homepage</a>");
                }
                else {
                    this.resetButton.disabled = false;
                }
            })
            .catch((error) => {
                this.resetButton.disabled = false;
                console.log(error);
            });
    }

    private clearStatusMessages(): void {
        this.statusDiv.innerHTML = "";
    }

    private addStatusMessage(message: string, msgType?: string): void {
        let para = document.createElement("P");
        if (msgType === "error") {
            para.classList.add("error");
        }

        //let t = document.createTextNode(message);
        para.innerHTML = message;

        this.statusDiv.appendChild(para);
    }
}


class Contact {

    private submitButton: HTMLButtonElement;
    private name: HTMLInputElement;
    private email: HTMLInputElement;
    private phone: HTMLInputElement;
    private message: HTMLTextAreaElement;

    private statusDiv: HTMLDivElement;

    constructor() {
        this.init();
    }

    private init(): void {
        this.submitButton = document.getElementById("submit-button") as HTMLButtonElement;
        this.submitButton.addEventListener("click", (evt) => this.submitButtonClicked(evt));

        this.name = document.getElementById("name") as HTMLInputElement;
        this.email = document.getElementById("email") as HTMLInputElement;
        this.phone = document.getElementById("phone") as HTMLInputElement;
        this.message = document.getElementById("message") as HTMLTextAreaElement;

        this.statusDiv = document.querySelector(".status-message") as HTMLDivElement;
    }

    private submitButtonClicked(evt: Event): void {
        this.trySend();
    }

    private trySend() {
        this.clearStatusMessages();

        this.name.classList.remove("invalid");

        if (this.name.value === null || this.name.value.trim() === "") {
            this.name.classList.add("invalid");
            this.addStatusMessage("Name is required", "error");
            return false;
        }

        if (this.email.value === null || this.email.value.trim() === "") {
            this.email.classList.add("invalid");
            this.addStatusMessage("Email address is required", "error");
            return false;
        }

        let re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!re.test(this.email.value)) {
            this.email.classList.add("invalid");
            this.addStatusMessage("Email address does not appear to be valid", "error");
            return false;
        }

        if (this.message.value === null || this.message.value.trim() === "") {
            this.message.classList.add("invalid");
            this.addStatusMessage("A message is required", "error");
            return false;
        }





        this.submitButton.disabled = true;

        this.sendRequest();
    }


    private sendRequest(): void {
        this.addStatusMessage("Sending request. Please wait...");

        var req = {} as any;

        req.name = this.name.value;
        req.email = this.email.value;
        req.phone = this.phone.value;
        req.message = this.message.value;

        axios.post(app.data.config.apiUrl + 'contact-us', req)
            .then((response) => {
                if (response.status === 204) {
                    this.clearStatusMessages();

                    let fe = document.querySelectorAll(".form-element") as unknown as HTMLDivElement[];
                    for(let e of fe){
                        e.style.display = "none";
                    }

                    let panel = document.querySelector(".form-panel") as HTMLDivElement;
                    panel.style.flex = "0 0 70px";
                    

                    this.submitButton.style.display = "none";

                    this.addStatusMessage("Thank you.  Your request has been sent");
                    this.addStatusMessage("<a href='/'>Return to Homepage</a>");
                }
                else {
                    this.submitButton.disabled = false;
                }
            })
            .catch((error) => {
                this.submitButton.disabled = false;
                console.log(error);
            });
    }

    private clearStatusMessages(): void {
        this.statusDiv.innerHTML = "";
    }

    private addStatusMessage(message: string, msgType?: string): void {
        let para = document.createElement("P");
        if (msgType === "error") {
            para.classList.add("error");
        }

        //let t = document.createTextNode(message);
        para.innerHTML = message;

        this.statusDiv.appendChild(para);
    }
}