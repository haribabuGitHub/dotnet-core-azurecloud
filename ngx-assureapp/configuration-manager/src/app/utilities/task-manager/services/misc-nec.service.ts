import { Injectable } from '@angular/core';
import { EMethod, IRequest, MessageService } from '@dxc-technology/halstack-angular';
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
  rendererHookSubscription: Subject<boolean> = new Subject();
  valueChange: BehaviorSubject<ValueChangedResponse>;
  rendererHooks: BehaviorSubject<HookResponse>;
  layoutHooks: BehaviorSubject<HookResponse>;
  fieldHooks: BehaviorSubject<HookResponse>;
  controlEvents: BehaviorSubject<ControlResponse>;

  constructor(private helper: TaskManagerHelperService ,private messageService: MessageService) {
    this.valueChange = new BehaviorSubject<any>({});
    this.rendererHooks = new BehaviorSubject<HookResponse>(null);
    this.eventInitializer();
  }

  save(data: any): Observable<any> {
    let request: IRequest = {
      url: '1099-MISCAndNEC',
      methodtype: data?.data?.taskManager?.scheduleId == 0 ? EMethod.POST : EMethod.PUT,
      body: data.data
    };
       if(this.OnbeforeSaveValidation(data.data)){
        return this.helper.save(request);
       }
  };

  private OnbeforeSaveValidation(data){
    let resourses = this.helper.resources;
    var regex = /^[0-9\.]*$/;
    var regex2 = /^[a-zA-Z0-9\_\- ]*$/;
    if(data.optionSetName =="" || data.optionSetName==null){
      this.messageService.Error(resourses.optsetvalidation?.description);
      return false;
    }
    else if (((data.dateFrom == "" || data.dateFrom == null) && data.dateRange == true)) {              
      this.messageService.Error(resourses.fromdatevalidation?.description);
      return false;
    }
    else if (((data.dateTo == "" || data.dateTo == null) && data.dateRange == true)) {              
      this.messageService.Error(resourses.todatevalidation?.description);
      return false;
    }
    else if(data.transactionTypeBox13A.length >0 && data.transactionTypeBox14A.length>0){
      let isDuplicate=false;
      data.transactionTypeBox13A.forEach( function (value) {
        if(!isDuplicate){
          data.transactionTypeBox14A.forEach(function (value1) {
              if (value1.shortCode == value.shortCode) {
                isDuplicate = true;         
              }           
          })
        }
      });
      if(isDuplicate){
        this.messageService.Error(resourses.transtypevalidation?.description);
        return false;
      }
    }
    else if(data.payersToExportA.length<=0)
    {
      this.messageService.Error(resourses.paytoexportvalidation?.description);
        return false;
    }
    else{
      if(data.dateRange == false && data.monthlyExtract==false && data.weeklyExtract==false){
          if (data.fiscalYear < 1900 || !regex.test(data.fiscalYear)) {
            this.messageService.Error(resourses.taxyearvalidation?.description);
            return false;  
          }   
        }
        else {
          if (data.dateRange == true) {
               let fromDate=new Date(data.dateFrom.substr(0,4),data.dateFrom.substr(4,2)-1,data.dateFrom.substr(6,2));
               let toDate = new Date(data.dateTo.substr(0,4),data.dateTo.substr(4,2)-1,data.dateTo.substr(6,2));

              if (fromDate > toDate) {
                this.messageService.Error(resourses.datecompvalidation?.description);
                return false;
              }
          }
      }
    }
    return true;    
  }

  private eventInitializer() {

    this.rendererHooks.pipe(takeUntil(this.rendererHookSubscription)).subscribe((response: HookResponse) => {
      switch(response?.event){
       case 'ngAfterViewInit' :

            let optionSetName = response.form.get('optionSetName').value;
              if(optionSetName !=null && optionSetName !=""){
                response.form.get('optionSetName').disable();
              }

              let dateRange = response.form.get('dateRange').value;
              if(dateRange)
              this.onDateRangeChange(response, dateRange);

              let payerExport = response.form.get('specifcBankAcCheckbox').value;
              this.onPayerExportChange(response, payerExport);

              let rollUppayments = response.form.get('rollUpPayments').value;
              if(!rollUppayments)
              this.onRollUpPaymentChange(response, rollUppayments);

              let monthlyExtract = response.form.get('monthlyExtract').value;
              if(monthlyExtract)
              this.lastMonthExtractChange(response, monthlyExtract);

              let weeklyExtract = response.form.get('weeklyExtract').value;
              if(weeklyExtract)
              this.weeklyExtractChange(response, weeklyExtract);

              let exportAllPymts = response.form.get('exportAllPymts').value;
              if(exportAllPymts)
              this.exportAllPymtsChange(response, exportAllPymts);

       break;
      }

    });


    this.valueChange.pipe(takeUntil(this.valueChangeSubscription)).subscribe((response: ValueChangedResponse) => {
      let resourses = this.helper.resources;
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
        case 'ignoreTaxIDErrors':
          this.ignoreTaxID(response);
          break;
        case 'rollUpPayments':
          this.onRollUpPaymentChange(response);
          break;
        case 'monthlyExtract':
          this.lastMonthExtractChange(response);
          break;
        case 'weeklyExtract':
          this.weeklyExtractChange(response);
          break;
        case 'exportAllPymts':
          this.exportAllPymtsChange(response);
          break;
      }
    });
  }

  private onPayerExportChange(response, editPayer = null) {
    editPayer = editPayer == null ? response.data : editPayer;
    if (editPayer == true) {
      response.form.get('bankAccountsA').enable();
    }
     else if(editPayer == false) {
      response.form.get('bankAccountsA').disable();
    }
  }

  private ignoreTaxID(response){
    let resourses = this.helper.resources;
    if(response.data==true){
      this.messageService.Warning(resourses.ignoretaxvalidation?.description);
    }
  }

  private onBankAccountChange(response) {
    if (response.data && response.data.length > 0) {
      this.helper.getBankAccounts(response.data).pipe(take(1)).subscribe((data: any) => {
        response.form.get('bankAccountsA').setValue(data);
      });
    }
  }
  private lastMonthExtractChange(response, editLastMonth = null) {
    editLastMonth = editLastMonth == null ? response.data : editLastMonth;
    if (editLastMonth == true) {
      response.form.get('fiscalYear').disable({ emitEvent: false });
      response.form.get('weeklyExtract').disable({ emitEvent: false });
      response.form.get('dateRange').disable({ emitEvent: false });
    }
    else if(editLastMonth == false){
      response.form.get('fiscalYear').enable({ emitEvent: false });
      response.form.get('weeklyExtract').enable({ emitEvent: false });
      response.form.get('dateRange').enable({ emitEvent: false });
    }
  }
  private exportAllPymtsChange(response, editExport = null) {
    editExport = editExport == null ? response.data : editExport;
    if (editExport == true) {
      response.form.get('transactionTypeA').disable({ emitEvent: false });
      response.form.get('reserveTypeA').disable({ emitEvent: false });
    }
    else if(editExport == false){
      response.form.get('transactionTypeA').enable({ emitEvent: false });
      response.form.get('reserveTypeA').enable({ emitEvent: false });
    }
  }

  private weeklyExtractChange(response, editWeekly = null) {
    editWeekly = editWeekly == null ? response.data : editWeekly;
    if (editWeekly == true) {
      response.form.get('fiscalYear').disable({ emitEvent: false });
      response.form.get('monthlyExtract').disable({ emitEvent: false });
      response.form.get('dateRange').disable({ emitEvent: false });
    }
    else if(editWeekly == false) {
      response.form.get('fiscalYear').enable({ emitEvent: false });
      response.form.get('monthlyExtract').enable({ emitEvent: false });
      response.form.get('dateRange').enable({ emitEvent: false });
    }
  }
  private onRollUpPaymentChange(response, editRoll = null) {
    editRoll = editRoll == null ? response.data : editRoll;
    if (editRoll == true) {
      response.form.get('exportPayeesWithTotalPaid').enable({ emitEvent: false });
    }
    else if(editRoll == false){
      response.form.get('exportPayeesWithTotalPaid').setValue('');
      response.form.get('exportPayeesWithTotalPaid').disable({ emitEvent: false });
    }
  }
  private onDateRangeChange(response, dateRange = null) {
    dateRange = dateRange == null ? response.data : dateRange;
    if (dateRange == true) {
      response.form.get('dateFrom').enable({ emitEvent: false });
      response.form.get('dateTo').enable({ emitEvent: false });
      response.form.get('weeklyExtract').disable({ emitEvent: false });
      response.form.get('monthlyExtract').disable({ emitEvent: false });
      response.form.get('fiscalYear').setValue('');
      response.form.get('fiscalYear').disable({ emitEvent: false });
    }
    else if(dateRange == false) {
      response.form.get('dateFrom').disable({ emitEvent: false });
      response.form.get('dateTo').disable({ emitEvent: false });
      response.form.get('weeklyExtract').enable({ emitEvent: false });
      response.form.get('monthlyExtract').enable({ emitEvent: false });
      response.form.get('fiscalYear').enable({ emitEvent: false });
    }
  }

}
