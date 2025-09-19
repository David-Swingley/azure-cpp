
/// <reference path="./events.ts" />

namespace PixComponents {
    namespace PixComponents.FileInput {
        export type FileInputOptions = {
            placeholder?: string;
            width?: number;
        }
    }

    export class FileInput {
        private parentElement: HTMLDivElement;
        private fileControl: HTMLDivElement;
        private placeholderText: string;
        private width: number;
        private button: HTMLButtonElement;
        private input: HTMLInputElement;

        constructor(parent: any, params: PixComponents.FileInput.FileInputOptions) {
            this.parentElement = this.validateElement(parent);

            let { placeholder = "Please select a file...", width = 0 } = params;

            this.placeholderText = placeholder;
            this.width = width;
            this.init();
        }

        private init(): void {
            this.fileControl = document.createElement('div');
            this.fileControl.className = 'file-input-control';
            if (this.width > 0) {
                this.fileControl.style.width = this.width.toString() + "px";
            }

            let icon = document.createElement('span');
            icon.className = 'icon';
            let svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg')
            let use = document.createElementNS('http://www.w3.org/2000/svg', 'use');
            use.setAttributeNS('http://www.w3.org/1999/xlink', 'xlink:href', '/images/icons.svg#file-upload');
            svg.appendChild(use);
            icon.appendChild(svg);
            this.fileControl.appendChild(icon);

            this.input = document.createElement('input') as HTMLInputElement;
            this.input.type = "file";
            this.input.placeholder = this.placeholderText;
            this.fileControl.appendChild(this.input);

            this.button = document.createElement('button') as HTMLButtonElement;
            this.button.innerText = "Browse";
            this.fileControl.appendChild(this.button);

            //this.input.addEventListener('keydown', async (event) => {
            //    if (event.key === "Enter") {
            //        let search = this.input.value;
            //        if (search.length >= this.minInput) {
            //            const searchEvent = new PixComponents.SearchInput.SearchRequestedEvent(search);
            //            this.fireSearchRequested(searchEvent);
            //        }
            //        return false;
            //    }
            //});

            //this.input.addEventListener('keyup', async (event) => {
            //    let search = this.input.value;

            //    if (search.trim().length === 0) {
            //        this.fireResetEvent(new PixComponents.SearchInput.ResetEvent());
            //    }
            //});

            //this.button.addEventListener('click', async (event) => {
            //    let search = this.input.value;

            //    if (search.length >= this.minInput) {
            //        const searchEvent = new PixComponents.SearchInput.SearchRequestedEvent(search);
            //        this.fireSearchRequested(searchEvent);
            //    }
            //});


            this.parentElement.appendChild(this.fileControl);
        }


        private validateElement(elm) {
            const element = (typeof elm === 'string' ? document.querySelector(elm) : elm);
            if (!element) {
                throw new Error('Could not find element');
            }
            if (element.tagName !== 'DIV') {
                throw new Error('Element isnt of type div');
            }
            return element;
        }

        //private fireResetEvent(event: PixComponents.FileInput.IResetEvent) {
        //    this.resetDispatcher.fire(event);
        //}

        //private resetDispatcher = new EventDispatcher<PixComponents.FileInput.IResetEvent>();
        //public onReset(handler: Handler<PixComponents.FileInput.IResetEvent>) {
        //    this.resetDispatcher.subscribe(handler);
        //}

        //private fireSearchRequested(event: PixComponents.FileInput.ISearchEvent) {
        //    this.eventsDispatcher.fire(event);
        //}

        //private eventsDispatcher = new EventDispatcher<PixComponents.FileInput.ISearchEvent>();
        //public onSearchRequested(handler: Handler<PixComponents.FileInput.ISearchEvent>) {
        //    this.eventsDispatcher.subscribe(handler);
        //}


        public SetInputValue(val: string) {
            this.input.value = val;
        }

        public Spin(show: boolean) {
            while (this.button.firstChild) {
                this.button.removeChild(this.button.firstChild);
            }

            if (show) {
                this.button.innerText = "Uploading";
                this.button.classList.add("spin");

                let icon = document.createElement('span');
                icon.className = 'spin-icon';
                let svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg')
                let use = document.createElementNS('http://www.w3.org/2000/svg', 'use');
                use.setAttributeNS('http://www.w3.org/1999/xlink', 'xlink:href', '/images/icons.svg#spinner');

                svg.appendChild(use);
                icon.appendChild(svg);
                this.button.appendChild(icon);
            }
            else {
                this.button.innerText = "Browse";
                this.button.classList.remove("spin");
            }
        }
    }
}