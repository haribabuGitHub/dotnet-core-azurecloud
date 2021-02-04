import { Router, ActivatedRoute } from '@angular/router';
import { MessageService } from 'dxc-claims-lib';
import { SupplementalDataService } from './../../helper.service';
import { FormGroup, FormBuilder } from '@angular/forms';

import { Component, OnInit, Input, SimpleChanges, OnChanges, ChangeDetectorRef } from '@angular/core';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-admintables',
  templateUrl: './admintables.component.html',
  styleUrls: ['./admintables.component.scss'],
  providers: [SupplementalDataService]
})
export class AdmintablesComponent implements OnInit, OnChanges {
  public tableForm: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  tablelist: any;
  tablename: any;
  dataloaded: boolean;
  tabletype: any;
  pagetitle: any;
  usertablename: any;
  systemtablename: any;
  allowsoftdelete: boolean;
  isformValid = true;
  resourceSubscription:Subscription;
  
  constructor(private cdr: ChangeDetectorRef, private helper: SupplementalDataService, private messageService: MessageService, private route: ActivatedRoute, private router: Router,
    private fb: FormBuilder) {
    this.router.routeReuseStrategy.shouldReuseRoute = function () {
      return false;
    }
    this.tableForm = this.createFormBuilder();
    

  }

  createFormBuilder() {
    this.tableForm = this.fb.group({

      userTableName: '',
      sysTableName: '',
      allowSoftDelete: false

    });
    return this.tableForm;
  }

  setFormBuilder(value) {
    this.tableForm.patchValue(value);
  }

  ngOnInit() {
    this.tabletype = this.route.snapshot.routeConfig.data.tabletype;
    this.pagetitle = this.route.snapshot.routeConfig.data.pagetitle;

    this.resourceSubscription = this.helper.getResource().subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.dataloaded = true;
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
  }

  }

  ngAfterViewInit() {
    this.cdr.detectChanges();
  }

  saveAdmintables = () => {

    if (this.tableForm.dirty) {
      const isValidForm = this.helper.validateForm(this.tableForm, this.resources);
      if (!isValidForm) {
        return false;
      }
      
      const setting = this.tableForm.getRawValue();

     this.helper.addTables(setting, this.tabletype).subscribe((response) => {
        if (response.msgStatus.msgStatusCd != undefined && response.msgStatus.msgStatusCd === 'Success') {
          this.tableForm.markAsPristine();
          this.tableForm.markAsUntouched();
          this.messageService.Success(this.resources.saveTableMsg.description);
          this.router.navigate(['utilities/' + this.pagetitle])

        }
      });
    }
  }
  
  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();

  }

  backScreen = () => {

    this.router.navigate(['utilities/' + this.pagetitle])
  }

}
