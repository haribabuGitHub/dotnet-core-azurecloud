import { Injectable } from '@angular/core';
import { EMethod, IRequest } from '@dxc-technology/halstack-angular';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { HookResponse, ValueChangedResponse, IEvent, ControlResponse } from 'src/app/shared/models/app-models';
import { TaskManagerHelperService } from '../helper.service';

@Injectable({
  providedIn: 'root'
})
export class BesSchedulerService implements IEvent {
  eventSubscription: Subject<boolean> = new Subject();
  valueChangeSubscription: Subject<boolean> = new Subject();
  valueChange: BehaviorSubject<ValueChangedResponse>;
  rendererHooks: BehaviorSubject<HookResponse>;
  layoutHooks: BehaviorSubject<HookResponse>;
  fieldHooks: BehaviorSubject<HookResponse>;
  controlEvents: BehaviorSubject<ControlResponse>;

  constructor(private helper: TaskManagerHelperService) {

    this.valueChange = new BehaviorSubject<any>({});
    //this.eventInitializer();
  }

  save(data: any): Observable<any> {
    let request: IRequest = {
      url: 'besscheduler',
      methodtype: data?.data?.taskManager?.scheduleId == 0 ? EMethod.POST : EMethod.PUT,
      body: data.data
    };

    return this.helper.save(request);
  };
}
