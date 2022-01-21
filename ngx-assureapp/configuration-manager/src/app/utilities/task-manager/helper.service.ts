import { Injectable, Injector } from '@angular/core';
import { Observable } from 'rxjs';
import {
  ResourceRequestService,
  IRequest, EMethod, ConfigurationsetupService,
  baseResourcePath, baseGridStatePath, ELookupType, LoaderService
} from '@dxc-technology/halstack-angular';

import { FormGroup, FormBuilder, Validators, FormControl } from '@angular/forms';

const taskManagerResourcePageId = 650;

@Injectable({
  providedIn: 'root'
})
export class TaskManagerHelperService {
  claimsForm: FormGroup;
  private editPermisison: boolean = false;
  private _options = null;
  private loaderService;
  private defaultControls = {
    cronExpression: new FormControl('0 0 0 1 1 ? *', Validators.required),
    scheduleId: new FormControl(''),
    taskType: new FormControl('', Validators.required),
    taskName: new FormControl(''),
    taskNameLabel: new FormControl(''),
    subTaskType: new FormControl(''),
    subTaskName: new FormControl(''),
    subTaskLabel: new FormControl(''),
    sendEmailNotification: new FormControl(''),
    sendEmailOptions: new FormControl(''),
    sendJobFilesInEmail: new FormControl(''),
    sendNotificationTo: new FormControl(''),
    systemModuleName: new FormControl(''),
    isDataIntegratorTask: new FormControl(''),
    langCode: new FormControl(''),
    sendEmailOptionsList: new FormControl(''),
    subTaskList: new FormControl(''),
    taskTypeList: new FormControl(''),
    taskTypeFilteredList: new FormControl(''),
  };

  get gridStateURL() {
    const BaseGridStatePath = baseGridStatePath;
    return BaseGridStatePath;
  }

  get resourceURL() {
    const ResourceRequestURL = baseResourcePath;
    return ResourceRequestURL;
  }

  get allowEdit() {
    return this.editPermisison;
  }

  set allowEdit(value) {
    this.editPermisison = value;
  }

  get getSubTask() {
    return this.claimsForm.get('taskManager.subTaskList').value;
  }
  get getTaskType() {
    return this.claimsForm.get('taskManager.taskTypeList').value;
  }
  get getTaskTypeFilteredList() {
    return this.claimsForm.get('taskManager.taskTypeFilteredList').value;
  }

  get getEmailOptions() {
    return this.claimsForm.get('taskManager.sendEmailOptionsList').value;
  }

  get options() {
    return this._options;
  }

  set options(value) {
    this._options = value;
  }

