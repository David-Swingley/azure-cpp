namespace Modals {
    export type ModalOptions = {
        content?: string;
        showClose?: boolean;
    }

    export class BaseModal {
        private modalContainer: HTMLDivElement;
        private modalContent: HTMLDivElement;
        private closeButton: HTMLAnchorElement;

        private content: string;
        private showClose: boolean;

        constructor(params: Modals.ModalOptions) {

            let { content = "", showClose = true } = params;

            this.content = content;
            this.showClose = showClose;

            this.init();
        }

        private init(): void {
            this.modalContainer = document.createElement("div");
            this.modalContainer.className = "modal-container";
            this.modalContainer.classList.add('animated', 'faster');

            this.modalContent = document.createElement("div");
            this.modalContent.className = "modal-content";

            if (this.showClose) {
                this.closeButton = document.createElement("a");
                this.closeButton.href = "#";
                this.closeButton.className = "close-button";
                this.closeButton.innerHTML = "&times;";
                this.closeButton.addEventListener("click", () => {
                    this.Hide();
                });

                this.modalContainer.appendChild(this.closeButton);
            }

            this.modalContent.innerHTML = this.content;
            this.modalContainer.appendChild(this.modalContent);
        }

        protected SetContent(html: string) {
            this.content = html;
            this.modalContent.innerHTML = "";
            this.modalContent.innerHTML = this.content;
        }

        protected Show() {
            this.modalContainer.classList.remove("zoomOut");
            this.modalContainer.classList.add('zoomIn');

            document.body.appendChild(this.modalContainer);
            this.modalContainer.classList.add("visible");
        }

        protected Hide(immediate: boolean = false) {
            if (immediate) {
                this.modalContainer.classList.remove("visible");
                document.body.removeChild(this.modalContainer);
            }
            else {
                this.modalContainer.classList.remove("zoomIn");
                this.modalContainer.classList.add('zoomOut');
                setTimeout(() => {
                    this.modalContainer.classList.remove("visible");
                    document.body.removeChild(this.modalContainer);
                }, 300);
            }
        }
    }
}