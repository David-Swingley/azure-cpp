/**
 * multi.js
 * A user-friendly replacement for select boxes with multiple attribute enabled.
 *
 * Author: Fabian Lindfors
 * License: MIT
 */
var multi = (function () {
    var disabled_limit = false; // This will prevent to reset the "disabled" because of the limit at every click

    // Helper function to trigger an event on an element
    var trigger_event = function (type, el) {
        var e = document.createEvent("HTMLEvents");
        e.initEvent(type, false, true);
        el.dispatchEvent(e);
    };

    // Toggles the target option on the select
    var toggle_option = function (select, event, settings) {
        var option = select.options[event.target.getAttribute("multi-index")];

        if (option.disabled) {
            return;
        }

        option.selected = !option.selected;

        // Check if there is a limit and if is reached
        var limit = settings.limit;
        if (limit > -1) {
            // Count current selected
            var selected_count = 0;
            for (var i = 0; i < select.options.length; i++) {
                if (select.options[i].selected) {
                    selected_count++;
                }
            }

            // Reached the limit
            if (selected_count === limit) {
                this.disabled_limit = true;

                // Trigger the function (if there is)
                if (typeof settings.limit_reached === "function") {
                    settings.limit_reached();
                }

                // Disable all non-selected option
                for (var x = 0; x < select.options.length; x++) {
                    var optNS = select.options[x];

                    if (!optNS.selected) {
                        optNS.setAttribute("disabled", true);
                    }
                }
            } else if (this.disabled_limit) {
                // Enable options (only if they weren't disabled on init)
                for (var y = 0; y < select.options.length; y++) {
                    var optS = select.options[y];

                    if (optS.getAttribute("data-origin-disabled") === "false") {
                        optS.removeAttribute("disabled");
                    }
                }

                this.disabled_limit = false;
            }
        }

        trigger_event("change", select);
    };

    // Refreshes an already constructed multi.js instance
    var refresh_select = function (select, settings) {

        var selectedScrollTop = select.wrapper.selected.scrollTop;
        var non_selectedScrollTop = select.wrapper.non_selected.scrollTop;

        // Clear columns
        select.wrapper.selected.innerHTML = "";
        select.wrapper.non_selected.innerHTML = "";

        select.wrapper.column1.innerHTML = "";
        select.wrapper.column2.innerHTML = "";

        // Add headers to columns
        if (settings.non_selected_header && settings.selected_header) {
            var non_selected_header = document.createElement("div");
            var selected_header = document.createElement("div");

            non_selected_header.className = "header";
            selected_header.className = "header";

            non_selected_header.innerText = settings.non_selected_header;
            selected_header.innerText = settings.selected_header;

            select.wrapper.column1.appendChild(non_selected_header);
            select.wrapper.column2.appendChild(selected_header);
        }

        select.wrapper.column1.appendChild(select.wrapper.non_selected);
        select.wrapper.column2.appendChild(select.wrapper.selected);

        // Get search value
        if (select.wrapper.search) {
            var query = select.wrapper.search.value;
        }

        // Current group
        var item_group = null;
        var current_optgroup = null;

        // Loop over select options and add to the non-selected and selected columns
        for (var i = 0; i < select.options.length; i++) {
            var option = select.options[i];

            var value = option.value;
            var label = option.textContent || option.innerText;

            var row = document.createElement("a");
            row.tabIndex = 0;
            row.className = "item";
            row.innerText = label;
            row.setAttribute("role", "button");
            row.setAttribute("data-value", value);
            row.setAttribute("multi-index", i);

            if (option.disabled) {
                row.className += " disabled";
            }

            // Add row to selected column if option selected
            if (option.selected) {
                row.className += " selected";
                var clone = row.cloneNode(true);
                select.wrapper.selected.appendChild(clone);
            }

            // Create group if entering a new optgroup
            if (
                option.parentNode.nodeName === "OPTGROUP" &&
                option.parentNode !== current_optgroup
            ) {
                current_optgroup = option.parentNode;
                item_group = document.createElement("div");
                item_group.className = "item-group";

                if (option.parentNode.label) {
                    var groupLabel = document.createElement("span");
                    groupLabel.innerHTML = option.parentNode.label;
                    groupLabel.className = "group-label";
                    item_group.appendChild(groupLabel);
                }

                select.wrapper.non_selected.appendChild(item_group);
            }

            // Clear group if not inside optgroup
            if (option.parentNode === select) {
                item_group = null;
                current_optgroup = null;
            }

            // Apply search filtering
            if (
                !query || (query && label.toLowerCase().indexOf(query.toLowerCase()) > -1)
            ) {
                // Append to group if one exists, else just append to wrapper
                if (item_group !== null) {
                    item_group.appendChild(row);
                } else {
                    select.wrapper.non_selected.appendChild(row);
                }
            }
        }

        select.wrapper.selected.scrollTop = selectedScrollTop;
        select.wrapper.non_selected.scrollTop = non_selectedScrollTop;
    };

    // Intializes and constructs an multi.js instance
    var init = function (select, settings) {
        /**
         * Set up settings (optional parameter) and its default values
         *
         * Default values:
         * enable_search : true
         * search_placeholder : "Search..."
         */
        settings = typeof settings !== "undefined" ? settings : {};

        settings["enable_search"] =
            typeof settings["enable_search"] !== "undefined"
                ? settings["enable_search"]
                : true;
        settings["search_placeholder"] =
            typeof settings["search_placeholder"] !== "undefined"
                ? settings["search_placeholder"]
                : "Search...";
        settings["non_selected_header"] =
            typeof settings["non_selected_header"] !== "undefined"
                ? settings["non_selected_header"]
                : null;
        settings["selected_header"] =
            typeof settings["selected_header"] !== "undefined"
                ? settings["selected_header"]
                : null;
        settings["limit"] =
            typeof settings["limit"] !== "undefined"
                ? parseInt(settings["limit"])
                : -1;
        if (isNaN(settings["limit"])) {
            settings["limit"] = -1;
        }

        // Check if already initalized
        if (typeof select.dataset.multijs !== 'undefined') {
            return;
        }

        // Make sure element is select and multiple is enabled
        if (select.nodeName !== "SELECT" || !select.multiple) {
            return;
        }

        // Hide select
        select.style.display = "none";
        select.setAttribute("data-multijs", true);

        // Start constructing selector
        var wrapper = document.createElement("div");
        wrapper.className = "multi-wrapper";

        // Add search bar
        if (settings.enable_search) {
            var search = document.createElement("input");
            search.className = "search-input";
            search.type = "text";
            search.setAttribute("placeholder", settings.search_placeholder);

            search.addEventListener("input", function () {
                refresh_select(select, settings);
            });

            wrapper.appendChild(search);
            wrapper.search = search;
        }

        var columnContainer = document.createElement("div");
        columnContainer.className = "columnContainer";
        wrapper.appendChild(columnContainer);
        wrapper.columnContainer = columnContainer;

        // Add columns for selected and non-selected
        var column1 = document.createElement("div");
        column1.className = "column";

        var column2 = document.createElement("div");
        column2.className = "column";

        wrapper.columnContainer.appendChild(column1);
        wrapper.columnContainer.appendChild(column2);

        wrapper.column1 = column1;
        wrapper.column2 = column2;

        // Add columns for selected and non-selected
        var non_selected = document.createElement("div");
        non_selected.className = "non-selected-wrapper";

        var selected = document.createElement("div");
        selected.className = "selected-wrapper";

        // Add click handler to toggle the selected status
        wrapper.addEventListener("click", function (event) {
            if (event.target.getAttribute("multi-index")) {
                toggle_option(select, event, settings);
            }
        });

        // Add keyboard handler to toggle the selected status
        wrapper.addEventListener("keypress", function (event) {
            var is_action_key = event.keyCode === 32 || event.keyCode === 13;
            var is_option = event.target.getAttribute("multi-index");

            if (is_option && is_action_key) {
                // Prevent the default action to stop scrolling when space is pressed
                event.preventDefault();
                toggle_option(select, event, settings);
            }
        });

        column1.appendChild(non_selected);
        column2.appendChild(selected);

        wrapper.non_selected = non_selected;
        wrapper.selected = selected;

        select.wrapper = wrapper;

        // Add multi.js wrapper after select element
        select.parentNode.insertBefore(wrapper, select.nextSibling);

        // Save current state
        for (var i = 0; i < select.options.length; i++) {
            var option = select.options[i];
            option.setAttribute("data-origin-disabled", option.disabled);
        }

        // Initialize selector with values from select element
        refresh_select(select, settings);

        // Refresh selector when select values change
        select.addEventListener("change", function () {
            refresh_select(select, settings);
        });

        return wrapper;
    };

    return init;
})();
