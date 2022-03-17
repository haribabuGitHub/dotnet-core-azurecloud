import { FormGroup } from "@angular/forms";
import { IRequest } from "@dxc-technology/halstack-angular";
import { BehaviorSubject, Observable } from "rxjs";
import { EventEmitter } from "stream";


export enum LayoutMode {
    tab = 1,
    accordion = 2,
    section = 3
}

export interface ValueChangedResponse {
    event: {},
    data: any,
    control: any,
    form: FormGroup

}

export interface HookResponse {
    event: {},
    from: 'engine' | 'layout' | 'fields',
    data: any,
    control: any,
    form: FormGroup
}

export interface ControlResponse {
    event: {},
    data: any,
    control: any,
    form: FormGroup
}

export interface LookupRequest {
    resources: IRequest,
    lookupData?: IRequest,
    state: IRequest
}

export interface UserRequest {
    myUserData?: IRequest,
    userData?: IRequest,
    groupData?: IRequest,
    userState?: IRequest,
    groupState?: IRequest,
    userLookupResources: IRequest,
    otherResources: IRequest
}

export interface IEvent {
    valueChange: BehaviorSubject<ValueChangedResponse>;
    rendererHooks: BehaviorSubject<HookResponse>;
    layoutHooks: BehaviorSubject<HookResponse>;
    fieldHooks: BehaviorSubject<HookResponse>;
    controlEvents: BehaviorSubject<ControlResponse>;
    save: (data: any) => Observable<any>;
}
