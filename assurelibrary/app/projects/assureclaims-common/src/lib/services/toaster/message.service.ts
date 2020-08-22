import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';

@Injectable({
  providedIn: 'root'
})
export class MessageService {
  toasterTime = 2000;
  constructor(
    private toastr: ToastrService,
    private config: ConfigurationsetupService

  ) {

  }

  Success(message: string, header?: string) {
    this.toastr.success(message, header, {
      timeOut: parseInt(this.config.configservice.Settings.toasterDisplayTime, 0),
      positionClass: 'toast-bottom-right',
    });
  }

  Error(message: string, header?: string) {
    this.toastr.error(message, header, {
      disableTimeOut: true,
      positionClass: 'toast-top-full-width',
    });
  }

  Warning(message: string, header?: string) {
    this.toastr.warning(message, header, {
      disableTimeOut: true,
      positionClass: 'toast-top-full',
    });
  }

  Info(message: string, header?: string) {
    this.toastr.info(message, header, {
      disableTimeOut: true,
      positionClass: 'toast-bottom-right',
    });
  }

  Clear(toastId?: number){
    this.toastr.clear(toastId);
  }

  private Custom(message: string) {
  }
}
