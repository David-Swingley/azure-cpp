
class Editors {

    private common: Common;
    private dirtyEditors: any[];

    private enabled: boolean = false;

    constructor(common: Common) {
        this.common = common;
        this.init();
    }

    private init(): void {
        this.dirtyEditors = [];
        this.enabled = false;
    }

    public Enable(): void {
        if (!this.enabled) {
            this.setupInputEditors();
            this.setupTextAreas();
            this.setupSelectEditors();
            this.setupToggleEditors();

            this.enabled = true;
        }

    }

    private setupInputEditors(): void {
        const editors = document.querySelectorAll('.content input.pix-input');
        for (let i = 0, n = editors.length; i < n; i++) {
            editors[i].addEventListener('input', (evt) => {
                let input = evt.target as HTMLInputElement;
                input.classList.remove('invalid');

                if (input.value !== input.getAttribute("data-old-value")) {
                    if (this.dirtyEditors.indexOf(input) < 0) {
                        this.dirtyEditors.push(input);
                        this.common.RaiseDirtyEvent();
                    }
                }
                else {
                    this.dirtyEditors.splice(this.dirtyEditors.indexOf(input), 1);
                }

                this.checkDirtyState();
            });
        }
    }

    private setupTextAreas(): void {
        const editors = document.querySelectorAll('.content .pix-text-area > textarea');
        for (let i = 0, n = editors.length; i < n; i++) {
            editors[i].addEventListener('input', (evt) => {
                let textarea = evt.target as HTMLTextAreaElement;
                textarea.classList.remove('invalid');

                if (textarea.value !== textarea.getAttribute("data-old-value")) {
                    if (this.dirtyEditors.indexOf(textarea) < 0) {
                        this.dirtyEditors.push(textarea);
                        this.common.RaiseDirtyEvent();
                    }
                }
                else {
                    this.dirtyEditors.splice(this.dirtyEditors.indexOf(textarea), 1);
                }

                this.checkDirtyState();
            });
        }
    }

    private setupSelectEditors(): void {
        const editors = document.querySelectorAll('.content select.pix-select');
        for (let i = 0, n = editors.length; i < n; i++) {
            let selectElement = editors[i] as HTMLSelectElement;
            let placeholder = selectElement.getAttribute('placeholder') || "Please select a value";
            let shouldClose = false;

            if (selectElement.getAttribute('multiple')) {
                shouldClose = false;
            }
            else {
                shouldClose = true;

                let firstOption = selectElement.querySelector("option:first-child") as HTMLOptionElement;
                if (firstOption !== null) {
                    if (firstOption.value === "") {  //placeholder, set data attribute for slimselect
                        firstOption.setAttribute("data-placeholder", "true");
                    }
                }
            }

            let allowSearch = false;

            if (selectElement.getAttribute('allow-search') === 'true')
                allowSearch = true;


            let tabIndex = 0;

            if (selectElement.getAttribute('tabindex') !== "")
                tabIndex = parseInt(selectElement.getAttribute('tabindex'));

            let select = new SlimSelect({
                select: selectElement,
                placeholder: placeholder,
                deselectLabel: '<span class="red">✖</span>',
                showSearch: allowSearch,
                closeOnSelect: shouldClose,
                allowDeselect: true,
                tabIndex: tabIndex
            });

            select.set(selectElement.getAttribute('value'));

            selectElement.addEventListener('change', (evt) => {
                const select = evt.target as HTMLSelectElement;
                select.classList.remove('invalid');

                if (select.value !== select.getAttribute("data-old-value")) {
                    if (this.dirtyEditors.indexOf(select) < 0) {
                        this.dirtyEditors.push(select);
                        this.common.RaiseDirtyEvent();
                    }
                }
                else {
                    this.dirtyEditors.splice(this.dirtyEditors.indexOf(select), 1);
                }

                this.checkDirtyState();
            });
        }

        //// add custom method to slimselect to convert values into required structure
        //if (editors.length > 0) {
        //    SlimSelect.prototype.getCustomValueArray = function () {
        //        var val = {};
        //        var selected = this.data.getSelected();
        //        if (this.config.isMultiple) {
        //            var outputSelected = [];
        //            for (var i = 0; i < selected.length; i++) {
        //                val = {};
        //                val.iD = selected[i].value;
        //                val.name = selected[i].text;

        //                outputSelected.push(val);
        //            }
        //            return outputSelected;
        //        }
        //        else {
        //            val = {};
        //            val.iD = selected ? selected.value : '';
        //            val.name = selected ? selected.text : '';
        //            return val;
        //        }
        //    };
        //}
    }

