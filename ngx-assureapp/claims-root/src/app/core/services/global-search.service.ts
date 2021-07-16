import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class GlobalSearchService {
    public searchTerm: BehaviorSubject<string> = new BehaviorSubject<string>(null);
    public get searchValue() {
      return this.searchTerm.value;
    }
}
