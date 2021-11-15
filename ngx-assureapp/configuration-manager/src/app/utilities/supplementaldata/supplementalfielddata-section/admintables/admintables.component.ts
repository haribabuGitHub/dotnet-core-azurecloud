import { Router, ActivatedRoute } from '@angular/router';
import { MessageService, DxcConfirmationDialogService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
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
  public claimsForm: FormGroup;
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
  pageId: number;
  confirmDialogSubscription:Subscription;
  
  constructor(private cdr: ChangeDetectorRef, private helper: SupplementalDataService, private messageService: MessageService, 
  private confirmationDialogService: DxcConfirmationDialogService,
  private config: ConfigurationsetupService,
	 private route: ActivatedRoute, private router: Router,
    private fb: FormBuilder) {
    this.router.routeReuseStrategy.shouldReuseRoute = function () {
      return false;
    }
    this.claimsForm = this.createFormBuilder();
    

  }

  createFormBuilder() {
    this.claimsForm = this.fb.group({

      userTableName: '',
      sysTableName: '',
      allowSoftDelete: false

    });
    return this.claimsForm;
  }

  setFormBuilder(value) {
    this.claimsForm.patchValue(value);
  }

  ngOnInit() {
    this.tabletype = this.route.snapshot.routeConfig.data.tabletype;
    this.pagetitle = this.route.snapshot.routeConfig.data.pagetitle;
    this.pageId = this.helper.getPageId(this.pagetitle);
	
    this.resourceSubscription = this.helper.getResource(this.pageId).subscribe((data: any) => {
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

    if (this.claimsForm.dirty) {
      const isValidForm = this.helper.validateForm(this.claimsForm, this.resources);
      if (!isValidForm) {
        return false;
      }
      
      const setting = this.claimsForm.getRawValue();

     this.helper.addTables(setting, this.tabletype).subscribe((response) => {
        if (response.msgStatus.msgStatusCd != undefined && response.msgStatus.msgStatusCd === 'Success') {
          this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
          this.messageService.Success(this.resources.saveTableMsg.description);
          this.router.navigate(['utilities/' + this.pagetitle])

        }
      });
    }
  }
  
  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();
	if(this.confirmDialogSubscription != undefined)
	{
	   this.confirmDialogSubscription.unsubscribe(); 
	}

  }

  backScreen = () => {

    if(this.claimsForm.dirty)
	{
	    const options = {
       title: this.config.configservice.Resources.confirmation?.description,
       message: this.config.configservice.Resources.cancelChanges?.description,
       cancelText: this.config.configservice.Resources.cancelButtonText?.description,
       confirmText: this.config.configservice.Resources.confirmTitle?.description,
      dialogwidth: '60vw'
    };
    this.confirmationDialogService.confirm(options);
    this.confirmDialogSubscription = this.confirmationDialogService.confirmed().subscribe((response) => {
      if (response) {
        this.router.navigate(['utilities/' + this.pagetitle]);
      }
    })	
	}
	else
	{
	this.router.navigate(['utilities/' + this.pagetitle]);
	}
   
  }

}