  constructor(
    private _reqResource: ResourceRequestService,
    private fb: FormBuilder,
    private injector: Injector,
    private config: ConfigurationsetupService
  ) {
    this.loaderService = this.injector.get(LoaderService);
  }
  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }
  createFormBuilder() {
    this.claimsForm = this.fb.group({});
    this.claimsForm.addControl("taskManager", new FormGroup(this.defaultControls));
    return this.claimsForm;
  }

  resetFormDefault(formGroup: FormGroup) {
    if (formGroup?.controls) {
      Object.keys(formGroup?.controls).forEach(key => {
        if (key != 'taskManager') {
          formGroup.removeControl(key);
        }
      });
    }
  }

  setFormBuilder(value) {
    this.claimsForm.controls['taskManager'].patchValue(value);
  }

  getSettings(): Observable<any> {
    const _request: IRequest = {
      url: 'taskmanager/scheduler',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  // Functions used in  scheduler component

  save(request: IRequest): Observable<any> {
    return this._reqResource.utilityResource(request, false);
  }

  getBankAccounts(data): Observable<any> {
    // this.config.enableLoader = false;
    const _request: IRequest = {
      url: 'bankaccounts',
      methodtype: EMethod.POST,
      body: data
    };
    return this._reqResource.utilityResource(_request);
  }
  getTaskDetails(selectedTaskId): Observable<any> {
    this.config.enableLoader = false;
    const _request: IRequest = {
      url: `taskmanager/tasktypes/${selectedTaskId}/models`,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  // Functins used in task manager

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', taskManagerResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }
  getCronDescription(cronExpression): Observable<any> {
    const uri = 'crondescription?cronExpression=' + cronExpression;
    const _request: IRequest = {
      url: uri,
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  getEditScheduleJob(jobid): Observable<any> {
    const _request: IRequest = {
      url: 'jobs/' + jobid,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getJobOptionSet(optionSetId, taskName): Observable<any> {
    const _request: IRequest = {
      url: `${taskName}/${optionSetId}`,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  abortRunnigJob(jobid): Observable<any> {
    const uri = 'jobs/' + jobid + '/abort';
    const _request: IRequest = {
      url: uri,
      methodtype: EMethod.PATCH
    };
    return this._reqResource.multiLingualResource(_request);
  }

  deleteJob(jobid: string): Observable<any> {
    const uri = 'jobs?Ids=' + jobid;
    const _request: IRequest = {
      url: uri,
      methodtype: EMethod.DELETE
    };
    return this._reqResource.multiLingualResource(_request);
  }

  getSectionInfo(): Observable<any> {
    const _request: IRequest = {
      url: 'jobs/dashboard',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);

  }

  // Functions used in dashboard component

  getLineChartOptions(): Observable<any> {
    return new Observable((observer) => {
      observer.next({
        responsive: true,
        showAllTooltips: true,
        scales: {
          xAxes: [{
            gridLines: {
              drawBorder: false,
              display: false
            },
            ticks: {
              display: false
            }
          }],
          yAxes: [{
            gridLines: {
              color: "rgba(0, 0, 0, 0)",
              drawBorder: false,
              display: false
            },
            ticks: {
              display: false
            }
          }]
        },
        elements: {
          point: {
            radius: 3
          }
        }
      });
    });
  }

  getFilteredJobs(taskTypeId, jobsInterval): Observable<any> {
    const _request: IRequest = {
      url: `jobs/tasktypes/${taskTypeId}/interval/${jobsInterval}/graph`,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
    // return new Observable((observer) => {
    //   observer.next({
    //     'filteredJobsLabel': ['Running Jobs', 'Queue Jobs', 'Completed', 'Partially Completed', 'Aborted Jobs', 'Archive Jobs'],
    //     'filteredJobsData': [
    //       { data: [65, 0, 1, 81, 56, 55], label: 'Osha Jobs' }
    //     ]
    //   });
    // });
  }

  // Functions used in jobs component

  getGridRequest(gridName: string) {
    gridName = gridName ? gridName : "";
    let retrunValue = {
      stateRequest: {
        methodtype: EMethod.GET,
        url: this.getResourcePath(this.gridStateURL.replace('{gridid}', (gridName + 'gridstate')))
      },
      resourceRequest: {
        methodtype: EMethod.GET,
        url: this.getResourcePath(this.resourceURL.replace('{pageid}', taskManagerResourcePageId.toString()))
      },
      dataRequest: {
        methodtype: EMethod.GET,
        url: this._reqResource.createUtiltyPath("jobs?type=" + gridName)
      },
      serverFilter: true,
      serverSort: true,
      node: "jobs",
      type: ELookupType.SINGLE
    }
    return this.modifyBaseInfo(gridName, retrunValue)
  }

  getJobsStatus(jobid): Observable<any> {
    const uri = 'jobs/' + jobid + '/status';
    const _request: IRequest = {
      url: uri,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getCronOptions() {
    return {
      formInputClass: 'tm-form-control tm-cron-editor-input',
      formSelectClass: 'tm-form-control tm-cron-editor-select',
      formRadioClass: 'tm-cron-editor-radio',
      formCheckboxClass: 'tm-cron-editor-checkbox',
      defaultTime: '00:00:00',
      hideMinutesTab: true,
      hideHourlyTab: true,
      hideDailyTab: true,
      hideWeeklyTab: true,
      hideMonthlyTab: true,
      hideYearlyTab: true,
      hideAdvancedTab: false,
      hideSpecificWeekDayTab: false,
      hideSpecificMonthWeekTab: false,
      use24HourTime: true,
      hideSeconds: true,
      cronFlavor: 'quartz'
    };
  }

  private modifyBaseInfo(gridName: string, gridInfo: any) {
    switch (gridName.toLowerCase()) {
      case 'queuejobs':
        break;
      case 'runningjobs':
        break;
      case 'abortedjobs':
        break;
      case 'completedjobs':
        break;
      case 'partiallycompletedjobs':
        break;
      case 'failedjobs':
        break;
      case 'archivejobs':
        break;
    }
    return gridInfo;
  }

  private getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }


  // getCodesPath(href: string): string {
  //   return this._reqResource.createCodePath(href);
  // }

  // getJobsType(resource) {
  //   const systemSectionList = List<any>([
  //     { name: 'queuejobs', title: resource.lblQueuejobs.description },
  //     { name: 'runningjobs', title: resource.lblRunningjobs.description },
  //     { name: 'abortedjobs', title: resource.lblAbortedjobs.description },
  //     { name: 'completedjobs', title: resource.lblCompletedjobs.description },
  //     { name: 'partiallycompletedjobs', title: resource.lblPartiallycompletedjobs.description },
  //     { name: 'failedjobs', title: resource.lblFailedjobs.description },
  //     { name: 'archivejobs', title: resource.lblArchivejobs.description }
  //   ]);
  //   return systemSectionList;
  // }


  // getJobs(): Observable<any> {
  //   const _request: IRequest = {
  //     url: 'jobs',
  //     methodtype: EMethod.GET
  //   };
  //   return this._reqResource.utilityResource(_request);
  // }


  // getOptionSet(selectedTaskId): Observable<any> {
  //   this.config.enableLoader = false;
  //   const _request: IRequest = {
  //     url: `taskmanager/tasktypes/${selectedTaskId}/optionset/models`,
  //     methodtype: EMethod.GET
  //   };
  //   return this._reqResource.utilityResource(_request);
  // }


}
