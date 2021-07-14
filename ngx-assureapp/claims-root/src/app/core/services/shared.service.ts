import { CoreEvent } from './../enums/core-event.enum';
import { Subject, Observable } from 'rxjs';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class SharedService {
  private sharedCoreEvent = null;

  constructor() {
    this.sharedCoreEvent = new Subject<any>();
  }
  sendEvent(coreEvent: CoreEvent) {
    this.sharedCoreEvent.next(coreEvent);
  }

  getEvent(): Observable<any> {
    return this.sharedCoreEvent.asObservable();
  }

}
