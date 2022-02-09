import {
     IFieldsBaseProperties,  ELookupType, Button, ConfigurationsetupService
  } from '@dxc-technology/halstack-angular';
  import { HelperService } from '../helper.service';
  import { FormGroup, FormBuilder} from '@angular/forms';
  import { Component, OnDestroy, OnInit} from '@angular/core';
  import { List } from 'immutable';
  import { Subscription } from 'rxjs';
  import { take } from 'rxjs/operators';
  
  @Component({
    selector: 'app-activitylog',
    templateUrl: './activitylog.component.html',
    styleUrls: ['./activitylog.component.scss']
  })
  export class ActivityLogComponent implements OnInit, OnDestroy {
    activityLogForm: FormGroup;
    resources: any;
    lookupTypeValues = ELookupType;
    resourceSubscription: Subscription;
    dataSubscription: Subscription;
    gridToolbarList: List<Button> = List<Button>([]);
    searchModel: any;
    operationList: any;
    userLoginList: any;
    accesstypeList: any;
    gridInfo: any;
    gridwidth='';
    dataFormat = '';
    showGrid: boolean=false;
    upsertFields: List<IFieldsBaseProperties> = List([]);

    constructor(private helper: HelperService, private fb: FormBuilder,
      private config: ConfigurationsetupService) {
      
        this.activityLogForm = this.helper.initiateForm();

        this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
          this.resources = data._embedded.pageResources;

          this.dataSubscription = this.helper.ActLivityLogsParameters().pipe(take(1)).subscribe((response: any) => {
            this.operationList = response.operations[0].option;
            this.userLoginList = response.userLogins[0].option;
            this.accesstypeList = response.accesstypes[0].option;
            this.activityLogForm.setValue(response);
            this.activityLogForm.markAsUntouched();
            this.activityLogForm.markAsPristine();
            this.searchModel = Object.assign({}, response);
            this.gridInfo = this.helper.getGridRequest(response);      
          }); 
        });
      
        
    }
    ngOnDestroy(): void {
      this.resourceSubscription.unsubscribe();
      this.dataSubscription.unsubscribe();
    }

    ngOnInit() {
      if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.userlocal) {
        this.dataFormat = this.config.configservice.Settings.userlocal["dateFormat"];
      }
    }

    reloadComponent() {
      this.activityLogForm.reset();
      this.activityLogForm.setValue( Object.assign({},this.searchModel));
      this.activityLogForm.markAsUntouched();
      this.activityLogForm.markAsPristine();
      this.showGrid=false;
      }

    searchActivity() {
      this.showGrid = false;
      let postData = Object.assign({}, this.activityLogForm.getRawValue());
      this.gridInfo = this.helper.getGridRequest(postData); 
      if(!this.activityLogForm.dirty){
        this.activityLogForm.markAsDirty();
      }
      setTimeout(() => {
        this.showGrid = true;
      }, 100);
      
    }

    validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    }
  }
  