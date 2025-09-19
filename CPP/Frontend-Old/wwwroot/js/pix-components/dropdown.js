var PixComponents;
(function (PixComponents) {
    class Dropdown {
        constructor(parent, options) {
            this.parent = parent;
            let { closeOnClick = true } = options;
            this.closeOnClick = closeOnClick;
            this.visible = false;
            this.init();
        }
        init() {
            this.content = this.parent.querySelector(".dropdown-content");
            this.parent.addEventListener("click", (evt) => {
                let targetElement = evt.target;
                if (this.visible) {
                    if (this.closeOnClick) {
                        this.parent.classList.remove("show");
                        this.visible = false;
                    }
                    else {
                        if (!this.content.contains(targetElement)) {
                            this.parent.classList.remove("show");
                            this.visible = false;
                        }
                    }
                }
                else {
                    this.parent.classList.add("show");
                    this.visible = true;
                }
            });
            document.addEventListener("click", (evt) => {
                let targetElement = evt.target;
                if (!this.parent.contains(targetElement)) {
                    this.parent.classList.remove("show");
                    this.visible = false;
                }
            });
        }
    }
    PixComponents.Dropdown = Dropdown;
})(PixComponents || (PixComponents = {}));
