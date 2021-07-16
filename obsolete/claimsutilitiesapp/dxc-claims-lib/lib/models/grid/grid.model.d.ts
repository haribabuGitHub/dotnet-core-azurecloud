import { IRequest } from '../startup/configuration.model';
export declare class Environment {
}
export declare enum EPaging {
    FIRST = 0,
    PREVIOUS = 1,
    NEXT = 2,
    LAST = 3,
    MOVETO = 4
}
export interface IEventResponse {
    eventtype: EventType;
    cell?: any;
    data?: any;
}
export interface IEventRequest {
    eventtype: EventType;
    gridConfiguration: IRequest;
}
export declare enum EventType {
    RELOAD = 0,
    SELECTION = 1,
    CLICK = 2
}
export interface IResource {
    title: string;
    refresh: string;
    setting: string;
    save: string;
    edit: string;
    reload: string;
    hideshow: string;
    pdf: string;
    excel: string;
    columneditlabel: string;
    columneditsave: string;
    columndisplaylabel: string;
    columndisplaysave: string;
}
export declare enum RowSelectionType {
    SINGLE = "single",
    MULTI = "multiple"
}
export declare const DefaultColumnSize = 3;
