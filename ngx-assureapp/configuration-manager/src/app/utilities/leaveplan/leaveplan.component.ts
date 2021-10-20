import { Component, OnInit, ViewChild } from '@angular/core';
import { LeavePlanService } from './helper';
import { FormBuilder, FormGroup } from "@angular/forms";
import { MessageService } from './../../message.service';
import { DxcConfirmationDialogService }from '@dxc-technology/halstack-angular';
import { LocalStorageService, DxcLabelComponent, IRequest, EMethod }from '@dxc-technology/halstack-angular';
import { take } from 'rxjs/operators';
import { Subscription } from 'rxjs';

const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-leaveplan',
  templateUrl: './leaveplan.component.html',
  styleUrls: ['./leaveplan.component.scss'],
  providers: [LeavePlanService]
})
export class LeavePlanComponent implements OnInit {
  @ViewChild('lbl_maintenanceModeSetting', { static: true }) maintenanceModeSetting: DxcLabelComponent;
  leavePlansList: any;
  isUpdatePermission = false;
  resourceRequest = resourceRequest;  
  toolbarList: Array<any>;
  public claimsForm: FormGroup;  
  resources: { [key: string]: { description: string, type: string } } = {};     
  dataSubscription: Subscription;
  resourceSubscription: Subscription;
  saveDataSubscription: Subscription;

  constructor(public fb: FormBuilder, private leavePlanService: LeavePlanService,
    private messageService: MessageService, private confirmationDialogService: DxcConfirmationDialogService,private _localStorageService: LocalStorageService) 
    {
    
  }

  ngOnInit(): void {
    this.claimsForm = this.createFormBuilder();
    this.toolbarList = [{ rel: 'SAVE', title: 'Save' }];
    this.resourceSubscription = this.leavePlanService.getResource().pipe(take(1)).subscribe((data: any) => {      
      this.resources = data._embedded.pageResources;
    });
    this.dataSubscription =this.leavePlanService.LoadLeavePlans().pipe(take(1)).subscribe((data: any) => {
      this.leavePlansList = data.leavePlansList;
      if (data._options && data._options.links) {
        
        const filteredValue =  data._options.links.filter((x) => (x.rel.toLowerCase() === "save"));
        if (filteredValue.length > 0)
        {
          this.isUpdatePermission = true;
        }
      }
    })
    
  }
  
  ngOnDestroy(): void {
    if(this.resourceSubscription)this.resourceSubscription.unsubscribe();
    if(this.dataSubscription)this.dataSubscription.unsubscribe();
    if(this.saveDataSubscription)this.saveDataSubscription.unsubscribe();
  } 

  createFormBuilder() {
    return this.claimsForm = this.fb.group({     
      leavePlans: [0]    
    })
  }  

  updateleavehistory() {
    if (this.claimsForm.dirty) {  
      var postData: any = {                 
        planId: this.claimsForm.value.leavePlans                  
      }  
      this.saveDataSubscription = this.leavePlanService.UpdateLeaveHistory(postData).pipe(take(1)).subscribe((data: any) => {
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();              
        this.messageService.Success(this.resources.savedsuccessfullyleavehistory.description); 
        this.claimsForm.get('leavePlans').setValue(0);                
        });            
    }
  }

  updateleaverecords() {
    if (this.claimsForm.dirty) {  
      var postData: any = {                 
        planId: this.claimsForm.value.leavePlans                  
      }  
      this.saveDataSubscription = this.leavePlanService.UpdateLeaveRecords(postData ).pipe(take(1)).subscribe((data: any) => {
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();              
        this.messageService.Success(this.resources.savedsuccessfullyleaverecords.description);  
        this.claimsForm.get('leavePlans').setValue(0);               
        });            
    }
  }
}
