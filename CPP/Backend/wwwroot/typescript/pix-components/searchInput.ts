
/// <reference path="./events.ts" />

namespace PixComponents {
    namespace PixComponents.SearchInput {
        export interface ISearchEvent {
            search: string;
        }

        export interface IResetEvent {
        }

        export class ResetEvent implements IResetEvent {
        }

        export class SearchRequestedEvent implements ISearchEvent {
            constructor(search: string) {
                this.search = search;
            }
            search: string;
        }

        export type SearchInputOptions = {
            placeholder?: string;
            width?: number;
            minInput?: number;
        }
    }

    export class SearchInput {
        private parentElement: HTMLDivElement;
        private searchControl: HTMLDivElement;
        private placeholderText: string;
        private width: number;
        private minInput: number;
        private button: HTMLButtonElement;
        private input: HTMLInputElement;

        constructor(parent: any, params: PixComponents.SearchInput.SearchInputOptions) {
            this.parentElement = this.validateElement(parent);

            let { placeholder = "Search...", width = 0, minInput = 2 } = params;

            this.placeholderText = placeholder;
            this.width = width;
            this.minInput = minInput;
            this.init();
        }

        private init(): void {
            this.searchControl = document.createElement('div');
            this.searchControl.className = 'search-input-control';
            if (this.width > 0) {
                this.searchControl.style.width = this.width.toString() + "px";
            }

            let icon = document.createElement('span');
            icon.className = 'icon';
            let svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg')
            let use = document.createElementNS('http://www.w3.org/2000/svg', 'use');
            use.setAttributeNS('http://www.w3.org/1999/xlink', 'xlink:href', '/images/icons.svg#search');
            svg.appendChild(use);
            icon.appendChild(svg);
            this.searchControl.appendChild(icon);

            this.input = document.createElement('input') as HTMLInputElement;
            this.input.type = "text";
            this.input.placeholder = this.placeholderText;
            this.searchControl.appendChild(this.input);

            this.button = document.createElement('button') as HTMLButtonElement;
            this.button.innerText = "Search";
            this.searchControl.appendChild(this.button);

            this.input.addEventListener('keydown', async (event) => {
                if (event.key === "Enter") {
                    let search = this.input.value;
                    if (search.length >= this.minInput) {
                        const searchEvent = new PixComponents.SearchInput.SearchRequestedEvent(search);
                        this.fireSearchRequested(searchEvent);
                    }
                    return false;
                }
            });

            this.input.addEventListener('keyup', async (event) => {
                let search = this.input.value;

                if (search.trim().length === 0) {
                    this.fireResetEvent(new PixComponents.SearchInput.ResetEvent());
                }
            });

            this.button.addEventListener('click', async (event) => {
                let search = this.input.value;

                if (search.length >= this.minInput) {
                    const searchEvent = new PixComponents.SearchInput.SearchRequestedEvent(search);
                    this.fireSearchRequested(searchEvent);
                }
            });


            this.parentElement.appendChild(this.searchControl);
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

        private fireResetEvent(event: PixComponents.SearchInput.IResetEvent) {
            this.resetDispatcher.fire(event);
        }

        private resetDispatcher = new EventDispatcher<PixComponents.SearchInput.IResetEvent>();
        public onReset(handler: Handler<PixComponents.SearchInput.IResetEvent>) {
            this.resetDispatcher.subscribe(handler);
        }

        private fireSearchRequested(event: PixComponents.SearchInput.ISearchEvent) {
            this.eventsDispatcher.fire(event);
        }

        private eventsDispatcher = new EventDispatcher<PixComponents.SearchInput.ISearchEvent>();
        public onSearchRequested(handler: Handler<PixComponents.SearchInput.ISearchEvent>) {
            this.eventsDispatcher.subscribe(handler);
        }

        public get value(): string {
            return this.input.value;
        }

        public SetInputValue(val: string) {
            this.input.value = val;
        }

        public Spin(show: boolean) {
            while (this.button.firstChild) {
                this.button.removeChild(this.button.firstChild);
            }

            if (show) {
                this.button.innerText = "Searching";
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
                this.button.innerText = "Search";
                this.button.classList.remove("spin");
            }
        }
    }
}