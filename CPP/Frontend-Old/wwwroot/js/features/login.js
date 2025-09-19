/** Handles the login page */
class Login {

    constructor(){
        this.incorrectCounter = 0;
        this.init = this.init.bind(this);
        this.handleLogin = this.handleLogin.bind(this);
        this.addEventListeners = this.addEventListeners.bind(this);
        this.handleLoginFromInputs = this.handleLoginFromInputs.bind(this);
    
        this.init();
    }

    /**
     * Initializes elements
     */
    init() {
        this.addEventListeners();
    }

    /**
     * Adds event listeners to the various elements
     */
    addEventListeners(){
        const loginElement = document.getElementById("login-form");
        const emailElement = document.getElementById("email-address-login");
        const passwordElement = document.getElementById("password-login");
        const handleLogin = this.handleLogin;
        const handleLoginFromInputs = this.handleLoginFromInputs;
        loginElement.addEventListener("submit", function(e){
            handleLogin(e);
        });
        emailElement.addEventListener("keydown", function(e){
            handleLoginFromInputs(e, emailElement, passwordElement);
        })
        passwordElement.addEventListener("keydown", function(e){
            handleLoginFromInputs(e, emailElement, passwordElement);
        })
    }
    
    /**
     * prevents the default form action handles logins
     * in the case of valid and invalid user info
     */
    handleLogin(e) {
        e.preventDefault();
        const email = document.getElementById("email-address-login").value.trim();
        const password = document.getElementById("password-login").value.trim();
        const _this = this;
        if(password !== "" && email !== ""){
            axios.post(app.data.config.apiUrl + "login", {
                email: email,
                password: password,
            }).then(res =>{
                const { data } = res;
                if (data.status === "valid"){
                    const {
                        customerName,
                        customerId,
                        key,
                        loginType,
                    } = data;
                    document.cookie = `email=${email}`;
                    document.cookie = `companyName=${customerName}`;
                    document.cookie = `customerId=${customerId}`;
                    document.cookie = `customerName=${customerName}`;
                    document.cookie = `userType=${loginType}`;
                    window.location = window.location + "homepage";
                }else{
                    const invalidInfoMsg = document.getElementById("invalid-email-or-pass");
                    if (!invalidInfoMsg.style.display){
                        document.getElementById("no-email-pass-msg").style.display = "none";
                        invalidInfoMsg.style.display = "block";
                    }else{
                        invalidInfoMsg.innerHTML = `Invalid email/password (${++_this.incorrectCounter})`;
                    }
                    
                }
            }).catch(err =>{
                console.log("There was an error");
                console.log(err);
            })
        }else {
            document.getElementById("no-email-pass-msg").style.display = "block";
            document.getElementById("invalid-email-or-pass").style.display = "none";
        }
        
    }

    /**
     * prevents the default form action handles logins
     * in the case of valid and invalid user info
     * @param {HTMLElement} emailElement - the element for email input
     * @param {HTMLElement} passwordElement - the element for password input
     */
    handleLoginFromInputs(e, emailElement, passwordElement){
        if (e.keyCode == 13){
            if (emailElement.value && passwordElement.value){
                this.handleLogin(e);
            }
        }
    }
}