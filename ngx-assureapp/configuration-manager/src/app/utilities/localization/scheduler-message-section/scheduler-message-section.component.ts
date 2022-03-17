import { Component, Input, OnInit} from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Button, ConfigurationsetupService, EAction, EFieldsType, EMethod, IFieldsBaseProperties, IRequest, ITextInputProperties, MessageService } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { take} from 'rxjs/operators';
import { LocalizationService } from '../helper.service';

@Component({
  selector: 'app-scheduler-message-section',
  templateUrl: './scheduler-message-section.component.html',
  styleUrls: ['./scheduler-message-section.component.scss']
})
export class SchedulerMessageSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() updatePermission: boolean;
  @Input() onLoad : boolean;
  gridToolbarList: List<Button>;
  schedulerTaskList:List<any>;
  schedulerResourceList: List<any>;
  message: { [key: string]: string };
  resourceType : any;
  allPageResource : any;
  resourceInstance: any;

  tempUrl:any;
  constructor(private config: ConfigurationsetupService,
    private helper: LocalizationService,
    private messageService: MessageService) { }

  ngOnInit(): void {

    this.message = {
      resourceValue: this.resources.lblScheduler?.description,
    }

    this.parentFormGroup.get('selectedLanguage').enable();

    this.helper.getTasks().pipe(take(1)).subscribe((response) => {
      this.schedulerTaskList = response;
      this.helper.claimsForm.controls.schedulerTaskList.patchValue(response);
      this.parentFormGroup.get('schedulerTaskList').setValue(response[0].value);
      this.populateGrid();
    });
    this.helper.getLocalizationSettings().pipe(take(1))
    .subscribe((response) => {
     this.schedulerResourceList= response.schedulerResourcesTypes;
     this.helper.claimsForm.controls.schedulerResourceList.patchValue(response);
     this.parentFormGroup.get('schedulerResourceList').setValue(response.schedulerResourcesTypes[0].value);
     this.populateGrid();
    });

    if (this.updatePermission == true) {
      this.setGridToolbar();
    }

  }

  getLocalResources(selectedValue) {

    this.parentFormGroup.get('schedulerTaskList').setValue(selectedValue);
    this.populateGrid();
      
  }

  loadLocalTypeResources(selectedType) {
    this.parentFormGroup.get('schedulerResourceList').setValue(selectedType);
    this.populateGrid();
  }

  populateGrid(){
    if(this.schedulerResourceList != null){
    let taskId = this.parentFormGroup.get('schedulerTaskList').value;
    let resourceId = this.parentFormGroup.get('schedulerResourceList').value;
     
    if(taskId != '' || taskId != null){
    this.helper.getTaskResources(this.helper.languageCodeOptions.toString(), taskId, resourceId)
    .pipe(take(1))
    .subscribe((response) => {
      this.helper.claimsForm.controls.messageList.patchValue(response);

    });
  }
  }
    
  }

  resourceValue: ITextInputProperties = {
    prefix: '',
    suffix: '',
    prefixIconSrc: '',
    suffixIconSrc: '',
    theme: 'light',
    multiline: false,
    invalid: false,
    assistiveText: '',
    margin: '',
    size: '',
    type: '',
    columnSize: 12,
    valueProperty: 'resourceId',
    disabled: false,
    readonly: false,
    label: 'resourceValue',
    style: '',
    visible: true,
    required: true,
    name: 'resourceValue',
    fieldType: EFieldsType.textInput,
  }

  upsertMessageFields: List<IFieldsBaseProperties> = List([
    this.resourceValue
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const data = obj.data;

    switch (action) {
      case EAction.ADD:
        this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
         this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
        let resourceitem = this.parentFormGroup.get('schedulerResourceList').value;
        var resourceInstance : any = {
          resourceId: data.resourceId,
          resourceKey: data.resourceKey,
          resourceType:data.resourceType,
          resourceValue:data.resourceValue,
        };
      this.parentFormGroup.controls.messageList.patchValue([]);
      this.helper.saveLocalaizationResource(this.helper.languageCodeOptions.toString(),resourceitem,0,resourceInstance)
      .pipe(take(1))
      .subscribe(() => {
        this.populateGrid();
        this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
      });
      break;

    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'edit',
        title: this.config.configservice.Resources?.gridRowEdit?.description,
        iconName: 'mode_edit',
        label: this.config.configservice.Resources?.gridRowEdit?.description,
        order: 1,
        accessKey: "e"
      }]);
  }

}


