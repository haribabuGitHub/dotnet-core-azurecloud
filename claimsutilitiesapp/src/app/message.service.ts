import { Injectable } from '@angular/core';
import { MessageService as Toaster } from 'dxc-claims-lib';

@Injectable({
  providedIn: 'root'
})
export class MessageService {

  constructor(private toasterService: Toaster) { }

  Error(message: string) {
    this.toasterService.Error(message);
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
