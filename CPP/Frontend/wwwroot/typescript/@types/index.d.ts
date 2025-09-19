
declare interface Window {
    app: AppContainer;
}

declare const app: AppContainer;
declare const axios: AxiosStatic;
declare const Noty: any;
declare const agGrid: any;
declare const flatpickr: any;
declare const Swal: any;
declare const TNV: any;

declare interface AppContainer {
    data: AppData;
    common: Common;
    notifications: Notifications.Manager;
    queue: any[];
    blockPageReady: boolean;
}

declare interface AppData {
    config: ConfigData;
    user: UserData;
    routing: RoutingData;
}

declare interface ConfigData {
    apiUrl: string;
    appUrl: string;
}

declare interface UserData {
    userId: number;
    name: string;
    customerId: number;
    customerName: string;
    customerIsDistributor: boolean;
    customerDefaultPlanYear: number;
    intranetKey: string;
    telecommuteStates: string;
    telecommuteProvinces: string;
    usesEmployeeEmails: boolean;
    key: string;
    loginType: number;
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
 