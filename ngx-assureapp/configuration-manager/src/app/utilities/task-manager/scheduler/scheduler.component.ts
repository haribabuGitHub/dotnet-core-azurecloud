import { Component, OnInit, Input, OnChanges, SimpleChanges, EventEmitter, Output } from '@angular/core';
import {
  ELookupType, EUserLookupOptions, GridMode, Mode, Button, MessageService, CronOptions,
} from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { trigger, state, style, transition, animate } from '@angular/animations';
import { TaskManagerHelperService } from '../helper.service';
import { FormGroup } from '@angular/forms';
import { take, takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';
import { EventsService } from 'src/app/shared/services/events.service';
import { MatStepper } from '@angular/material/stepper';
import { ServiceProvider, ServiceBuilder } from '../factory/service.provider.factory';

@Component({
  selector: 'app-scheduler',
  templateUrl: './scheduler.component.html',
  styleUrls: ['./scheduler.component.scss'],
  animations: [
    trigger('expandInfo', [
      state('collapsed', style({ height: '0px', visibility: 'hidden', padding: '0px!important', margin: '0px' })),
      state('expanded, void, undefined, null', style({ height: '*', visibility: 'visible' })),
      transition('expanded <=> collapsed, void <=> collapsed, undefined <=> collapsed, null <=> collapsed',
        animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
    ])
  ],
  providers: [
    { provide: ServiceProvider, useValue: ServiceProvider },
    { provide: ServiceBuilder, useClass: ServiceBuilder, deps: [TaskManagerHelperService,MessageService] },
    { provide: EventsService, deps: [ServiceProvider] }
  ]
})

export class SchedulerComponent implements OnInit, OnChanges {
  @Input() resources: any;
  @Input() parentFormGroup: FormGroup;
  @Input() isFormLoaded: boolean = false;
  @Input() editRecordId: number = -1;
  @Input() tabIndex: number = -1;
  @Input() isPermissionEnabled: boolean;
  @Output() afterSave = new EventEmitter<any>();
  taskList: any = [];
  subTaskList: any = [];
  sendEmailOptionsList: any = [];
  isLinear = false;
  emailSection = "collapsed";
  toolbarList: List<Button>;
  userLookupOptions = EUserLookupOptions;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  enableNotificationSection: boolean = false;
  subscriptions: Subject<boolean> = new Subject();
  taskTypeSubscriptions: Subject<boolean> = new Subject();
  jobParameterHeading: string = "";
  parameterModels: any = {};
  childView: any = null;
  childViewModel: any = null;
  showParameter: boolean = false;
  showOptionSet: boolean = false;
  searchTerm = '';
  cronDescription = '';
  searchConfig = { separateWordSearch: false, exclude: ['mat-icon'] };
  gridwidth = '';
  cronType = 'expression';
  public cronOptions: CronOptions = null;

  constructor(private helper: TaskManagerHelperService,
    private messageService: MessageService,
    private taskProvider: ServiceBuilder
  ) {
    this.cronOptions = helper.getCronOptions();
  }

  ngOnInit(): void {
    this.toolbarList = List([
      { rel: 'ADD', title: 'Add New Job', iconName: 'add', hidden: true, order: 1 },
      { rel: 'SAVE', title: 'Save', iconName: 'save', order: 2 }
    ]);
    this.parentFormGroup.get('taskManager.subTaskType').disable();
    this.parentFormGroup.get('taskManager.sendEmailNotification').valueChanges.pipe(takeUntil(this.subscriptions)).subscribe(value => {
      this.emailSection = value ? 'expanded' : 'collapsed';
    });

    this.parentFormGroup.get('taskManager.taskType').valueChanges.pipe(takeUntil(this.taskTypeSubscriptions)).subscribe(value => {
      let selectedRecord = this.taskList ? this.taskList.filter(task => task.value == value) : [];
      this.onTaskTypeChange(selectedRecord);
      this.parentFormGroup.get('taskManager.taskName').patchValue(selectedRecord.length > 0 ? selectedRecord[0].label : "");
      this.parentFormGroup.get('taskManager.taskNameLabel').patchValue(selectedRecord.length > 0 ? selectedRecord[0].label : "");
      this.parentFormGroup.get('taskManager.systemModuleName').patchValue(selectedRecord.length > 0 ? selectedRecord[0].systemModuleName : "");
      this.jobParameterHeading = selectedRecord.length > 0 ? selectedRecord[0].label : "";
      this.childView = null;
      this.childViewModel = null;
      this.showParameter = false;
      this.showOptionSet = false;
    });

  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes.isFormLoaded && (changes.isFormLoaded.currentValue !== changes.isFormLoaded.previousValue)) {
      this.taskList = this.helper.getTaskType;

      this.subTaskList = this.helper.getSubTask;
      this.sendEmailOptionsList = this.helper.getEmailOptions;
      var options = this.helper.options;
      if (options && options.links) {
        this.toolbarList = List();
        let counter = 1;
        if (options.links.filter(link => { return (link.rel && link.rel.toLowerCase() == 'save') }).length > 0) {
          this.helper.allowEdit = true;
        }
        options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save';
          link.label = this.editRecordId > -1 ? 'Update' : 'Save'
          link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.toolbarList = this.toolbarList.push(link);
        });
      }
    }
    if (changes?.editRecordId?.currentValue !== changes?.editRecordId?.previousValue) {
      if (changes?.editRecordId?.currentValue != null) {
        if (changes?.editRecordId?.currentValue > -1) {
          this.getEditSchedulerData();
          this.hideToolbarButton("ADD", false);
        }
        else {
          this.hideToolbarButton("ADD", true);
          this.cronType = 'expression'
        }
      }
    }
    if (changes?.tabIndex?.currentValue !== changes?.tabIndex?.previousValue) {
      if (changes?.tabIndex?.currentValue != null) {
        this.cronType = 'expression'
      }
    }

    if (this.isPermissionEnabled == false) {
      this.hideToolbarButton("ADD", true);
      this.hideToolbarButton("SAVE", true);
    }
    else {
      this.hideToolbarButton("SAVE", false);
    }
  }

  toggleInfo(): void {
    this.enableNotificationSection = !this.enableNotificationSection;
  }

  submit(action): void {
    switch (action.rel) {
      case "SAVE":
        let selectedTaskType = this.parentFormGroup.get('taskManager.taskType').value;
        let selectedRecord = this.taskList ? this.taskList.filter(task => task.value == selectedTaskType) : [];
        this.jobParameterHeading = selectedRecord.length > 0 ? selectedRecord[0].label : "";
        this.taskProvider.taskName = selectedRecord[0].label.split(' ').join('');
        if (selectedRecord.length > 0 && this.jobParameterHeading.toLowerCase() != 'none') {
          ServiceProvider.pipe(take(1)).subscribe((service => {
            service.save({ data: this.parentFormGroup.getRawValue(), action: action, taskName: selectedRecord[0].label }).subscribe((response) => {
              this.cronType = 'expression'
              this.messageService.Success(this.resources.saveSuccessMsg?.description);
              this.afterSave.emit();
            });
          }));
        }
        break;
      case "ADD":
        this.getSchedulerData();
        this.hideToolbarButton("ADD", true);
        this.editRecordId = -1;
        this.cronDescription = "";
        if (this.cronType === 'expression') {
          this.cronType = 'cust';
          setTimeout(() => {
            this.cronType = 'expression';

          }, 100);
        }
        else {
          this.cronType = 'expression'
        }
        break;
      default:
      // code block
    }
  }

  nextStep(stepper: MatStepper, stepName: string) {
    let selectedTaskType = this.parentFormGroup.get('taskManager.taskType').value;
    let selectedRecord = this.taskList ? this.taskList.filter(task => task.value == selectedTaskType) : [];
    this.jobParameterHeading = selectedRecord.length > 0 ? selectedRecord[0].label : "";
    if (selectedRecord.length > 0 && selectedRecord[0].value != "" && this.jobParameterHeading.toLowerCase() != 'none')
      this.gettaskDetails(selectedRecord[0].label, stepper);
    else
      this.messageService.Error(this.resources.selectTaskType?.description);
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }
  onCronChange = (data) => {
    if (data !== '' && data !=='0 0 0 1 1 ? *' ) {
      this.getDescription(data);
    }
  }
  Validate = () => {
    this.getDescription(this.parentFormGroup.get('taskManager.cronExpression').value);
  }
  private getDescription(expression) {
    if (expression === '-1') {
      this.cronDescription = this.resources.lblRunImmediately?.description;;
    } else {
      this.helper.getCronDescription(expression).pipe(take(1)).subscribe((response) => {
        this.cronDescription = "[" + response + " ]";
      })
    }
  }
  private gettaskDetails(selectedTask, stepper: MatStepper) {
    if (this.editRecordId <= -1) {
      if (selectedTask && selectedTask != "" && (this.showParameter != true && this.showOptionSet != true)) {
        selectedTask = selectedTask.split(' ').join('');
        this.taskProvider.taskName = selectedTask;
        this.childView = null;
        this.childViewModel = null;
        this.helper.resetFormDefault(this.parentFormGroup);
        this.helper.getTaskDetails(selectedTask).pipe(take(1)).subscribe((response) => {
          this.showParameter = response?.models?.jobsParameter != null ? true : false;
          this.showOptionSet = response?.models?.optionSet != null ? true : false;

          this.childView = response.view?.form;
          if (this.showParameter) {
            this.childViewModel = response?.models?.jobsParameter;
          }
          else if (this.showOptionSet) {
            this.childViewModel = response?.models?.optionSet;
          }
          if (stepper != null) {
            setTimeout(() => {
              stepper.next();
            }, 500);
          }
        });
      }
      else if (this.childViewModel && stepper != null) {
        setTimeout(() => {
          stepper.next();
        }, 500);
      }
    }
    else {
      setTimeout(() => {
        stepper.next();
      }, 500);
    }
  }

  private getSchedulerData = () => {
    this.helper.getSettings().pipe(take(1)).subscribe((response) => {
      this.helper.setFormBuilder(response);
      this.cronDescription = "";
    })
  }

  private onTaskTypeChange(selectedRecord) {
    if (selectedRecord.length > 0) {
      switch (selectedRecord[0].systemModuleName) {
        case 'HistoryTracking':
          this.parentFormGroup.get('taskManager.subTaskType').enable();
          break;
        default:
          this.parentFormGroup.get('taskManager.subTaskType').disable();
          break;
      }
    }
  }

  private getEditSchedulerData = () => {
    this.helper.getEditScheduleJob(this.editRecordId).pipe(take(1)).subscribe((response) => {
      this.helper.resetFormDefault(this.parentFormGroup);
      let taskManager = Object.assign({}, response?.taskManager);
      this.helper.setFormBuilder(taskManager);
      delete response.taskManager;
      let selectedRecord = taskManager?.taskTypeList ? taskManager.taskTypeList.filter(task => task.value == taskManager?.taskType) : [];
      if (selectedRecord.length > 0) {
        this.taskProvider.taskName = selectedRecord[0].label.split(' ').join('');
        this.helper.options = response._options;
        this.childView = response.view?.form;
        this.getDescription(taskManager.cronExpression);
        this.cronType = 'expression';
        if (taskManager?.optionSetId > 0) {
          this.helper.getJobOptionSet(taskManager?.optionSetId, selectedRecord[0].label.split(' ').join('')).pipe(take(1)).subscribe((optionSetResponse) => {
            this.childViewModel = optionSetResponse;
            this.showOptionSet = true;
            this.showParameter = false;
          });

        }
        else {
          this.childViewModel = response;
          this.showOptionSet = false;
          this.showParameter = true;
        }
      }
    })
  }
  private hideToolbarButton = (name: string, value: boolean) => {
    if (this.toolbarList) {
      this.toolbarList.forEach((button) => {
        if (button.rel == name) button.hidden = value;
      })
    }
  }
}
