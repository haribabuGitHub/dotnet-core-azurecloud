import { Injectable } from '@angular/core';
import { MessageService as Toaster } from '@dxc-technology/halstack-angular';

@Injectable({
  providedIn: 'root'
})
export class MessageService {

  constructor(private toasterService: Toaster) { }

  Error(message: string, header?: string, controlId?: string) {
    this.toasterService.Error(message, header, controlId);
  }

  Info(message: string) {
    this.toasterService.Info(message);
  }

  Success(message: string) {
    this.toasterService.Success(message);
  }

  Warning(message: string) {
    this.toasterService.Warning(message);
  }

  Clear() {
  }

}
