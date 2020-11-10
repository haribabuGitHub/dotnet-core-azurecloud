/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/baselookup/baselookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { Component, ElementRef, ViewChild, Input, Output, EventEmitter, ViewEncapsulation, ContentChild, TemplateRef } from '@angular/core';
import { FormControl } from '@angular/forms';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { MatAutocomplete, MatAutocompleteTrigger } from '@angular/material/autocomplete';
import { Observable, of } from 'rxjs';
import { map, debounceTime, distinctUntilChanged, switchMap, finalize } from 'rxjs/operators';
import { LookupService } from '../../../services/lookup/lookup.service';
import { EventType, RowSelectionType } from '../../../models/grid/grid.model';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { Helper } from '../../../helpers/grid/helper';
import { GridService } from '../../../services/grid/grid.service';
import { EAction as Action, EAction } from '../../../models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
/**
 * @template T
 */
export class BaselookupComponent {
    /**
     * @param {?} config
     * @param {?} lookupService
     * @param {?} commonServiceEvent
     * @param {?} gridService
     */
    constructor(config, lookupService, commonServiceEvent, gridService) {
        this.config = config;
        this.lookupService = lookupService;
        this.commonServiceEvent = commonServiceEvent;
        this.gridService = gridService;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.defaulttoolbar = true;
        this.customtoolbar = false;
        this.customPanel = false;
        this.overrideModal = false;
        this.disabled = false;
        this.node = '';
        this.enableQuickLookup = true;
        this.typeAheadLength = 0;
        this.resultChange = new EventEmitter();
        this.lookupEvent = new EventEmitter();
        this.isPanelOpen = false;
        this.isPanelOpenChange = new EventEmitter();
        this.visible = true;
        this.selectable = true;
        this.removable = true;
        this.separatorKeysCodes = [ENTER, COMMA];
        this.lookupCtrl = new FormControl();
        this.lookupTypeValues = ELookupType;
        this.lookupModeValues = Mode;
        this.chipwidth = 332;
        this.displayValue = '';
        this.hideTemplateBox = false;
        this.RowSelectionTypeValues = RowSelectionType;
        this.gridModeValues = GridMode;
        this.calcRight = undefined;
        this.calcBottom = undefined;
        this.showGrid = true;
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            if (this.lookupGridEvent) {
                if (this.lookupGridEvent(ev) == true) {
                    this.gridResponse(ev);
                }
            }
            else {
                this.gridResponse(ev);
            }
        });
        this.gridResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            this.calcWidth();
            switch (ev.eventtype) {
                case EventType.CLICK:
                    // this.setResult(ev.data);
                    this.result = ev.data;
                    this.lookupDisplayFn(this.result);
                    this.lookupEvent.emit(Action.ADD);
                    this.isPanelOpen = !this.isPanelOpen;
                    break;
                default:
                    break;
            }
        });
        this.open = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.hideTemplateBox = false;
            setTimeout((/**
             * @return {?}
             */
            () => {
                this.isPanelOpen = !this.isPanelOpen;
                this.calcGridWidth();
            }), 0);
            this.lookupEvent.emit(Action.PANELOPEN);
        });
        this.openPanelList = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            setTimeout((/**
             * @return {?}
             */
            () => {
                this.searchInput2.openPanel();
            }), 0);
        });
        this.calcWidth = (/**
         * @return {?}
         */
        () => {
            // tslint:disable-next-line: radix
            if (this.lookupformfield && this.lookupformfield.nativeElement && this.lookupformfield.nativeElement.offsetWidth) {
                this.chipwidth = (this.lookupformfield.nativeElement.offsetWidth - 42);
            }
        });
        this.chipmouseEnter = (/**
         * @return {?}
         */
        () => {
            this.removable = true;
        });
        this.chipmouseLeave = (/**
         * @return {?}
         */
        () => {
            this.removable = false;
        });
        this.lookupDisplayFn = (/**
         * @param {?} item
         * @return {?}
         */
        (item) => {
            if (this.displayFn) {
                this.displayValue = this.displayFn(item);
                return this.displayValue;
            }
        });
        this.resultLookupDisplayFn = (/**
         * @param {?} item
         * @return {?}
         */
        (item) => {
            if (this.displayFn) {
                return this.displayFn(item);
            }
        });
        this.rowSelection = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const selectedRows = this.commonServiceEvent.gridSelectedRows.toJS();
            if (selectedRows == null || selectedRows.length <= 0) {
                this.lookupEvent.emit(Action.NOSELECTEDROW);
            }
            else {
                this.result = selectedRows;
                this.isPanelOpen = false;
                this.lookupEvent.emit(Action.ADD);
                this.commonServiceEvent.clearGridSelectedRow();
            }
        });
        this.calcGridWidth = (/**
         * @return {?}
         */
        () => {
            setTimeout((/**
             * @return {?}
             */
            () => {
                if (this.gridTemplate1 && this.gridTemplate1.nativeElement && this.gridTemplate1.nativeElement.offsetLeft) {
                    this.calcRight = (window.innerWidth - this.gridTemplate1.nativeElement.offsetLeft) < 850 ?
                        0 : this.gridTemplate1.nativeElement.offsetLeft;
                }
                if (this.gridTemplate1 && this.gridTemplate1.nativeElement && this.gridTemplate1.nativeElement.offsetTop) {
                    this.calcBottom = (window.innerHeight) - (this.gridTemplate1.nativeElement.offsetTop) < 250 ?
                        '150px' : this.gridTemplate1.nativeElement.offsetTop + 'px';
                }
            }), 0);
        });
        this.filterFn = this.lookupCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged(), switchMap((/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            if (value !== null && value !== '') {
                if (value.length >= this.typeAheadLength) {
                    return this._filter(value);
                }
                else {
                    this.filteredOptions = new Observable();
                    setTimeout((/**
                     * @return {?}
                     */
                    () => {
                        this.filteredOptions = this.filterFn;
                    }));
                    return new Observable();
                }
            }
            else {
                this.filteredOptions = new Observable();
                setTimeout((/**
                 * @return {?}
                 */
                () => {
                    this.filteredOptions = this.filterFn;
                }));
                return new Observable();
            }
        })), finalize((/**
         * @return {?}
         */
        () => { this.lookupEvent.emit(Action.ONREADY); })));
        console.log('this.type', this.lookupType);
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.setResult(val);
        this.resultChange.emit(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.globalResource = this.config.configservice.Resource;
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.removable = false;
        }
        this.configureFilteredOptions();
        if (this.lookupCtrl !== null) {
            if (this.disabled) {
                this.lookupCtrl.disable();
            }
            else {
                this.lookupCtrl.enable();
            }
        }
        this.lookupEvent.emit(Action.ONLOAD);
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        if (this.lookupCtrl !== null) {
            if (this.disabled) {
                this.lookupCtrl.disable();
            }
            else {
                this.lookupCtrl.enable();
            }
        }
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.codeRequest = null;
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.calcWidth();
        }
        if (this.searchInputAutoTrigger) {
            this.searchInputAutoTrigger.panelClosingActions.subscribe((/**
             * @param {?} result
             * @return {?}
             */
            (result) => {
                /** @type {?} */
                let selectedOption = undefined;
                if (this.searchInputAutoTrigger.activeOption && this.searchInputAutoTrigger.autocomplete) {
                    selectedOption = {};
                    selectedOption.option = this.searchInputAutoTrigger.activeOption;
                    selectedOption.source = this.searchInputAutoTrigger.autocomplete;
                }
                if (selectedOption) {
                    this.selected(selectedOption);
                }
            }));
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    add(event) {
        /** @type {?} */
        const input = event.input;
        /** @type {?} */
        const value = event.value;
        if ((value || '').trim()) {
            this.result.push(value.trim());
        }
        if (input) {
            input.value = '';
        }
        this.lookupCtrl.setValue(null);
        this.lookupEvent.emit(Action.ADD);
    }
    /**
     * @param {?} code
     * @return {?}
     */
    remove(code) {
        switch (this.lookupType) {
            case this.lookupTypeValues.MULTI:
                /** @type {?} */
                const index = this.result.indexOf(code);
                if (index >= 0) {
                    this.result.splice(index, 1);
                }
                break;
            default:
                this.hideTemplateBox = false;
                this.result = {};
                this.lookupCtrl.setValue(null);
                this.displayValue = '';
                break;
        }
        this.lookupEvent.emit(Action.REMOVE);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    selected(event) {
        this.calcWidth();
        /** @type {?} */
        let selectedOption = [];
        this.lookupType === ELookupType.MULTI ? selectedOption.push(event.option.value) : selectedOption = event.option.value;
        if (this.resultFormatfn) {
            this.result = this.resultFormatfn(selectedOption);
        }
        else {
            this.result = ((/** @type {?} */ (selectedOption)));
        }
        this.searchInput.nativeElement.value = '';
        // this.lookupCtrl.setValue(null);
        this.hideTemplateBox = true;
        this.lookupEvent.emit(Action.ADD);
    }
    /**
     * @return {?}
     */
    panelOpen() {
        //// this.isPanelOpen = true;
        this.isPanelOpen = false;
    }
    /**
     * @return {?}
     */
    panelClose() {
        //// this.isPanelOpen = false;
    }
    /**
     * @private
     * @return {?}
     */
    _clearFilter() {
        /** @type {?} */
        let list = [];
        return list.filter((/**
         * @param {?} option
         * @return {?}
         */
        option => {
            return this.displayFn(option);
        }));
    }
    /**
     * @private
     * @param {?} val
     * @return {?}
     */
    _filter(val) {
        // Add Querystring parms for Auto-complete
        if (!this.enableQuickLookup)
            return of(undefined)
                .pipe(finalize((/**
             * @return {?}
             */
            () => { })));
        /** @type {?} */
        let request = undefined;
        this.lookupEvent.emit(EAction.AUTOCOMPLETEINIT);
        if (this.quickLookupRequest)
            request = Object.assign({}, this.quickLookupRequest);
        else
            request = Object.assign({}, this.codeRequest);
        if (val) {
            request.params = (!request.params) ? new HttpParams().set("lookupstring", val) : request.params.append("lookupstring", val);
        }
        return this.lookupService.getData(request)
            .pipe(map((/**
         * @param {?} response
         * @return {?}
         */
        response => response._embedded[this.node].filter((/**
         * @param {?} option
         * @return {?}
         */
        option => {
            return this.displayFn(option);
        })))));
    }
    /**
     * @private
     * @param {?} val
     * @return {?}
     */
    setResult(val) {
        if (this.lookupType === ELookupType.MULTI) {
            if (!this.resultValue) {
                this.resultValue = [];
            }
        }
        if (this.setSelectionResult) {
            /** @type {?} */
            let updatedElement = this.setSelectionResult(val, this.resultValue);
            if (this.lookupType === ELookupType.MULTI) {
                if (updatedElement != null && Array.isArray(updatedElement)) {
                    updatedElement.forEach((/**
                     * @param {?} element
                     * @return {?}
                     */
                    element => {
                        this.resultValue.push(element);
                        this.lookupDisplayFn(element);
                    }));
                }
            }
            else {
                this.resultValue = updatedElement;
                this.lookupDisplayFn(this.resultValue);
            }
        }
        else {
            switch (this.lookupType) {
                case ELookupType.MULTI:
                    if (val && val.constructor === Array) {
                        val.forEach((/**
                         * @param {?} element
                         * @return {?}
                         */
                        element => {
                            /** @type {?} */
                            const filteredValue = this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            (x) => (x.id === element.id)));
                            if (!filteredValue || filteredValue.length === 0) {
                                this.resultValue.push(element);
                                this.lookupDisplayFn(element);
                            }
                        }));
                    }
                    else {
                        /** @type {?} */
                        const filteredValue = this.resultValue.filter((/**
                         * @param {?} x
                         * @return {?}
                         */
                        (x) => x.id === val.id));
                        if ((!filteredValue) || (filteredValue && filteredValue.length <= 0)) {
                            this.resultValue.push(val);
                            this.lookupDisplayFn(val);
                        }
                    }
                    break;
                default:
                    this.resultValue = val;
                    this.lookupCtrl.setValue(null);
                    this.lookupDisplayFn(val);
                    break;
            }
        }
    }
    /**
     * @private
     * @return {?}
     */
    configureFilteredOptions() {
        if (this.mode === Mode.SELECT) {
            this.filteredOptions = this._filter('');
        }
        else {
            this.filteredOptions = this.filterFn;
        }
    }
}
BaselookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-baselookup',
                template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field [attr.tabindex]=\"disabled ? -1 : 0\" class=\"example-chip-list\"  [attr.aria-label]=\"label\" #lookupformfield [class.disabled]=\"disabled\">\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list disabled=\"{{disabled ? true : false}}\" id=\"multichips\" #chipList [attr.aria-label]=\"label\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\"\r\n          style=\"margin-bottom: 2%;\">\r\n          <span [attr.tabindex]=\"disabled ? -1 : 0\"  role=\"\" [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(item)\">\r\n          {{lookupDisplayFn(item)}}</span>\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list disabled=\"{{disabled ? true : false}}\" #chipList [attr.aria-label]=\"label\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter()\" (focus)=\"chipmouseEnter()\" (mouseleave)=\"chipmouseLeave()\">\r\n        <span [attr.tabindex]=\"disabled ? -1 : 0\"  [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(result)\">\r\n        {{lookupDisplayFn(result)}}</span>\r\n\r\n        <mat-icon matChipRemove class=\"\" *ngIf=\"removable\" [style.float]=\"'right'\">cancel</mat-icon>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\"\r\n        placeholder=\"Search\" [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\"\r\n        #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" [disabled]=\"disabled\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"  role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"open($event)\" (click)=\"open($event)\" style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\" [attr.disabled]=\"disabled\">\r\n        <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{resultLookupDisplayFn(code)}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search\" [attr.aria-label]=\"label\"\r\n    #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\"\r\n    class=\"mat-input-element\" [disabled]=\"disabled\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"  role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"openPanelList($event)\" (click)=\"openPanelList($event)\" style=\"right: 0; float: right;\r\n  position: absolute;\" [attr.disabled]=\"disabled\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div class=\"lookup-mode-container\">\r\n        <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\" [attr.aria-label]=\"label\" #searchInput\r\n          [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\">\r\n\r\n        <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"  role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"open($event)\" (click)=\"open($event)\" style=\"right: 0;\r\n        width: 9%;\r\n        right: 0;\r\n        float: right;\r\n        position: absolute;\r\n        bottom: 5%;\" [attr.disabled]=\"disabled\">\r\n          <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{resultLookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\" [attr.aria-label]=\"label\" #searchInput\r\n      [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" (keyup.enter)=\"openPanelList($event)\" role=\"button\" aria-haspopup=\"true\"  style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\" [attr.disabled]=\"disabled\">\r\n      <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{resultLookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div style=\"padding: 15px;\" class=\"base-lookup-grid_height\">\r\n    <div class=\"mb-2 mt-2 btnhieght\" *ngIf=\"defaulttoolbar\">\r\n      <dxc-claims-button id=\"rowdone\" iconname=\"done\" [title]=\"globalResource.tltokButton\" (onclick)=\"rowSelection()\">\r\n      </dxc-claims-button>\r\n    </div>\r\n    <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n    <dxc-claims-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\"\r\n      [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\"\r\n      [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"true\"\r\n      [serversidesort]=\"true\">\r\n    </dxc-claims-grid>\r\n  </div>\r\n</ng-template>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblBaseLookupDialogHeader\" *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\"\r\n  isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\" class=\"base-lookup-dialog\">\r\n    <div class=\"modal-header\">\r\n      <h6 class=\"modal-title ml-2\">\r\n      <dxc-claims-label id=\"lblBaseLookupDialogHeader\" [text]=\"label\"></dxc-claims-label></h6>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body baselookup-modal-body\">\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                encapsulation: ViewEncapsulation.None,
                styles: [".example-chip-list{width:100%}.btnhieght{height:38px}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#d2d6dc}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}dxc-claims-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}dxc-claims-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper .mat-form-field-flex .mat-form-field-infix{border-top:.2rem}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.mat-select-arrow{width:0;height:0;border-left:7px solid transparent!important;border-right:7px solid transparent!important;border-top:7px solid!important;margin:0 4px}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.dialog{position:fixed;z-index:3300;right:0;bottom:0;top:54px!important;left:0}.outermodalpadding{padding:15px}.base-lookup-grid_height .ag-height{height:calc(100vh - 370px)!important}.base-lookup-dialog{padding:10px 7px 3px;position:inherit}.base-lookup-dialog .modal-header,.baselookup-modal-body{padding:0!important}.lookup-mode-container{display:-webkit-box;display:flex;border-bottom:.001em solid}"]
            }] }
];
/** @nocollapse */
BaselookupComponent.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: LookupService },
    { type: Helper },
    { type: GridService }
];
BaselookupComponent.propDecorators = {
    searchInput: [{ type: ViewChild, args: ['searchInput', { read: ElementRef, static: false },] }],
    searchInputAutoTrigger: [{ type: ViewChild, args: ['searchInput', { read: MatAutocompleteTrigger, static: false },] }],
    searchInput2: [{ type: ViewChild, args: ['input', { static: false },] }],
    matAutocomplete: [{ type: ViewChild, args: ['auto', { static: false },] }],
    lookupformfield: [{ type: ViewChild, args: ['lookupformfield', { read: ElementRef, static: false },] }],
    gridTemplate1: [{ type: ViewChild, args: ['gridTemplate1', { read: ElementRef, static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
    removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
    key: [{ type: Input, args: ['key',] }],
    required: [{ type: Input, args: ['required',] }],
    codeRequest: [{ type: Input, args: ['sourcerequest',] }],
    resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
    codeGridStateReq: [{ type: Input }],
    defaulttoolbar: [{ type: Input, args: ['defaulttoolbar',] }],
    customtoolbar: [{ type: Input, args: ['customtoolbar',] }],
    customPanel: [{ type: Input, args: ['custompanel',] }],
    overrideModal: [{ type: Input, args: ['overridemodal',] }],
    disabled: [{ type: Input }],
    displayFn: [{ type: Input, args: ['displayfn',] }],
    resultFormatfn: [{ type: Input, args: ['resultformatfn',] }],
    node: [{ type: Input }],
    setSelectionResult: [{ type: Input, args: ['setSelectionResult',] }],
    lookupGridEvent: [{ type: Input, args: ['lookupGridEvent',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    enableQuickLookup: [{ type: Input, args: ['enablequicklookup',] }],
    quickLookupRequest: [{ type: Input, args: ['quicklookuprequest',] }],
    typeAheadLength: [{ type: Input, args: ['typeaheadlength',] }],
    resultChange: [{ type: Output }],
    lookupEvent: [{ type: Output }],
    result: [{ type: Input }],
    isPanelOpen: [{ type: Input }],
    isPanelOpenChange: [{ type: Output }],
    templateRef: [{ type: ContentChild, args: [TemplateRef, { static: true },] }]
};
if (false) {
    /** @type {?} */
    BaselookupComponent.prototype.searchInput;
    /** @type {?} */
    BaselookupComponent.prototype.searchInputAutoTrigger;
    /** @type {?} */
    BaselookupComponent.prototype.searchInput2;
    /** @type {?} */
    BaselookupComponent.prototype.matAutocomplete;
    /** @type {?} */
    BaselookupComponent.prototype.lookupformfield;
    /** @type {?} */
    BaselookupComponent.prototype.gridTemplate1;
    /** @type {?} */
    BaselookupComponent.prototype.id;
    /** @type {?} */
    BaselookupComponent.prototype.lookupType;
    /** @type {?} */
    BaselookupComponent.prototype.mode;
    /** @type {?} */
    BaselookupComponent.prototype.gridMode;
    /** @type {?} */
    BaselookupComponent.prototype.label;
    /** @type {?} */
    BaselookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    BaselookupComponent.prototype.key;
    /** @type {?} */
    BaselookupComponent.prototype.required;
    /** @type {?} */
    BaselookupComponent.prototype.codeRequest;
    /** @type {?} */
    BaselookupComponent.prototype.resourceRequest;
    /** @type {?} */
    BaselookupComponent.prototype.codeGridStateReq;
    /** @type {?} */
    BaselookupComponent.prototype.defaulttoolbar;
    /** @type {?} */
    BaselookupComponent.prototype.customtoolbar;
    /** @type {?} */
    BaselookupComponent.prototype.customPanel;
    /** @type {?} */
    BaselookupComponent.prototype.overrideModal;
    /** @type {?} */
    BaselookupComponent.prototype.disabled;
    /** @type {?} */
    BaselookupComponent.prototype.displayFn;
    /** @type {?} */
    BaselookupComponent.prototype.resultFormatfn;
    /** @type {?} */
    BaselookupComponent.prototype.node;
    /** @type {?} */
    BaselookupComponent.prototype.setSelectionResult;
    /** @type {?} */
    BaselookupComponent.prototype.lookupGridEvent;
    /** @type {?} */
    BaselookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    BaselookupComponent.prototype.enableQuickLookup;
    /** @type {?} */
    BaselookupComponent.prototype.quickLookupRequest;
    /** @type {?} */
    BaselookupComponent.prototype.typeAheadLength;
    /** @type {?} */
    BaselookupComponent.prototype.resultChange;
    /** @type {?} */
    BaselookupComponent.prototype.lookupEvent;
    /** @type {?} */
    BaselookupComponent.prototype.resultValue;
    /** @type {?} */
    BaselookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    BaselookupComponent.prototype.isPanelOpenChange;
    /** @type {?} */
    BaselookupComponent.prototype.globalResource;
    /** @type {?} */
    BaselookupComponent.prototype.visible;
    /** @type {?} */
    BaselookupComponent.prototype.selectable;
    /** @type {?} */
    BaselookupComponent.prototype.removable;
    /** @type {?} */
    BaselookupComponent.prototype.separatorKeysCodes;
    /** @type {?} */
    BaselookupComponent.prototype.lookupCtrl;
    /** @type {?} */
    BaselookupComponent.prototype.filteredOptions;
    /** @type {?} */
    BaselookupComponent.prototype.lookupTypeValues;
    /** @type {?} */
    BaselookupComponent.prototype.lookupModeValues;
    /** @type {?} */
    BaselookupComponent.prototype.chipwidth;
    /** @type {?} */
    BaselookupComponent.prototype.displayValue;
    /** @type {?} */
    BaselookupComponent.prototype.hideTemplateBox;
    /** @type {?} */
    BaselookupComponent.prototype.RowSelectionTypeValues;
    /** @type {?} */
    BaselookupComponent.prototype.gridModeValues;
    /** @type {?} */
    BaselookupComponent.prototype.calcRight;
    /** @type {?} */
    BaselookupComponent.prototype.calcBottom;
    /** @type {?} */
    BaselookupComponent.prototype.showGrid;
    /** @type {?} */
    BaselookupComponent.prototype.templateRef;
    /** @type {?} */
    BaselookupComponent.prototype.gridEventResponse;
    /** @type {?} */
    BaselookupComponent.prototype.gridResponse;
    /** @type {?} */
    BaselookupComponent.prototype.open;
    /** @type {?} */
    BaselookupComponent.prototype.openPanelList;
    /** @type {?} */
    BaselookupComponent.prototype.calcWidth;
    /** @type {?} */
    BaselookupComponent.prototype.chipmouseEnter;
    /** @type {?} */
    BaselookupComponent.prototype.chipmouseLeave;
    /** @type {?} */
    BaselookupComponent.prototype.lookupDisplayFn;
    /** @type {?} */
    BaselookupComponent.prototype.resultLookupDisplayFn;
    /** @type {?} */
    BaselookupComponent.prototype.rowSelection;
    /** @type {?} */
    BaselookupComponent.prototype.calcGridWidth;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.filterFn;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.lookupService;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.commonServiceEvent;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.gridService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9iYXNlbG9va3VwL2Jhc2Vsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQ0EsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDbkcsT0FBTyxFQUNMLFNBQVMsRUFBRSxVQUFVLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQ3ZELFlBQVksRUFBaUIsaUJBQWlCLEVBQUUsWUFBWSxFQUFFLFdBQVcsRUFDMUUsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFLLE1BQU0sdUJBQXVCLENBQUM7QUFDeEQsT0FBTyxFQUFnQyxlQUFlLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUV2SCxPQUFPLEVBQUUsVUFBVSxFQUFFLEVBQUUsRUFBYyxNQUFNLE1BQU0sQ0FBQztBQUNsRCxPQUFPLEVBQUUsR0FBRyxFQUFhLFlBQVksRUFBRSxvQkFBb0IsRUFBRSxTQUFTLEVBQXNCLFFBQVEsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdILE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsU0FBUyxFQUFFLGdCQUFnQixFQUFrQixNQUFNLGlDQUFpQyxDQUFDO0FBRTlGLE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQzVFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0scUNBQXFDLENBQUM7QUFDbEUsT0FBTyxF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RCxpREFBMEQ7O0lBQzFELDhDQUE4Qzs7SUFHOUMsMkNBQzRFOztJQUU1RSwwQ0FBMkU7O0lBYzNFLDBDQUFZOztJQUNaLDBDQUE2Qjs7SUFFN0IsZ0RBQTBEOztJQUMxRCw2Q0FBMEM7O0lBQzFDLHNDQUFlOztJQUNmLHlDQUFrQjs7SUFDbEIsd0NBQWlCOztJQUNqQixpREFBOEM7O0lBQzlDLHlDQUErQjs7SUFDL0IsOENBQWlDOztJQUNqQywrQ0FBK0I7O0lBQy9CLCtDQUF3Qjs7SUFDeEIsd0NBQWdCOztJQUNoQiwyQ0FBa0I7O0lBQ2xCLDhDQUF3Qjs7SUFDeEIscURBQTBDOztJQUMxQyw2Q0FBMEI7O0lBQzFCLHdDQUFzQjs7SUFDdEIseUNBQXVCOztJQUN2Qix1Q0FBZ0I7O0lBTWhCLDBDQUM4Qjs7SUFzRDlCLGdEQVFDOztJQUVELDJDQWNDOztJQUVELG1DQU9DOztJQUVELDRDQUlDOztJQUVELHdDQUtDOztJQUVELDZDQUVDOztJQUVELDZDQUVDOztJQTRERCw4Q0FLQzs7SUFFRCxvREFJQzs7SUFJRCwyQ0FVQzs7SUFFRCw0Q0FZQzs7Ozs7SUFpRkQsdUNBd0JFOzs7OztJQTdUVSxxQ0FBeUM7Ozs7O0lBQUUsNENBQW9DOzs7OztJQUFFLGlEQUFrQzs7Ozs7SUFBRSwwQ0FBZ0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBCdXR0b25Db21wb25lbnQgfSBmcm9tICcuLy4uLy4uL2J1dHRvbi9idXR0b24uY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsIEFmdGVyVmlld0luaXQsIFZpZXdFbmNhcHN1bGF0aW9uLCBDb250ZW50Q2hpbGQsIFRlbXBsYXRlUmVmLCBPbkRlc3Ryb3ksIE9uQ2hhbmdlc1xyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ09NTUEsIEVOVEVSLCBUIH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2tleWNvZGVzJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlLCBNYXRBdXRvY29tcGxldGVUcmlnZ2VyIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUsIG9mLCBvYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgc3RhcnRXaXRoLCBkZWJvdW5jZVRpbWUsIGRpc3RpbmN0VW50aWxDaGFuZ2VkLCBzd2l0Y2hNYXAsIGZpbHRlciwgY2F0Y2hFcnJvciwgZmluYWxpemUgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IExvb2t1cFNlcnZpY2UgfSBmcm9tICcuLi8uLi8uLi9zZXJ2aWNlcy9sb29rdXAvbG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFdmVudFR5cGUsIFJvd1NlbGVjdGlvblR5cGUsIElFdmVudFJlc3BvbnNlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEdyaWRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vLi4vc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIGFzIEFjdGlvbiwgRUFjdGlvbiB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBHcmlkQ29tcG9uZW50IH0gZnJvbSAnLi4vLi4vZ3JpZC9ncmlkLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEFjdGlvbiBhcyBHcmlkQWN0aW9uIH0gZnJvbSAnLi4vLi4vZ3JpZC9ncmlkYWN0aW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1iYXNlbG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmVcclxufSlcclxuZXhwb3J0IGNsYXNzIEJhc2Vsb29rdXBDb21wb25lbnQ8VD4gaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgT25EZXN0cm95LCBBZnRlclZpZXdJbml0IHtcclxuICBAVmlld0NoaWxkKCdzZWFyY2hJbnB1dCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBzZWFyY2hJbnB1dDogRWxlbWVudFJlZjxIVE1MSW5wdXRFbGVtZW50PjtcclxuICBAVmlld0NoaWxkKCdzZWFyY2hJbnB1dCcsIHsgcmVhZDogTWF0QXV0b2NvbXBsZXRlVHJpZ2dlciwgc3RhdGljOiBmYWxzZSB9KSBzZWFyY2hJbnB1dEF1dG9UcmlnZ2VyO1xyXG4gIEBWaWV3Q2hpbGQoJ2lucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0MjogTWF0QXV0b2NvbXBsZXRlVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdhdXRvJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdEF1dG9jb21wbGV0ZTogTWF0QXV0b2NvbXBsZXRlO1xyXG4gIEBWaWV3Q2hpbGQoJ2xvb2t1cGZvcm1maWVsZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBsb29rdXBmb3JtZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnZ3JpZFRlbXBsYXRlMScsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBncmlkVGVtcGxhdGUxOiBFbGVtZW50UmVmO1xyXG4gIC8vQFZpZXdDaGlsZCgnbG9va3VwR3JpZCcsIHsgc3RhdGljOiBmYWxzZSB9KSBsb29rdXBHcmlkOiBHcmlkQ29tcG9uZW50O1xyXG5cclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5TRUxFQ1Q7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVtb3ZlaWNvbmFyaWFsYWJlbCcpIHJlbW92ZWljb25hcmlhbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ3NvdXJjZXJlcXVlc3QnKSBjb2RlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNvZGVHcmlkU3RhdGVSZXE6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGVmYXVsdHRvb2xiYXInKSBkZWZhdWx0dG9vbGJhcjogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdjdXN0b210b29sYmFyJykgY3VzdG9tdG9vbGJhcjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY3VzdG9tcGFuZWwnKSBjdXN0b21QYW5lbCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnb3ZlcnJpZGVtb2RhbCcpIG92ZXJyaWRlTW9kYWwgPSBmYWxzZTtcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnZGlzcGxheWZuJykgZGlzcGxheUZuOiAoaW5wdXQ6IGFueSkgPT4gJyc7XHJcbiAgQElucHV0KCdyZXN1bHRmb3JtYXRmbicpIHJlc3VsdEZvcm1hdGZuOiAoaW5wdXQ6IGFueSkgPT4gVDtcclxuICBASW5wdXQoKSBub2RlID0gJyc7XHJcbiAgQElucHV0KCdzZXRTZWxlY3Rpb25SZXN1bHQnKSBzZXRTZWxlY3Rpb25SZXN1bHQ6IChpbnB1dDogYW55LCByZXN1bHQ6IGFueSkgPT4gW3t9XTtcclxuICBASW5wdXQoJ2xvb2t1cEdyaWRFdmVudCcpIGxvb2t1cEdyaWRFdmVudDogKGlucHV0OiBhbnkpID0+IGJvb2xlYW47XHJcbiAgQElucHV0KCdncmlkc3RhdGVyZXF1ZXN0JykgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdlbmFibGVxdWlja2xvb2t1cCcpIGVuYWJsZVF1aWNrTG9va3VwOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoJ3F1aWNrbG9va3VwcmVxdWVzdCcpIHF1aWNrTG9va3VwUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd0eXBlYWhlYWRsZW5ndGgnKSB0eXBlQWhlYWRMZW5ndGggPSAwO1xyXG5cclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PiA9IG5ldyBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PigpO1xyXG5cclxuICBAT3V0cHV0KCkgbG9va3VwRXZlbnQ6IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIHRoaXMuc2V0UmVzdWx0KHZhbCk7XHJcbiAgICB0aGlzLnJlc3VsdENoYW5nZS5lbWl0KHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIEBJbnB1dCgpIGlzUGFuZWxPcGVuID0gZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKSBpc1BhbmVsT3BlbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBnbG9iYWxSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICB2aXNpYmxlID0gdHJ1ZTtcclxuICBzZWxlY3RhYmxlID0gdHJ1ZTtcclxuICByZW1vdmFibGUgPSB0cnVlO1xyXG4gIHNlcGFyYXRvcktleXNDb2RlczogbnVtYmVyW10gPSBbRU5URVIsIENPTU1BXTtcclxuICBsb29rdXBDdHJsID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgZmlsdGVyZWRPcHRpb25zOiBPYnNlcnZhYmxlPFRbXT47XHJcbiAgbG9va3VwVHlwZVZhbHVlcyA9IEVMb29rdXBUeXBlO1xyXG4gIGxvb2t1cE1vZGVWYWx1ZXMgPSBNb2RlO1xyXG4gIGNoaXB3aWR0aCA9IDMzMjtcclxuICBkaXNwbGF5VmFsdWUgPSAnJztcclxuICBoaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICBSb3dTZWxlY3Rpb25UeXBlVmFsdWVzID0gUm93U2VsZWN0aW9uVHlwZTtcclxuICBncmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGNhbGNSaWdodCA9IHVuZGVmaW5lZDtcclxuICBjYWxjQm90dG9tID0gdW5kZWZpbmVkO1xyXG4gIHNob3dHcmlkID0gdHJ1ZTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgbG9va3VwU2VydmljZTogTG9va3VwU2VydmljZSwgcHJpdmF0ZSBjb21tb25TZXJ2aWNlRXZlbnQ6IEhlbHBlciwgcHJpdmF0ZSBncmlkU2VydmljZTogR3JpZFNlcnZpY2UpIHtcclxuICAgIGNvbnNvbGUubG9nKCd0aGlzLnR5cGUnLCB0aGlzLmxvb2t1cFR5cGUpO1xyXG4gIH1cclxuXHJcbiAgQENvbnRlbnRDaGlsZChUZW1wbGF0ZVJlZiwgeyBzdGF0aWM6IHRydWUgfSlcclxuICB0ZW1wbGF0ZVJlZjogVGVtcGxhdGVSZWY8YW55PjtcclxuXHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5nbG9iYWxSZXNvdXJjZSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2U7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuU0lOR0xFKSB7XHJcbiAgICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNvbmZpZ3VyZUZpbHRlcmVkT3B0aW9ucygpO1xyXG4gICAgaWYgKHRoaXMubG9va3VwQ3RybCAhPT0gbnVsbCkge1xyXG4gICAgICBpZiAodGhpcy5kaXNhYmxlZCkge1xyXG4gICAgICAgIHRoaXMubG9va3VwQ3RybC5kaXNhYmxlKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5sb29rdXBDdHJsLmVuYWJsZSgpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLk9OTE9BRCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcygpIHtcclxuICAgIGlmICh0aGlzLmxvb2t1cEN0cmwgIT09IG51bGwpIHtcclxuICAgICAgaWYgKHRoaXMuZGlzYWJsZWQpIHtcclxuICAgICAgICB0aGlzLmxvb2t1cEN0cmwuZGlzYWJsZSgpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMubG9va3VwQ3RybC5lbmFibGUoKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLmNvZGVSZXF1ZXN0ID0gbnVsbDtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IHRoaXMubG9va3VwVHlwZVZhbHVlcy5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5jYWxjV2lkdGgoKTtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIpIHtcclxuICAgICAgdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLnBhbmVsQ2xvc2luZ0FjdGlvbnMuc3Vic2NyaWJlKFxyXG4gICAgICAgIChyZXN1bHQpID0+IHtcclxuICAgICAgICAgIGxldCBzZWxlY3RlZE9wdGlvbiA9IHVuZGVmaW5lZDtcclxuICAgICAgICAgIGlmICh0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYWN0aXZlT3B0aW9uICYmIHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5hdXRvY29tcGxldGUpIHtcclxuICAgICAgICAgICAgc2VsZWN0ZWRPcHRpb24gPSB7fTtcclxuICAgICAgICAgICAgc2VsZWN0ZWRPcHRpb24ub3B0aW9uID0gdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmFjdGl2ZU9wdGlvbjtcclxuICAgICAgICAgICAgc2VsZWN0ZWRPcHRpb24uc291cmNlID0gdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmF1dG9jb21wbGV0ZTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChzZWxlY3RlZE9wdGlvbikge1xyXG4gICAgICAgICAgICB0aGlzLnNlbGVjdGVkKHNlbGVjdGVkT3B0aW9uKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRSZXNwb25zZSA9IChldikgPT4ge1xyXG4gICAgaWYgKHRoaXMubG9va3VwR3JpZEV2ZW50KSB7XHJcbiAgICAgIGlmICh0aGlzLmxvb2t1cEdyaWRFdmVudChldikgPT0gdHJ1ZSkge1xyXG4gICAgICAgIHRoaXMuZ3JpZFJlc3BvbnNlKGV2KTtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5ncmlkUmVzcG9uc2UoZXYpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZFJlc3BvbnNlID0gKGV2KSA9PiB7XHJcbiAgICB0aGlzLmNhbGNXaWR0aCgpO1xyXG4gICAgc3dpdGNoIChldi5ldmVudHR5cGUpIHtcclxuICAgICAgY2FzZSBFdmVudFR5cGUuQ0xJQ0s6XHJcbiAgICAgICAgLy8gdGhpcy5zZXRSZXN1bHQoZXYuZGF0YSk7XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSBldi5kYXRhO1xyXG4gICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9ICF0aGlzLmlzUGFuZWxPcGVuO1xyXG4gICAgICAgIGJyZWFrO1xyXG5cclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW4gPSAoZXZlbnQpID0+IHtcclxuICAgIHRoaXMuaGlkZVRlbXBsYXRlQm94ID0gZmFsc2U7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9ICF0aGlzLmlzUGFuZWxPcGVuO1xyXG4gICAgICB0aGlzLmNhbGNHcmlkV2lkdGgoKTtcclxuICAgIH0sIDApO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5QQU5FTE9QRU4pO1xyXG4gIH1cclxuXHJcbiAgb3BlblBhbmVsTGlzdCA9IChldmVudCkgPT4ge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuc2VhcmNoSW5wdXQyLm9wZW5QYW5lbCgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBjYWxjV2lkdGggPSAoKSA9PiB7XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHJhZGl4XHJcbiAgICBpZiAodGhpcy5sb29rdXBmb3JtZmllbGQgJiYgdGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudCAmJiB0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoKSB7XHJcbiAgICAgIHRoaXMuY2hpcHdpZHRoID0gKHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGggLSA0Mik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjaGlwbW91c2VFbnRlciA9ICgpID0+IHtcclxuICAgIHRoaXMucmVtb3ZhYmxlID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIGNoaXBtb3VzZUxlYXZlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5yZW1vdmFibGUgPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIGFkZChldmVudDogTWF0Q2hpcElucHV0RXZlbnQpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0ID0gZXZlbnQuaW5wdXQ7XHJcbiAgICBjb25zdCB2YWx1ZSA9IGV2ZW50LnZhbHVlO1xyXG5cclxuICAgIGlmICgodmFsdWUgfHwgJycpLnRyaW0oKSkge1xyXG4gICAgICB0aGlzLnJlc3VsdC5wdXNoKHZhbHVlLnRyaW0oKSk7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGlucHV0KSB7XHJcbiAgICAgIGlucHV0LnZhbHVlID0gJyc7XHJcbiAgICB9XHJcbiAgICB0aGlzLmxvb2t1cEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgfVxyXG5cclxuICByZW1vdmUoY29kZTogYW55KTogdm9pZCB7XHJcblxyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuTVVMVEk6XHJcbiAgICAgICAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKGNvZGUpO1xyXG4gICAgICAgIGlmIChpbmRleCA+PSAwKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdC5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0ge307XHJcbiAgICAgICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgICAgIHRoaXMuZGlzcGxheVZhbHVlID0gJyc7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLlJFTU9WRSk7XHJcbiAgfVxyXG5cclxuICBzZWxlY3RlZChldmVudDogTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5jYWxjV2lkdGgoKTtcclxuICAgIGxldCBzZWxlY3RlZE9wdGlvbjogQXJyYXk8VD4gfCBUID0gW107XHJcbiAgICB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gc2VsZWN0ZWRPcHRpb24ucHVzaChldmVudC5vcHRpb24udmFsdWUpIDogc2VsZWN0ZWRPcHRpb24gPSBldmVudC5vcHRpb24udmFsdWU7XHJcbiAgICBpZiAodGhpcy5yZXN1bHRGb3JtYXRmbikge1xyXG4gICAgICB0aGlzLnJlc3VsdCA9IHRoaXMucmVzdWx0Rm9ybWF0Zm4oc2VsZWN0ZWRPcHRpb24pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5yZXN1bHQgPSAoc2VsZWN0ZWRPcHRpb24gYXMgVCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNlYXJjaElucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSAnJztcclxuICAgIC8vIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgIHRoaXMuaGlkZVRlbXBsYXRlQm94ID0gdHJ1ZTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICB9XHJcblxyXG4gIHBhbmVsT3BlbigpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5pc1BhbmVsT3BlbiA9IHRydWU7XHJcbiAgICB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBwYW5lbENsb3NlKCk6IHZvaWQge1xyXG4gICAgLy8vLyB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBsb29rdXBEaXNwbGF5Rm4gPSAoaXRlbTogVCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuZGlzcGxheUZuKSB7XHJcbiAgICAgIHRoaXMuZGlzcGxheVZhbHVlID0gdGhpcy5kaXNwbGF5Rm4oaXRlbSk7XHJcbiAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlWYWx1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlc3VsdExvb2t1cERpc3BsYXlGbiA9IChpdGVtOiBUKSA9PiB7XHJcbiAgICBpZiAodGhpcy5kaXNwbGF5Rm4pIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheUZuKGl0ZW0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG5cclxuICByb3dTZWxlY3Rpb24gPSAoKSA9PiB7XHJcbiAgICBjb25zdCBzZWxlY3RlZFJvd3MgPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzLnRvSlMoKTtcclxuICAgIGlmIChzZWxlY3RlZFJvd3MgPT0gbnVsbCB8fCBzZWxlY3RlZFJvd3MubGVuZ3RoIDw9IDApIHtcclxuICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5OT1NFTEVDVEVEUk9XKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0ID0gc2VsZWN0ZWRSb3dzO1xyXG4gICAgICB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICAgICAgdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuY2xlYXJHcmlkU2VsZWN0ZWRSb3coKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGNHcmlkV2lkdGggPSAoKSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZFRlbXBsYXRlMSAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudCAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSB7XHJcbiAgICAgICAgdGhpcy5jYWxjUmlnaHQgPSAod2luZG93LmlubmVyV2lkdGggLSB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSA8IDg1MCA/XHJcbiAgICAgICAgICAwIDogdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdDtcclxuICAgICAgfVxyXG4gICAgICBpZiAodGhpcy5ncmlkVGVtcGxhdGUxICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50ICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkge1xyXG4gICAgICAgIHRoaXMuY2FsY0JvdHRvbSA9ICh3aW5kb3cuaW5uZXJIZWlnaHQpIC0gKHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkgPCAyNTAgP1xyXG4gICAgICAgICAgJzE1MHB4JyA6IHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCArICdweCc7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgX2NsZWFyRmlsdGVyKCk6IE9ic2VydmFibGU8VFtdPiB7XHJcbiAgICBsZXQgbGlzdDogYW55ID0gW107XHJcbiAgICByZXR1cm4gbGlzdC5maWx0ZXIob3B0aW9uID0+IHtcclxuICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheUZuKG9wdGlvbik7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgX2ZpbHRlcih2YWw6IHN0cmluZyk6IE9ic2VydmFibGU8VFtdPiB7XHJcblxyXG4gICAgLy8gQWRkIFF1ZXJ5c3RyaW5nIHBhcm1zIGZvciBBdXRvLWNvbXBsZXRlXHJcbiAgICBpZiAoIXRoaXMuZW5hYmxlUXVpY2tMb29rdXApXHJcbiAgICAgIHJldHVybiBvZih1bmRlZmluZWQpXHJcbiAgICAgICAgLnBpcGUoZmluYWxpemUoKCkgPT4geyB9KSk7XHJcbiAgICBsZXQgcmVxdWVzdCA9IHVuZGVmaW5lZDtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChFQWN0aW9uLkFVVE9DT01QTEVURUlOSVQpO1xyXG4gICAgaWYgKHRoaXMucXVpY2tMb29rdXBSZXF1ZXN0KVxyXG4gICAgICByZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy5xdWlja0xvb2t1cFJlcXVlc3QpO1xyXG4gICAgZWxzZVxyXG4gICAgICByZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy5jb2RlUmVxdWVzdCk7XHJcbiAgICBpZiAodmFsKSB7XHJcbiAgICAgIHJlcXVlc3QucGFyYW1zID0gKCFyZXF1ZXN0LnBhcmFtcykgPyBuZXcgSHR0cFBhcmFtcygpLnNldChcImxvb2t1cHN0cmluZ1wiLCB2YWwpIDogcmVxdWVzdC5wYXJhbXMuYXBwZW5kKFwibG9va3Vwc3RyaW5nXCIsIHZhbCk7XHJcbiAgICB9XHJcblxyXG4gICAgcmV0dXJuIHRoaXMubG9va3VwU2VydmljZS5nZXREYXRhKHJlcXVlc3QpXHJcbiAgICAgIC5waXBlKFxyXG4gICAgICAgIG1hcChyZXNwb25zZSA9PiByZXNwb25zZS5fZW1iZWRkZWRbdGhpcy5ub2RlXS5maWx0ZXIob3B0aW9uID0+IHtcclxuICAgICAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlGbihvcHRpb24pO1xyXG4gICAgICAgIH0pKVxyXG4gICAgICApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRSZXN1bHQodmFsKSB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSkge1xyXG4gICAgICBpZiAoIXRoaXMucmVzdWx0VmFsdWUpIHtcclxuICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gW107XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGlmICh0aGlzLnNldFNlbGVjdGlvblJlc3VsdCkge1xyXG4gICAgICBsZXQgdXBkYXRlZEVsZW1lbnQ6IEFycmF5PGFueT4gfCB7fSA9IHRoaXMuc2V0U2VsZWN0aW9uUmVzdWx0KHZhbCwgdGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJKSB7XHJcbiAgICAgICAgaWYgKHVwZGF0ZWRFbGVtZW50ICE9IG51bGwgJiYgQXJyYXkuaXNBcnJheSh1cGRhdGVkRWxlbWVudCkpIHtcclxuICAgICAgICAgIHVwZGF0ZWRFbGVtZW50LmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4oZWxlbWVudCk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHVwZGF0ZWRFbGVtZW50O1xyXG4gICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgICBjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG4gICAgICAgICAgaWYgKHZhbCAmJiB2YWwuY29uc3RydWN0b3IgPT09IEFycmF5KSB7XHJcbiAgICAgICAgICAgIHZhbC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQpKTtcclxuICAgICAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgfHwgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApIHtcclxuICAgICAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+IHguaWQgPT09IHZhbC5pZCk7XHJcbiAgICAgICAgICAgIGlmICgoIWZpbHRlcmVkVmFsdWUpIHx8IChmaWx0ZXJlZFZhbHVlICYmIGZpbHRlcmVkVmFsdWUubGVuZ3RoIDw9IDApKSB7XHJcbiAgICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKHZhbCk7XHJcbiAgICAgICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odmFsKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICAgICAgICB0aGlzLmxvb2t1cEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih2YWwpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgZmlsdGVyRm4gPSB0aGlzLmxvb2t1cEN0cmwudmFsdWVDaGFuZ2VzLnBpcGUoXHJcbiAgICBkZWJvdW5jZVRpbWUoNDAwKSxcclxuICAgIGRpc3RpbmN0VW50aWxDaGFuZ2VkKCksXHJcbiAgICBzd2l0Y2hNYXAoKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZSAhPT0gbnVsbCAmJiB2YWx1ZSAhPT0gJycpIHtcclxuICAgICAgICBpZiAodmFsdWUubGVuZ3RoID49IHRoaXMudHlwZUFoZWFkTGVuZ3RoKSB7XHJcbiAgICAgICAgICByZXR1cm4gdGhpcy5fZmlsdGVyKHZhbHVlKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG5cclxuICAgICAgICAgIHRoaXMuZmlsdGVyZWRPcHRpb25zID0gbmV3IE9ic2VydmFibGU8VFtdPigpO1xyXG4gICAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICAgIHRoaXMuZmlsdGVyZWRPcHRpb25zID0gdGhpcy5maWx0ZXJGbjtcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgcmV0dXJuIG5ldyBPYnNlcnZhYmxlPFRbXT4oKTtcclxuICAgICAgICB9XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSBuZXcgT2JzZXJ2YWJsZTxUW10+KCk7XHJcbiAgICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLmZpbHRlcmVkT3B0aW9ucyA9IHRoaXMuZmlsdGVyRm47XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgcmV0dXJuIG5ldyBPYnNlcnZhYmxlPFRbXT4oKTtcclxuICAgICAgfVxyXG4gICAgfSksXHJcbiAgICBmaW5hbGl6ZSgoKSA9PiB7IHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uT05SRUFEWSk7IH0pXHJcbiAgKTtcclxuXHJcblxyXG4gIHByaXZhdGUgY29uZmlndXJlRmlsdGVyZWRPcHRpb25zKCkge1xyXG4gICAgaWYgKHRoaXMubW9kZSA9PT0gTW9kZS5TRUxFQ1QpIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLl9maWx0ZXIoJycpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLmZpbHRlckZuO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuIl19