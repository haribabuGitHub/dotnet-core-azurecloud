import { ICodes } from '../lookup/lookup.model';
import { HttpParams } from '@angular/common/http';
export interface IConfig {
    SERVER: {
        [key: string]: string;
    };
    TIMEOUT: string;
    AUTHENTICATIONKEY: string;
    HELPLINK: string;
    REQUIRED: RequiredFormat;
    ButtonIcon: {
        [key: string]: string;
    };
    Settings: {
        [key: string]: string;
    };
    Resource: {
        [key: string]: string;
    };
}
export declare enum RequiredFormat {
    UNDERLINE = 0,
    STAR = 1,
    BORDER = 2
}
export interface IFormat {
    addressConfig: IAddressAutocomplete;
    commonValidations: any;
    regionalFormats: any;
    settings: ISetting;
}
interface IAddressAutocomplete {
    apiTypeVendor: ICodes;
    minLength: number;
    useAutoComplete: boolean;
}
interface ISetting {
    allowNoteClaimantLevel: boolean;
    allowSaveState: boolean;
    attachment: string;
    baseCurrency: ICodes;
    buildVersion: string;
    globalsetting: GlobalSetting;
    gridType: string;
    gstnLength: string;
    isAllowNotification: boolean;
    memoHeight: string;
    notificationDuration: number;
    notificationPopupDuration: number;
    toasterDisplayTime: number;
    typeaheadEntity: string;
    typeaheadOthers: number;
    userlocal: ILocaleI;
    utilitySetting: IUtility;
    windowPopupCount: string;
}
interface GlobalSetting {
    isEntityRoleOn: boolean;
}
interface ILocaleI {
    culture: string;
    dateFormat: string;
    languageId: string;
    languageName: string;
    timeFormat: string;
}
interface IUtility {
    isNoRequiredField: boolean;
}
export declare enum EAction {
    ADD = 0,
    ONLOAD = 1,
    ONREADY = 2,
    REMOVE = 3,
    SELECT = 4,
    CHANGE = 5,
    DELETE = 6,
    BLUR = 7,
    FOCUS = 8,
    PANELOPEN = 9,
    AUTOCOMPLETEINIT = 10,
    NOSELECTEDROW = 11
}
export interface IRequest {
    url: string;
    methodtype: EMethod;
    params?: HttpParams;
    body?: any;
    serverSideFilter?: boolean;
}
export interface IResponse {
    _embedded: Array<any>;
    count: number;
    pageSize: number;
    currentPageNumber: number;
    start: number;
    total: number;
    _links: any;
}
export interface IAdditionalParams {
    gridId: string;
    totalCount: number;
    pageSize: number;
}
export declare enum EMethod {
    GET = 0,
    POST = 1,
    PATCH = 2,
    PUT = 3,
    DELETE = 4
}
export interface OrghEntity {
    shortCode: string;
    label: string;
    value: number;
}
export interface Button {
    rel: string;
    title: string;
    type?: string;
    disabled?: boolean;
}
export {};
