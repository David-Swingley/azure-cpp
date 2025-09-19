class Messages {
    private parent: HTMLDivElement;

    private errors: HTMLDivElement;
    private warnings: HTMLDivElement;
    private info: HTMLDivElement;

    private queueErrors: HTMLDivElement[];
    private queueWarnings: HTMLDivElement[];
    private queueInfo: HTMLDivElement[];

    constructor() {
        this.init();
    }

    private init(): void {
        this.parent = document.querySelector(".page-header-messages") as HTMLDivElement;

        this.parent.innerHTML = "";
        this.buildChildPanels();
    }

    private buildChildPanels() {
        this.errors = document.createElement('div');
        this.errors.className = "errors";
        this.parent.appendChild(this.errors);


        this.warnings = document.createElement('div');
        this.warnings.className = "warnings";
        this.parent.appendChild(this.warnings);


        this.info = document.createElement('div');
        this.info.className = "info";
        this.parent.appendChild(this.info);

        this.queueErrors = [];
        this.queueWarnings = [];
        this.queueInfo = [];
    }

    public Add(msgType: string, title: string, text: string) {
        let msg = this.buildMessage(title, text);
        let queue = null as HTMLDivElement[];

        switch (msgType) {
            case "errors":
                queue = this.queueErrors;
                break;

            case "warnings":
                queue = this.queueWarnings;
                break;

            case "info":
                queue = this.queueInfo;
                break;
        }

        queue.push(msg);
    }

    private buildMessage(title: string, text: string): HTMLDivElement {
        let div = document.createElement('div');
        div.className = "message";

        let titleSpan = document.createElement('span');
        titleSpan.className = "title";

        let titleText = document.createTextNode(title);
        titleSpan.appendChild(titleText);

        let textSpan = document.createElement('span');
        textSpan.className = "text";

        let textText = document.createTextNode(text);
        textSpan.appendChild(textText);

        div.appendChild(titleSpan);
        div.appendChild(textSpan);

        return div;
    }

    public Hide(msgType: string) {
        let queue = null as HTMLDivElement[];
        let panel = null as HTMLDivElement;

        switch (msgType) {
            case "errors":
                panel = this.errors;
                queue = this.queueErrors;
                break;

            case "warnings":
                panel = this.warnings;
                queue = this.queueWarnings;
                break;

            case "info":
                panel = this.info;
                queue = this.queueInfo;
                break;
        }

        panel.classList.remove('show');

        setTimeout(() => {
            queue.length = 0;
        }, 500);
    }

    public Show(msgType: string) {
        let queue = null as HTMLDivElement[];
        let panel = null as HTMLDivElement;

        switch (msgType) {
            case "errors":
                panel = this.errors;
                queue = this.queueErrors;
                break;

            case "warnings":
                panel = this.warnings;
                queue = this.queueWarnings;
                break;

            case "info":
                panel = this.info;
                queue = this.queueInfo;
                break;
        }

        panel.innerHTML = "";

        for (let x of queue) {
            panel.appendChild(x);
        }
        panel.classList.add('show');
    }

    public Clear(msgType: string) {
        let queue = null as HTMLDivElement[];

        switch (msgType) {
            case "errors":
                queue = this.queueErrors;
                break;

            case "warnings":
                queue = this.queueWarnings;
                break;

            case "info":
                queue = this.queueInfo;
                break;
        }

        queue.length = 0;
    }

}