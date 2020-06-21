import { ICodes } from '../lookup/lookup.model';
import { HttpParams } from '@angular/common/http';

export interface IConfig {
  SERVER: { [key: string]: string };
  TIMEOUT: string;
  AUTHENTICATIONKEY: string;
  HELPLINK: string;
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
  FOCUS
}

export interface IRequest {
  url: string;
  methodtype: EMethod;
  params?: HttpParams;
  body?: any;
  serverSideFilter?: boolean;
}

export interface IResponse {
  list: Array<any>;
  additionalParams: IAdditionalParams;
  state: string;
}

export interface IAdditionalParams {
  gridId: string;
  totalCount: number;
  pageSize: number;
}

export enum EMethod {
  GET,
  POST,
  PATCH
}
