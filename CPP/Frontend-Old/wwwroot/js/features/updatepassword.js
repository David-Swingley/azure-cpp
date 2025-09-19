/**
 * Handles the password updating
 */
class UpdatePassword {
    constructor() {
        this.init()
    }

    /**
     * adds the necessary event handlers
     */
    init = () =>{
        const email = window.localStorage.getItem('emailPassToChange');
        document.getElementById("email-pass-to-change").innerText = email;
        document.getElementById("update-password-input").onsubmit = function(e) {
            e.preventDefault();
            const isFilled = (value) => value.trim() !== "" ? true : false;
            const oldPass = document.getElementById("old-pass-check").value;
            const newPass = document.getElementById("update-pass").value;
            const newPassConfirm = document.getElementById("update-pass-confirm").value;
            if (isFilled(oldPass) && isFilled(newPass) && isFilled(newPassConfirm)){
                axios.post(app.data.config.apiUrl + "update-password", {
                    email: email,
                    password: oldPass,
                    newPassword: newPass,
                    newPasswordConfirm: newPassConfirm,
                }).then(res =>{
                    const { data } = res;
                    if (data.status === "valid"){
                        window.location = `https://${window.location.host}/myaccount`;
                    }else{
                        document.getElementById("password-error-message").style.display = "inline-block";
                    }
                }).catch(err =>{
                    console.log("There was an error");
                    console.log(err);
                })
            }
        }
    }
}