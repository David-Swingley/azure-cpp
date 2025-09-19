
namespace PixComponents {
    namespace PixComponents.Dropdown {
        export type DropdownOptions = {
            closeOnClick?: boolean;
        }
    }

    export class Dropdown {
        private parent: HTMLElement;
        private closeOnClick: boolean;
        private visible: boolean;
        private content: HTMLElement;

        constructor(parent: HTMLElement, options?: PixComponents.Dropdown.DropdownOptions) {
            this.parent = parent;
            let { closeOnClick = true } = options;
            this.closeOnClick = closeOnClick;
            this.visible = false;
            this.init();
        }

        private init(): void {
            this.content = this.parent.querySelector(".dropdown-content") as HTMLElement;

            this.parent.addEventListener("click", (evt) => {
                let targetElement = evt.target as any; // clicked element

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
                let targetElement = evt.target as any; // clicked element

                if (!this.parent.contains(targetElement)) {
                    this.parent.classList.remove("show");
                    this.visible = false;
                }
            });
        }
    }
}