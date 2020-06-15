import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';

@Injectable({
  providedIn: 'root'
})
export class MessageService {

  constructor(
    private toastr: ToastrService
  ) {
  }

  Success(message: string, header?: string) {
    this.toastr.success(message, header, {
      disableTimeOut: true,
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

  private Custom(message: string) {
  }
}
