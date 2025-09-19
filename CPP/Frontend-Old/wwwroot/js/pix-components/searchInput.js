var PixComponents;
(function (PixComponents_1) {
    let PixComponents;
    (function (PixComponents) {
        let SearchInput;
        (function (SearchInput) {
            class ResetEvent {
            }
            SearchInput.ResetEvent = ResetEvent;
            class SearchRequestedEvent {
                constructor(search) {
                    this.search = search;
                }
            }
            SearchInput.SearchRequestedEvent = SearchRequestedEvent;
        })(SearchInput = PixComponents.SearchInput || (PixComponents.SearchInput = {}));
    })(PixComponents || (PixComponents = {}));
    class SearchInput {
        constructor(parent, params) {
            this.resetDispatcher = new PixComponents_1.EventDispatcher();
            this.eventsDispatcher = new PixComponents_1.EventDispatcher();
            this.parentElement = this.validateElement(parent);
            let { placeholder = "Search...", width = 0, minInput = 2 } = params;
            this.placeholderText = placeholder;
            this.width = width;
            this.minInput = minInput;
            this.init();
        }
        init() {
            this.searchControl = document.createElement('div');
            this.searchControl.className = 'search-input-control';
            if (this.width > 0) {
                this.searchControl.style.width = this.width.toString() + "px";
            }
            let icon = document.createElement('span');
            icon.className = 'icon';
            let svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
            let use = document.createElementNS('http://www.w3.org/2000/svg', 'use');
            use.setAttributeNS('http://www.w3.org/1999/xlink', 'xlink:href', '/images/icons.svg#search');
            svg.appendChild(use);
            icon.appendChild(svg);
            this.searchControl.appendChild(icon);
            let input = document.createElement('input');
            input.type = "text";
            input.placeholder = this.placeholderText;
            this.searchControl.appendChild(input);
            this.button = document.createElement('button');
            this.button.innerText = "Search";
            this.searchControl.appendChild(this.button);
            input.addEventListener('keydown', async (event) => {
                if (event.key === "Enter") {
                    let search = input.value;
                    if (search.length >= this.minInput) {
                        const searchEvent = new PixComponents.SearchInput.SearchRequestedEvent(search);
                        this.fireSearchRequested(searchEvent);
                    }
                    return false;
                }
            });
            input.addEventListener('keyup', async (event) => {
                let search = input.value;
                if (search.trim().length === 0) {
                    this.fireResetEvent(new PixComponents.SearchInput.ResetEvent());
                }
            });
            this.button.addEventListener('click', async (event) => {
                let search = input.value;
                if (search.length >= this.minInput) {
                    const searchEvent = new PixComponents.SearchInput.SearchRequestedEvent(search);
                    this.fireSearchRequested(searchEvent);
                }
            });
            this.parentElement.appendChild(this.searchControl);
        }
        validateElement(elm) {
            const element = (typeof elm === 'string' ? document.querySelector(elm) : elm);
            if (!element) {
                throw new Error('Could not find element');
            }
            if (element.tagName !== 'DIV') {
                throw new Error('Element isnt of type div');
            }
            return element;
        }
        fireResetEvent(event) {
            this.resetDispatcher.fire(event);
        }
        onReset(handler) {
            this.resetDispatcher.subscribe(handler);
        }
        fireSearchRequested(event) {
            this.eventsDispatcher.fire(event);
        }
        onSearchRequested(handler) {
            this.eventsDispatcher.subscribe(handler);
        }
        Spin(show) {
            while (this.button.firstChild) {
                this.button.removeChild(this.button.firstChild);
            }
            if (show) {
                this.button.innerText = "Searching";
                this.button.classList.add("spin");
                let icon = document.createElement('span');
                icon.className = 'spin-icon';
                let svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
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
    PixComponents_1.SearchInput = SearchInput;
})(PixComponents || (PixComponents = {}));
