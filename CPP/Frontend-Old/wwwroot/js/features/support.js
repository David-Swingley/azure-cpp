/**
 * Contact page
 */
class Support extends CheckIfLoggedIn {
  constructor() {
    super();
    this.init = this.init.bind(this);
    this.init();
  }

  /**
   * Checks if the user is logged in or not
   * calls the appropriate handlers.
   * Adds event handler to submit contact as well
   */
  init = () => {
    const submitElement = document.getElementById("contact-submit-button");
    submitElement.addEventListener("click", function () {
      const name = document.getElementById("your-name-contact").value.trim();
      const number = document
        .getElementById("your-number-contact")
        .value.trim();
      const email = document.getElementById("your-email-contact").value.trim();
      const subject = document.getElementById("subject-contact").value.trim();
      const message = document.getElementById("message-contact").value.trim();
      if (name && number && email && subject && message) {
        axios
          .post(app.data.config.apiUrl + "contact-us", {
            name: document.getElementById("your-name-contact").value,
            phoneNumber: document.getElementById("your-number-contact").value,
            email: document.getElementById("your-email-contact").value,
            subject: document.getElementById("subject-contact").value,
            message: document.getElementById("message-contact").value,
          })
          .then((res) => {
            window.location = window.location.origin + "/homepage";
          })
          .catch((err) => {
            console.log(err);
          });
      } else {
        document.getElementById("contact-inputs-blank").style.display = "block";
      }
    });
  };
}