    private setupToggleEditors(): void {
        const editors = document.querySelectorAll('.content .pix-toggle > input');
        for (let i = 0, n = editors.length; i < n; i++) {
            editors[i].addEventListener('change', (evt) => {
                let toggle = evt.target as HTMLInputElement;
                toggle.classList.remove('invalid');

                if (toggle.checked)
                    toggle.value = "True";
                else
                    toggle.value = "False";

                if (toggle.value !== toggle.getAttribute("data-old-value")) {
                    if (this.dirtyEditors.indexOf(toggle) < 0) {
                        this.dirtyEditors.push(toggle);
                        this.common.RaiseDirtyEvent();
                    }
                }
                else {
                    this.dirtyEditors.splice(this.dirtyEditors.indexOf(toggle), 1);
                }

                this.checkDirtyState();
            });
        }
    }


    private checkDirtyState(): void {
        if (this.dirtyEditors.length === 0) {
            if (!this.common.OtherEditorsChangingState) {
                this.common.ResetDirtyState();
                this.common.messages.Clear("errors");
                this.common.messages.Hide("errors");
            }
        }
    }

    private getAllComponentsToCheck(): HTMLElement[] {
        let components = [];

        let inputs = document.querySelectorAll('.content input.pix-input');

        for (var i = 0, n = inputs.length; i < n; i++) {
            components.push(inputs[i]);
        }

        let selects = document.querySelectorAll('.content select.pix-select');

        for (var i = 0, n = selects.length; i < n; i++) {
            components.push(selects[i]);
        }


        let textareas = document.querySelectorAll('.content .pix-text-area > textarea');

        for (var i = 0, n = textareas.length; i < n; i++) {
            components.push(textareas[i]);
        }

        return components;
    }

    public IsValid(): boolean {
        this.common.messages.Clear("errors");

        let needToCheck = this.getAllComponentsToCheck() as HTMLElement[];
        let anyFailed = false;

        for (var i = 0, n = needToCheck.length; i < n; i++) {
            let failed = false;
            switch (needToCheck[i].nodeName) {
                case "INPUT":
                    failed = this.validateInput(needToCheck[i] as HTMLInputElement);
                    break;

                case "SELECT":
                    failed = this.validateSelect(needToCheck[i] as HTMLSelectElement);
                    break;

                case "TEXTAREA":
                    failed = this.validateTextArea(needToCheck[i] as HTMLTextAreaElement);
                    break;
            }

            if (failed) {
                anyFailed = true;
            }
        }

        if (anyFailed) {
            this.common.messages.Show("errors");
        }
        else {
            this.common.messages.Hide("errors");
        }

        return !anyFailed;
    }

    private validateInput(elem: HTMLInputElement): boolean {
        let anyFailed = false;

        if (elem.getAttribute("required") === "True") {
            if (elem.value.trim().length <= 0) {
                this.populateErrorMessageByType(elem, "required");
                anyFailed = true;
            }
        }

        if (elem.getAttribute("maxlength") != null) {
            let len = parseInt(elem.getAttribute("maxlength"));
            if (elem.value.length > len) {
                this.populateErrorMessageByType(elem, "maxlength", len);
                anyFailed = true;
            }
        }

        if (elem.getAttribute("minlength") != null) {
            let len = parseInt(elem.getAttribute("minlength"));
            if (elem.value.length < len) {
                this.populateErrorMessageByType(elem, "minlength", len);
                anyFailed = true;
            }
        }

        if (elem.getAttribute("type") === "email" && elem.value.trim().length > 0) {
            let re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!re.test(elem.value)) {
                this.populateErrorMessageByType(elem, "email");
                anyFailed = true;
            }
        }

