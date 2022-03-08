import { Injectable } from '@angular/core';
import { EMethod, IRequest } from '@dxc-technology/halstack-angular';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';
import { HookResponse, ValueChangedResponse, IEvent, ControlResponse } from 'src/app/shared/models/app-models';
import { TaskManagerHelperService } from '../helper.service';

@Injectable({
  providedIn: 'root'
})
export class MiscNecService implements IEvent {
  eventSubscription: Subject<boolean> = new Subject();
  valueChangeSubscription: Subject<boolean> = new Subject();
  valueChange: BehaviorSubject<ValueChangedResponse>;
  rendererHooks: BehaviorSubject<HookResponse>;
  layoutHooks: BehaviorSubject<HookResponse>;
  fieldHooks: BehaviorSubject<HookResponse>;
  controlEvents: BehaviorSubject<ControlResponse>;

  constructor(private helper: TaskManagerHelperService) {
    this.valueChange = new BehaviorSubject<any>({});
    //this.controlEvents = new BehaviorSubject<any>({});
    //this.rendererHooks = new BehaviorSubject<any>({});
    this.eventInitializer();
  }

  save(data: any): Observable<any> {
    let request: IRequest = {
      url: '1099-MISCAndNEC',
      methodtype: data?.data?.taskManager?.scheduleId == 0 ? EMethod.POST : EMethod.PUT,
      body: data.data
    };
      return this.helper.save(request);
  };


  private eventInitializer() {
    this.valueChange.pipe(takeUntil(this.valueChangeSubscription)).subscribe((response: ValueChangedResponse) => {
      switch (response.control?.name) {
        case 'dateRange':
          this.onDateRangeChange(response);
          break;
        case 'specifcBankAcCheckbox':
          this.onPayerExportChange(response);
          break;
        case 'payersToExportA':
          this.onBankAccountChange(response);
          break;
      }
    });
  }

  private onPayerExportChange(response) {
    if (response.data == true) {
      response.form.get('bankAccountsA').disable();
    } else {
      response.form.get('bankAccountsA').enable();
    }
  }
  private onBankAccountChange(response) {
    if (response.data && response.data.length > 0) {
      this.helper.getBankAccounts(response.data).pipe(take(1)).subscribe((data: any) => {
        response.form.get('bankAccountsA').setValue(data);
      });
    }
  }
  private onDateRangeChange(response) {
    if (response.data == true) {
      response.form.get('dateFrom').enable();
      response.form.get('dateTo').enable();
      response.form.get('weeklyExtract').disable();
      response.form.get('monthlyExtract').disable();
      response.form.get('fiscalYear').disable();
    }
    else {
      response.form.get('dateFrom').disable();
      response.form.get('dateTo').disable();
      response.form.get('dateFrom').setValue('');
      response.form.get('dateTo').setValue('');
      response.form.get('weeklyExtract').enable();
      response.form.get('monthlyExtract').enable();
      response.form.get('fiscalYear').enable();
    }
  }

}
