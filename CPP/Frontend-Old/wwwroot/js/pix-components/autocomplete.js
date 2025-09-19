var PixComponents;
(function (PixComponents_1) {
    function Autocomplete(settings) {
        const doc = document;
        const container = doc.createElement("div");
        const containerStyle = container.style;
        const userAgent = navigator.userAgent;
        const mobileFirefox = userAgent.indexOf("Firefox") !== -1 && userAgent.indexOf("Mobile") !== -1;
        const debounceWaitMs = settings.debounceWaitMs || 0;
        const keyUpEventName = mobileFirefox ? "input" : "keyup";
        let items = [];
        let inputValue = "";
        let minLen = 1;
        const showOnFocus = settings.showOnFocus;
        let selected;
        let keypressCounter = 0;
        let debounceTimer;
        if (settings.minLength !== undefined) {
            minLen = settings.minLength;
        }
        if (!settings.input) {
            throw new Error("input undefined");
        }
        const input = settings.input;
        container.className = "autocomplete " + (settings.className || "");
        containerStyle.position = "fixed";
        function detach() {
            const parent = container.parentNode;
            if (parent) {
                parent.removeChild(container);
            }
        }
        function clearDebounceTimer() {
            if (debounceTimer) {
                window.clearTimeout(debounceTimer);
            }
        }
        function attach() {
            if (!container.parentNode) {
                doc.body.appendChild(container);
            }
        }
        function containerDisplayed() {
            return !!container.parentNode;
        }
        function clear() {
            keypressCounter++;
            items = [];
            inputValue = "";
            selected = undefined;
            detach();
        }
        function updatePosition() {
            if (!containerDisplayed()) {
                return;
            }
            containerStyle.height = "auto";
            containerStyle.width = input.offsetWidth + "px";
            const inputRect = input.getBoundingClientRect();
            const top = inputRect.top + input.offsetHeight;
            let maxHeight = window.innerHeight - top;
            if (maxHeight < 0) {
                maxHeight = 0;
            }
            containerStyle.top = top + "px";
            containerStyle.bottom = "";
            containerStyle.left = inputRect.left + "px";
            containerStyle.maxHeight = maxHeight + "px";
            if (settings.customize) {
                settings.customize(input, inputRect, container, maxHeight);
            }
        }
        function update() {
            while (container.firstChild) {
                container.removeChild(container.firstChild);
            }
            let render = function (item, currentValue) {
                const itemElement = doc.createElement("div");
                itemElement.textContent = item.label || "";
                return itemElement;
            };
            if (settings.render) {
                render = settings.render;
            }
            let renderGroup = function (groupName, currentValue) {
                const groupDiv = doc.createElement("div");
                groupDiv.textContent = groupName;
                return groupDiv;
            };
            if (settings.renderGroup) {
                renderGroup = settings.renderGroup;
            }
            const fragment = doc.createDocumentFragment();
            let prevGroup = "#9?$";
            items.forEach(function (item) {
                if (item.group && item.group !== prevGroup) {
                    prevGroup = item.group;
                    const groupDiv = renderGroup(item.group, inputValue);
                    if (groupDiv) {
                        groupDiv.className += " group";
                        fragment.appendChild(groupDiv);
                    }
                }
                const div = render(item, inputValue);
                if (div) {
                    div.addEventListener("click", function (ev) {
                        settings.onSelect(item, input);
                        clear();
                        ev.preventDefault();
                        ev.stopPropagation();
                    });
                    if (item === selected) {
                        div.className += " selected";
                    }
                    fragment.appendChild(div);
                }
            });
            container.appendChild(fragment);
            if (items.length < 1) {
                if (settings.emptyMsg) {
                    const empty = doc.createElement("div");
                    empty.className = "empty";
                    empty.textContent = settings.emptyMsg;
                    container.appendChild(empty);
                }
                else {
                    clear();
                    return;
                }
            }
            attach();
            updatePosition();
            updateScroll();
        }
        function updateIfDisplayed() {
            if (containerDisplayed()) {
                update();
            }
        }
        function resizeEventHandler() {
            updateIfDisplayed();
        }
        function scrollEventHandler(e) {
            if (e.target !== container) {
                updateIfDisplayed();
            }
            else {
                e.preventDefault();
            }
        }
        function keyupEventHandler(ev) {
            const keyCode = ev.which || ev.keyCode || 0;
            const ignore = [38, 13, 27, 39, 37, 16, 17, 18, 20, 91, 9];
            for (const key of ignore) {
                if (keyCode === key) {
                    return;
                }
            }
            if (keyCode === 40 && containerDisplayed()) {
                return;
            }
            startFetch(0);
        }
        function updateScroll() {
            const elements = container.getElementsByClassName("selected");
            if (elements.length > 0) {
                let element = elements[0];
                const previous = element.previousElementSibling;
                if (previous && previous.className.indexOf("group") !== -1 && !previous.previousElementSibling) {
                    element = previous;
                }
                if (element.offsetTop < container.scrollTop) {
                    container.scrollTop = element.offsetTop;
                }
                else {
                    const selectBottom = element.offsetTop + element.offsetHeight;
                    const containerBottom = container.scrollTop + container.offsetHeight;
                    if (selectBottom > containerBottom) {
                        container.scrollTop += selectBottom - containerBottom;
                    }
                }
            }
        }
        function selectPrev() {
            if (items.length < 1) {
                selected = undefined;
            }
            else {
                if (selected === items[0]) {
                    selected = items[items.length - 1];
                }
                else {
                    for (let i = items.length - 1; i > 0; i--) {
                        if (selected === items[i] || i === 1) {
                            selected = items[i - 1];
                            break;
                        }
                    }
                }
            }
        }
        function selectNext() {
            if (items.length < 1) {
                selected = undefined;
            }
            if (!selected || selected === items[items.length - 1]) {
                selected = items[0];
                return;
            }
            for (let i = 0; i < (items.length - 1); i++) {
                if (selected === items[i]) {
                    selected = items[i + 1];
                    break;
                }
            }
        }
        function keydownEventHandler(ev) {
            const keyCode = ev.which || ev.keyCode || 0;
            if (keyCode === 38 || keyCode === 40 || keyCode === 27) {
                const containerIsDisplayed = containerDisplayed();
                if (keyCode === 27) {
                    clear();
                }
                else {
                    if (!containerDisplayed || items.length < 1) {
                        return;
                    }
                    keyCode === 38
                        ? selectPrev()
                        : selectNext();
                    update();
                }
                ev.preventDefault();
                if (containerIsDisplayed) {
                    ev.stopPropagation();
                }
                return;
            }
            if ((keyCode === 9 || keyCode === 13) && selected) {
                settings.onSelect(selected, input);
                ev.preventDefault();
                clear();
            }
        }
        function focusEventHandler() {
            if (showOnFocus) {
                startFetch(1);
            }
        }
        function startFetch(trigger) {
            const savedKeypressCounter = ++keypressCounter;
            const val = input.value;
            if (val.length >= minLen || trigger === 1) {
                clearDebounceTimer();
                debounceTimer = window.setTimeout(function () {
                    settings.fetch(val, function (elements) {
                        if (keypressCounter === savedKeypressCounter && elements) {
                            items = elements;
                            inputValue = val;
                            selected = items.length > 0 ? items[0] : undefined;
                            update();
                        }
                    }, 0);
                }, trigger === 0 ? debounceWaitMs : 0);
            }
            else {
                clear();
            }
        }
        function blurEventHandler() {
            setTimeout(() => {
                if (doc.activeElement !== input) {
                    clear();
                }
            }, 200);
        }
        container.addEventListener("mousedown", function (evt) {
            evt.stopPropagation();
            evt.preventDefault();
        });
        function destroy() {
            input.removeEventListener("focus", focusEventHandler);
            input.removeEventListener("keydown", keydownEventHandler);
            input.removeEventListener(keyUpEventName, keyupEventHandler);
            input.removeEventListener("blur", blurEventHandler);
            window.removeEventListener("resize", resizeEventHandler);
            doc.removeEventListener("scroll", scrollEventHandler, true);
            clearDebounceTimer();
            clear();
            keypressCounter++;
        }
        input.addEventListener("keydown", keydownEventHandler);
        input.addEventListener(keyUpEventName, keyupEventHandler);
        input.addEventListener("blur", blurEventHandler);
        input.addEventListener("focus", focusEventHandler);
        window.addEventListener("resize", resizeEventHandler);
        doc.addEventListener("scroll", scrollEventHandler, true);
        return {
            destroy
        };
    }
    PixComponents_1.Autocomplete = Autocomplete;
})(PixComponents || (PixComponents = {}));
