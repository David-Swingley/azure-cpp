/** Handle forgot password functionality */
class ForgotPassword {
    /**
     * calls the initializer function
     */
    constructor(){
        this.init();
    }

    /**
     * adds event listener to add functionality to
     * forgot password element
     */
    init = () =>{
        const forgotPassElement = document.getElementById("forgot-password-input");
        forgotPassElement.addEventListener("submit", (e) =>{
            e.preventDefault();
            axios.post(app.data.config.apiUrl + "password-reset",{
                "email": document.getElementById("forgot-password").value,
            }).then(res =>{
                window.location.href = app.data.config.appURL;
            })
        })
    }
}