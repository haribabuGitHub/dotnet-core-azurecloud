import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { Global360DataService } from './helper.service'
import { IRequest, EMethod } from '@dxc-technology/halstack-angular';
import { Subscription } from 'rxjs';

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};
@Component({
  selector: 'app-global360',
  templateUrl: './global360.component.html',
  styleUrls: ['./global360.component.scss'],
  providers: [Global360DataService]
})
export class Global360Component implements OnInit {
  public global360Form: FormGroup;
  resources: any;
  searchTerm = '';
  resourceRequest = ResourceRequest;
  resourceSubscription:Subscription;

  constructor(public fb: FormBuilder, private global360DataService: Global360DataService) { }

  ngOnInit() {
    this.resourceSubscription = this.global360DataService.getResource().subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
    });
    this.global360Form = this.global360DataService.createFormBuilder();
  }
  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();
  }
}
