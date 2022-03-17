import { AfterViewInit, Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { EventsService } from '../../services/events.service';
import { HookResponse, LookupRequest } from '../../models/app-models';
import { ConfigurationsetupService, EMethod } from '@dxc-technology/halstack-angular';
import { baseCodesPath, baseResourcePath, baseGridStatePath, baseGroupsPath } from '../../consts/app.consts';
import { RequestService } from '../../services/request.service';
import { HttpParams } from '@angular/common/http';

@Component({
  selector: 'app-field-renderer',
  templateUrl: './field-renderer.component.html',
  styleUrls: ['./field-renderer.component.scss']
})
export class FieldRendererComponent implements OnInit, AfterViewInit, OnChanges, OnDestroy {

  @Input('field') field: any = null;
  @Input('formGroup') formGroup: FormGroup = null;
  @Input('model') model: any = null;
  @Input('mobileView') mobileView: boolean = false;
  
  resource: any = null;

  lookupRequest: LookupRequest = null;
  //userLookupRequest: UserRequest = null;
  constructor(private eventsService: EventsService, private config: ConfigurationsetupService,
    private requestService: RequestService) {
    this.resource = config.configservice.Resources;
  }

  ngOnDestroy(): void {
    const response: HookResponse = {
      event: 'ngOnDestroy',
      from: 'fields',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.fieldHookEvent(response);
  }

  ngOnChanges(changes: SimpleChanges): void {
    const response: HookResponse = {
      event: 'ngOnChanges',
      from: 'fields',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.fieldHookEvent(response);
  }

  ngAfterViewInit(): void {
    const response: HookResponse = {
      event: 'ngAfterViewInit',
      from: 'fields',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.fieldHookEvent(response);
  }

  ngOnInit(): void {
    this.initProps();
    const response: HookResponse = {
      event: 'ngOnInit',
      from: 'fields',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.fieldHookEvent(response);
  }

  private initProps = () => {
    this.lookupRequest = this.requestService.getLookupRequests(this.field);
  }
}
