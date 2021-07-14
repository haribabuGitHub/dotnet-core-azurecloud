interface LoaderState {
    show: boolean;
}
export declare class LoaderService {
    private loaderSubject;
    loaderState: import("rxjs").Observable<LoaderState>;
    constructor();
    show(): void;
    hide(): void;
}
export {};
