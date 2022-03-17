import { Component, Input, OnInit, AfterViewInit, OnChanges, OnDestroy, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LayoutMode } from '../models/app-models';
import { RenderEngineService } from '../services/render-engine.service';
import { EventsService } from '../services/events.service';
import { HookResponse } from '../models/app-models';
import { DxcResizeService } from '@dxc-technology/halstack-angular';
import { delay } from 'rxjs/operators';

@Component({
  selector: 'app-render-engine',
  templateUrl: './render-engine.component.html',
  styleUrls: ['./render-engine.component.scss']
})
export class RenderEngineComponent implements OnInit, AfterViewInit, OnChanges, OnDestroy {
  @Input() resources: any;
  @Input('viewMode') viewMode: LayoutMode = LayoutMode.tab;
  @Input('view') view: any = null;
  @Input('model') model: any = null;
  @Input('formGroup') formGroup: FormGroup = null;
  @Input('allowToolbar') allowToolbar: boolean = false;

  layoutMode = LayoutMode;
  searchTerm = '';
  searchConfig = { separateWordSearch: false, exclude: ['mat-icon'] };
  mobileView = false;

  constructor(private renderEngineService: RenderEngineService, 
    private resizeSvc: DxcResizeService, 
    private eventsService: EventsService) {
    this.resizeSvc.onResize$
    .pipe(delay(0))
    .subscribe(x => {
        this.mobileView = x >= 2 ? true : false;
    });
  }

  ngOnDestroy(): void {
    const response: HookResponse = {
      event: 'ngOnDestroy',
      from: 'engine',
      data: {
        model: this.formGroup.getRawValue(),
        view: this.view,
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.rendererHookEvent(response);
  }

  ngOnChanges(changes: SimpleChanges): void {
    let rebuildForm: boolean = false;
    if (changes.model && changes.model.previousValue != changes.model.currentValue) {
      rebuildForm = true;
    }
    if (changes.formGroup && changes.formGroup.previousValue != changes.formGroup.currentValue) {
      rebuildForm = true;
    }
    if (changes.view && changes.view.previousValue != changes.view.currentValue) {
      rebuildForm = true;
    }
    if (rebuildForm) {
      this.buildForm();
    }
    const response: HookResponse = {
      event: 'ngOnChanges',
      from: 'engine',
      data: {
        model: this.formGroup.getRawValue(),
        view: this.view,
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.rendererHookEvent(response);
  }

  ngAfterViewInit(): void {
    const response: HookResponse = {
      event: 'ngAfterViewInit',
      from: 'engine',
      data: {
        model: this.formGroup.getRawValue(),
        view: this.view,
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.rendererHookEvent(response);
  }

  ngOnInit(): void {
    const response: HookResponse = {
      event: 'ngOnInit',
      from: 'engine',
      data: {
        model: this.formGroup.getRawValue(),
        view: this.view,
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.rendererHookEvent(response);
  }

  viewModeChange = ($event) => {
    if($event != ''){
      this.viewMode = $event;
      const response: HookResponse = {
        event: 'viewModeChange',
        from: 'engine',
        data: {
          model: this.formGroup.getRawValue(),
          view: this.view,
          additionalParams: {}
        },
        control: {},
        form: this.formGroup
      };
      this.eventsService.rendererHookEvent(response);
    }
  }

  toolbarClick = ($event) => {
    const response: HookResponse = {
      event: 'toolbarClick',
      from: 'engine',
      data: {
        model: this.formGroup.getRawValue(),
        view: this.view,
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.rendererHookEvent(response);
  }

  searchClick = ($event) => {
    const response: HookResponse = {
      event: 'searchClick',
      from: 'engine',
      data: {
        model: this.formGroup.getRawValue(),
        view: this.view,
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.rendererHookEvent(response);
  }

  trackGroup = (index: number, item: any) => {
    return item;
  }

  trackSection = (index: number, item: any) => {
    return item;
  }

  private buildForm() {
    if (this.model != null && this.view != null) {
      this.formGroup = this.renderEngineService.createForm(this.model, this.view, this.formGroup);
      this.renderEngineService.validationInit(this.view, this.formGroup);
      this.eventsService.eventInit(this.view, this.formGroup);
    }
    else {
      console.log('model or view not provided to form');
    }
  }
}
