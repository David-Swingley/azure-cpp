
declare interface Window {
    app: AppContainer;
}

declare const app: AppContainer;
declare const axios: AxiosStatic;
declare const Choices: any;
declare const SlimSelect: any;
declare const Noty: any;
declare const agGrid: any;
declare const flatpickr: any;
declare const multi: any;
declare const Quill: any;
declare const Delta: any;
declare const htmlEditButton: any;
declare const Swal: any;
declare const TNV: any;

declare interface AppContainer {
    data: AppData;
    common: Common;
    editors: Editors;
    queue: any[];
    notifications: Notifications.Manager;
}

declare interface AppData {
    config: ConfigData;
    user: UserData;
    routing: RoutingData;
}

declare interface ConfigData {
    apiUrl: string;
    baseUrl: string;
}

declare interface UserData {
    id: number;
    name: string;
    key: string;
    expires: Date;
}

declare interface RoutingData {
    controller: string;
    action: string;
    xsrfToken: string;
}


declare interface Date {
    fp_incr(arg0: number);
}

interface HTMLSelectElement {
    slim?: any;
}