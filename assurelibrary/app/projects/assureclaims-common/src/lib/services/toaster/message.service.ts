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
    this.toastr.success(message, header);
  }

  Error(message: string, header?: string) {
    this.toastr.error(message, header);
  }

  Warning(message: string, header?: string) {
    this.toastr.warning(message, header);
  }

  Info(message: string, header?: string) {
    this.toastr.info(message, header);
  }

  private Custom(message: string) {
  }
}
