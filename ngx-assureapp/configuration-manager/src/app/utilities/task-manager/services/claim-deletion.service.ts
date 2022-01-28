import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { ControlResponse, HookResponse, IEvent, ValueChangedResponse } from 'src/app/shared/models/app-models';

@Injectable({
  providedIn: 'root'
})
export class ClaimDeletionService implements IEvent {

  eventSubscription: Subject<boolean> = new Subject();
  valueChangeSubscription: Subject<boolean> = new Subject();

  valueChange: BehaviorSubject<ValueChangedResponse>;
  rendererHooks: BehaviorSubject<HookResponse>;
  layoutHooks: BehaviorSubject<HookResponse>;
  fieldHooks: BehaviorSubject<HookResponse>;
  controlEvents: BehaviorSubject<ControlResponse>;

  constructor() {
    this.valueChange = new BehaviorSubject<any>({});
    this.controlEvents = new BehaviorSubject<any>({});
    this.rendererHooks = new BehaviorSubject<any>({});
    this.eventInitializer();
  }

  save(data: any): Observable<any> {
    return new Observable((observer) => {
      observer.next({});
    });
  };

  private eventInitializer() {
    this.rendererHooks.pipe(takeUntil(this.eventSubscription)).subscribe((response: HookResponse) => {
      console.log('claim delete render hooks')
    });

    this.valueChange.pipe(takeUntil(this.valueChangeSubscription)).subscribe((response: ValueChangedResponse) => {
      console.log('claim delete value change hooks')
    });
  }
}