        return anyFailed;
    }

    private validateTextArea(elem: HTMLTextAreaElement): boolean {
        let anyFailed = false;

        //if (elem.getAttribute("required") === "True") {
        //    if (elem.value.trim().length <= 0) {
        //        this.populateErrorMessageByType(elem, "required");
        //        anyFailed = true;
        //    }
        //}

        if (elem.getAttribute("maxlength") != null) {
            let len = parseInt(elem.getAttribute("maxlength"));
            if (elem.value.length > len) {
                this.populateErrorMessageByType(elem, "maxlength", len);
                anyFailed = true;
            }
        }

        //if (elem.getAttribute("minlength") != null) {
        //    let len = parseInt(elem.getAttribute("minlength"));
        //    if (elem.value.length < len) {
        //        this.populateErrorMessageByType(elem, "minlength", len);
        //        anyFailed = true;
        //    }
        //}

        return anyFailed;
    }


    private validateSelect(elem: HTMLSelectElement): boolean {
        let anyFailed = false;

        if (elem.getAttribute("required") === "True") {
            if (elem.value.trim().length <= 0) {
                this.populateErrorMessageByType(elem, "required");
                anyFailed = true;
            }
        }

        return anyFailed;
    }


    public SetCurrentAsNew(): void {
        let elements = this.dirtyEditors;

        for (var i = 0, n = elements.length; i < n; i++) {
            let element = elements[i];
            let value = element.value;
            element.setAttribute("data-old-value", value);
        }

        this.dirtyEditors = [];

        this.common.ResetDirtyState();
        this.common.messages.Clear("errors");
        this.common.messages.Hide("errors");
    }



    private populateErrorMessageByType(elem: HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement, errorType: string, num?: number): void{
        elem.classList.add("invalid");

        let name = elem.name;
        let desc = "";

        if (elem.getAttribute("data-display-name") != null) {
            name = elem.getAttribute("data-display-name");
        }

        switch (errorType) {
            case "required":
                desc = "The " + name + " field is required and cannot be empty";
                if (elem.getAttribute("data-val-required-msg") != null) {
                    desc = elem.getAttribute("data-val-required-msg");
                }
                break;

            case "email":
                desc = "The " + name + " field must be a valid email address format";
                if (elem.getAttribute("data-val-email-msg") != null) {
                    desc = elem.getAttribute("data-val-email-msg");
                }
                break;

            case "maxlength":
                desc = "The " + name + " field cannot be longer than " + num + " characters";
                if (elem.getAttribute("data-val-maxlength-msg") != null) {
                    desc = elem.getAttribute("data-val-maxlength-msg");
                }
                break;

            case "minlength":
                desc = "The " + name + " field must be at least " + num + " characters";
                if (elem.getAttribute("data-val-minlength-msg") != null) {
                    desc = elem.getAttribute("data-val-minlength-msg");
                }
                break;
        }

        this.common.messages.Add("errors", name, desc);
    }


    public MapEditorsToJObject(targetElement: string = ""): {} {
        let obj = {};
        let elements = [] as any[];
        let targetParent = null as HTMLElement;

        if (targetElement === "") {
            targetParent = document.querySelector(".content") as HTMLDivElement;
        }
        else {
            targetParent = document.querySelector(targetElement) as HTMLDivElement;
        }

        elements = targetParent.querySelectorAll("input.pix-id, input.pix-input, .pix-toggle > input, select.pix-select, .pix-text-area > textarea") as unknown as any[];

        for (var i = 0, n = elements.length; i < n; i++) {
            let element = elements[i];
            let name = element.name;
            let value = element.value;

            if (element.id === "") { //if id is blank, it's some sort of utility input
                continue;
            }

            if (!value.trim()) {
                value = null;
            }

            if (name.indexOf(".") > 0) {
                let idx = name.indexOf(".");
                let parent = name.substring(0, idx);
                let child = name.substring(idx + 1);
                obj[parent] = obj[parent] || {};

                if (element.type === 'checkbox') {
                    obj[parent][child] = element.checked;
                }
                //else if (element.type === 'select-one' || element.type === 'select-multiple') {
                //    obj[parent][child] = element.slim.getCustomValueArray();
                //}
                else {
                    obj[parent][child] = value;
                }
            }
            else {
                if (element.type === 'checkbox') {
                    obj[name] = element.checked;
                }
                //else if (element.type === 'select-one' || element.type === 'select-multiple') {
                //    obj[name] = element.slim.getCustomValueArray();
                //}
                else {
                    obj[name] = value;
                }
            }
        }

        return obj;
    }



    public MapEditorsToPatch(targetElement: string = ""): any[] {
        let obj = [];

        let elements = [] as any[];
        let targetParent = null as HTMLElement;

        if (targetElement === "") {
            targetParent = document.querySelector(".content") as HTMLDivElement;
        }
        else {
            targetParent = document.querySelector(targetElement) as HTMLDivElement;
        }

        elements = this.dirtyEditors;

        for (var i = 0, n = elements.length; i < n; i++) {
            let element = elements[i];
            let name = element.name;
            let value = element.value;

            if (element.id === "") { //if id is blank, it's some sort of utility input
                continue;
            }

            if (!value.trim()) {
                value = null;
            }

            let patch = {} as any;
            patch.op = "replace";
            patch.path = "/" + name;

            if (element.type === 'checkbox') {
                patch.value = element.checked;
            }
            else {
                patch.value = value;
            }

            obj.push(patch);

            //if (name.indexOf(".") > 0) {
            //    let idx = name.indexOf(".");
            //    let parent = name.substring(0, idx);
            //    let child = name.substring(idx + 1);
            //    obj[parent] = obj[parent] || {};

            //    if (element.type === 'checkbox') {
            //        obj[parent][child] = element.checked;
            //    }
            //    //else if (element.type === 'select-one' || element.type === 'select-multiple') {
            //    //    obj[parent][child] = element.slim.getCustomValueArray();
            //    //}
            //    else {
            //        obj[parent][child] = value;
            //    }
            //}
            //else {
            //    if (element.type === 'checkbox') {
            //        obj[name] = element.checked;
            //    }
            //    //else if (element.type === 'select-one' || element.type === 'select-multiple') {
            //    //    obj[name] = element.slim.getCustomValueArray();
            //    //}
            //    else {
            //        obj[name] = value;
            //    }
            //}
        }

        return obj;
    }

    public MapEditorsToJSON(targetElement: string = ""): string {
        return JSON.stringify(this.MapEditorsToJObject(targetElement));
    }
}