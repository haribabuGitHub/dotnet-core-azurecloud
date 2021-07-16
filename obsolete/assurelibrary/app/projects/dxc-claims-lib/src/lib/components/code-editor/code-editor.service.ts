import { HttpcallService } from './../../services/httpconfiguration/httpcall.service';
import { IRequest } from './../../models/startup/configuration.model';
import { Observable, observable } from 'rxjs';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class CodeEditorService {

  constructor(private callService: HttpcallService) { }
  getData(url: string) {
    return this.callService.get(url);
  }

}
