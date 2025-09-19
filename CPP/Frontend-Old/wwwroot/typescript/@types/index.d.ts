
declare interface Window {
    app: AppContainer;
}

declare const app: AppContainer;
declare const axios: AxiosStatic;
declare const Choices: any;
declare const SlimSelect: any;
declare const Noty: any;
declare const agGrid: any;

declare interface AppContainer {
    data: AppData;
    queue: any[];
}

declare interface AppData {
    config: ConfigData;
    user: UserData;
    routing: RoutingData;
}

declare interface ConfigData {
    apiUrl: string;
}

declare interface UserData {
    id: number;
    name: string;
    expires: Date;
}

declare interface RoutingData {
    controller: string;
    action: string;
    xsrfToken: string;
}
