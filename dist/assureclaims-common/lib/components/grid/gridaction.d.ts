export declare enum Action {
    SAVE = 0,
    RESTORE = 1,
    EXCEL = 2,
    PDF = 3,
    EDIT = 4,
    VISIBILTY = 5,
    REFRESH = 6
}
export declare const gridaction: ({
    value: Action;
    iconName: string;
    label: string;
    hide: boolean;
    name?: undefined;
} | {
    value: Action;
    iconName: string;
    label: string;
    hide: boolean;
    name: string;
})[];
export declare enum PagingAction {
    First = 0,
    Next = 1,
    Prev = 2,
    Last = 3
}
