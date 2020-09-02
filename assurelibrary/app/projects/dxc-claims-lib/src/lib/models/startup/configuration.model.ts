import { ICodes } from '../lookup/lookup.model';
import { HttpParams } from '@angular/common/http';
import { List } from 'immutable';

export interface IConfig {
  SERVER: { [key: string]: string };
  TIMEOUT: string;
  AUTHENTICATIONKEY: string;
  HELPLINK: string;
  REQUIRED: RequiredFormat;
  ButtonIcon: { [key: string]: string };
  Settings: { [key: string]: string };
  Resource: { [key: string]: string };
}


export enum RequiredFormat {
  UNDERLINE,
  STAR,
  BORDER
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


export enum EAction {
  ADD,
  ONLOAD,
  ONREADY,
  REMOVE,
  SELECT,
  CHANGE,
  DELETE,
  BLUR,
  FOCUS,
  PANELOPEN,
  AUTOCOMPLETEINIT,
  NOSELECTEDROW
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

export enum EMethod {
  GET,
  POST,
  PATCH,
  PUT,
  DELETE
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
