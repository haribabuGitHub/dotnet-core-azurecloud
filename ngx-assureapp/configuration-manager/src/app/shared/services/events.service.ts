import { Inject, Injectable, Optional } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { BehaviorSubject, Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { ControlResponse, HookResponse, IEvent, ValueChangedResponse } from '../models/app-models';
import * as _ from 'lodash';

@Injectable(
  {
    providedIn: 'root'
  }
)
export class EventsService {

  private valueChangeSubscription: {[key:string]: Subject<any>} = {};
  private eventProvider: IEvent = null;

  constructor(@Optional() private events?: BehaviorSubject<IEvent>) {
    if (this.events != null) {
      this.events.subscribe((service: IEvent) => {
        this.eventProvider = service;
      });
    }
  }

  rendererHookEvent(response: HookResponse) {
    if (this.eventProvider?.rendererHooks?.next) {
      this.eventProvider.rendererHooks.next(response);
    }
  }

  fieldHookEvent(response: HookResponse) {
    if (this.eventProvider?.fieldHooks?.next) {
      this.eventProvider.fieldHooks.next(response);
    }
  }

  layoutHookEvent(response: HookResponse) {
    if (this.eventProvider?.layoutHooks?.next) {
      this.eventProvider.layoutHooks.next(response);
    }
  }

  controlEvent(response: ControlResponse) {
    if (this.eventProvider?.controlEvents?.next) {
      this.eventProvider.controlEvents.next(response);
    }
  }

  valueChangeEvent(response: ValueChangedResponse) {
    if (this.eventProvider?.valueChange?.next) {
      this.eventProvider.valueChange.next(response);
    }
  }

  eventInit(view: any, formGroup: FormGroup) {
    if (view != null && formGroup != null) {
      let eventForControls = _.chain(view)
        .chain('group')
        .flatMap('section')
        .flatMap('Controls')
        .flatMap('displaycolumn')
        .flatMap('row')
        .value().filter(x => (x?.onchange != null || x?.onblur != null));

      eventForControls.forEach(element => {
        if (formGroup.contains(element.name)) {
          this.valueChangeSubscription[element.name] = new Subject<any>();
          formGroup.controls[element.name].valueChanges.pipe(takeUntil(this.valueChangeSubscription[element.name])).subscribe((event) => {
            const response: ControlResponse = {
              event: 'valueChange',
              data: event,
              control: element,
              form: formGroup
            };
            this.valueChangeEvent(response);
          });
        }
      });
    }
  }

}
