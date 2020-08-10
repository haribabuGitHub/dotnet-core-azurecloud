/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/baselookup/baselookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ElementRef, ViewChild, Input, Output, EventEmitter, ViewEncapsulation, ContentChild, TemplateRef } from '@angular/core';
import { FormControl } from '@angular/forms';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { MatAutocomplete, MatAutocompleteTrigger } from '@angular/material/autocomplete';
import { map, debounceTime, distinctUntilChanged, switchMap, finalize } from 'rxjs/operators';
import { LookupService } from '../../../services/lookup/lookup.service';
import { EventType, RowSelectionType } from '../../../models/grid/grid.model';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { Helper } from '../../../helpers/grid/helper';
import { GridService } from '../../../services/grid/grid.service';
import { EAction as Action } from '../../../models/startup/configuration.model';
/**
 * @template T
 */
export class BaselookupComponent {
    /**
     * @param {?} lookupService
     * @param {?} commonServiceEvent
     * @param {?} gridService
     */
    constructor(lookupService, commonServiceEvent, gridService) {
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
        this.chipwidth = 272;
        this.displayValue = '';
        this.hideTemplateBox = false;
        this.RowSelectionTypeValues = RowSelectionType;
        this.gridModeValues = GridMode;
        this.calcRight = undefined;
        this.calcBottom = undefined;
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        (ev) => {
            switch (ev.eventtype) {
                case EventType.CLICK:
                    // this.setResult(ev.data);
                    this.result = ev.data;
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
            // console.log(this.myDiv.nativeElement.innerHTML);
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
        this.rowSelection = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const selectedRows = this.commonServiceEvent.gridSelectedRows.toJS();
            this.result = selectedRows;
            this.isPanelOpen = false;
            this.lookupEvent.emit(Action.ADD);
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
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.removable = false;
        }
        this.configureFilteredOptions();
        this.lookupEvent.emit(Action.ONLOAD);
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.calcWidth();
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
                this.lookupDisplayFn(this.result);
                break;
        }
        this.lookupEvent.emit(Action.REMOVE);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    selected(event) {
        this.result = ((/** @type {?} */ (event.option.value)));
        this.searchInput.nativeElement.value = '';
        this.lookupCtrl.setValue(null);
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
     * @param {?} val
     * @return {?}
     */
    _filter(val) {
        return this.lookupService.getData(this.codeRequest)
            .pipe(map((/**
         * @param {?} response
         * @return {?}
         */
        response => response.list.filter((/**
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
            let updatedElement = this.setSelectionResult(val);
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
                        if (!filteredValue) {
                            this.resultValue.push(val);
                            this.lookupDisplayFn(val);
                        }
                    }
                    break;
                default:
                    this.resultValue = val;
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
            this.filteredOptions = this.lookupCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged(), switchMap((/**
             * @param {?} value
             * @return {?}
             */
            (value) => {
                return this._filter(value || '');
            })), finalize((/**
             * @return {?}
             */
            () => { this.lookupEvent.emit(Action.ONREADY); })));
        }
    }
}
BaselookupComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-baselookup',
                template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field class=\"example-chip-list\" #lookupformfield\r\n[class.disabled]=\"disabled\">\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list id=\"multichips\" #chipList aria-label=\"\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n          (removed)=\"remove(item)\" style=\"margin-bottom: 2%;\">\r\n          {{lookupDisplayFn(item)}}\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list #chipList aria-label=\"\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter() \" (mouseleave)=\"chipmouseLeave()\">\r\n        {{lookupDisplayFn(result)}}\r\n        <mat-icon matChipRemove class=\"\" *ngIf=\"removable\" [style.float]=\"'right'\">cancel</mat-icon>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input matInput *ngIf=\"displayValue ===''\" focus=\"true\" placeholder=\"Search....\" #searchInput\r\n        [formControl]=\"lookupCtrl\" class=\"mat-input-element\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" (click)=\"open($event)\" style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\">\r\n        <div class=\"mat-select-arrow\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{code['desc']}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input matInput *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\"\r\n    #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" (click)=\"openPanelList($event)\" style=\"right: 0; float: right;\r\n  position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n        <input matInput focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\"\r\n          #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n\r\n        <div class=\"mat-select-arrow-wrapper\" (click)=\"open($event)\"\r\n        style=\"right: 0;\r\n        width: 8%;\r\n        right: 0;\r\n        float: right;\r\n        position: absolute;\r\n        bottom: 5%;\">\r\n          <div class=\"mat-select-arrow\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{lookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input matInput focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\"\r\n      #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" (click)=\"openPanelList($event)\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\">\r\n      <div class=\"mat-select-arrow\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{lookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div style=\"padding: 15px;\">\r\n    <div class=\"lookupIcon\" style=\"padding: 0px 0px 10px 0px;\">\r\n      <span>\r\n        <assureclaims-common-button iconname=\"done\" (onclick)=\"rowSelection()\"></assureclaims-common-button>\r\n      </span>\r\n      <span class=\"closeIcon\" style=\"float: right;\" *ngIf=\"gridclose\">\r\n        <a target=\"_self\" (click)=\"isPanelOpen = !isPanelOpen\">\r\n          <svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\" xmlns=\"http://www.w3.org/2000/svg\">\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\">\r\n            </path>\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n          </svg>\r\n        </a>\r\n      </span>\r\n    </div>\r\n    <assureclaims-common-grid [gridid]=\"id\" [paging]=\"true\" [width]=\"gridwidth\" [resource]=\"resourceRequest\"\r\n      (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"true\" [serversidesort]=\"true\">\r\n    </assureclaims-common-grid>\r\n  </div>\r\n</ng-template>\r\n\r\n\r\n<dxc-dialog *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div style=\"    color: #ffffff;\r\n  background-color: #175782 !important;\r\n  border-color: #175782 !important;\r\n  display: flex;\r\n  padding: 0% 1.2% 0% 1.2% !important;\">\r\n    <h4 class=\"modal-title\">{{label}}</h4>\r\n  </div>\r\n  <div>\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-dialog>\r\n",
                encapsulation: ViewEncapsulation.None,
                styles: [".example-chip-list{width:100%}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#d2d6dc}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}assureclaims-common-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}"]
            }] }
];
/** @nocollapse */
BaselookupComponent.ctorParameters = () => [
    { type: LookupService },
    { type: Helper },
    { type: GridService }
];
BaselookupComponent.propDecorators = {
    searchInput: [{ type: ViewChild, args: ['searchInput', { read: ElementRef, static: false },] }],
    searchInput2: [{ type: ViewChild, args: ['input', { static: false },] }],
    matAutocomplete: [{ type: ViewChild, args: ['auto', { static: false },] }],
    lookupformfield: [{ type: ViewChild, args: ['lookupformfield', { read: ElementRef, static: false },] }],
    gridTemplate1: [{ type: ViewChild, args: ['gridTemplate1', { read: ElementRef, static: false },] }],
    id: [{ type: Input, args: ['id',] }],
    lookupType: [{ type: Input, args: ['lookuptype',] }],
    mode: [{ type: Input, args: ['mode',] }],
    gridMode: [{ type: Input, args: ['gridmode',] }],
    label: [{ type: Input, args: ['label',] }],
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
    node: [{ type: Input }],
    setSelectionResult: [{ type: Input, args: ['setSelectionResult',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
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
    BaselookupComponent.prototype.node;
    /** @type {?} */
    BaselookupComponent.prototype.setSelectionResult;
    /** @type {?} */
    BaselookupComponent.prototype.gridStateRequest;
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
    BaselookupComponent.prototype.templateRef;
    /** @type {?} */
    BaselookupComponent.prototype.gridEventResponse;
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
    BaselookupComponent.prototype.rowSelection;
    /** @type {?} */
    BaselookupComponent.prototype.calcGridWidth;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQ0wsU0FBUyxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFDdkQsWUFBWSxFQUFpQixpQkFBaUIsRUFBRSxZQUFZLEVBQUUsV0FBVyxFQUMxRSxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUssTUFBTSx1QkFBdUIsQ0FBQztBQUN4RCxPQUFPLEVBQWdDLGVBQWUsRUFBRSxzQkFBc0IsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBR3ZILE9BQU8sRUFBRSxHQUFHLEVBQWEsWUFBWSxFQUFFLG9CQUFvQixFQUFFLFNBQVMsRUFBc0IsUUFBUSxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0gsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxTQUFTLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUU5RSxPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUM1RSxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDdEQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSxPQUFPLElBQUksTUFBTSxFQUFXLE1BQU0sNkNBQTZDLENBQUM7Ozs7QUFRekYsTUFBTSxPQUFPLG1CQUFtQjs7Ozs7O0lBaUU5QixZQUFvQixhQUE0QixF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RUM7O0lBbURELDhDQUtDOztJQUVELDJDQUtDOztJQUVELDRDQVlDOzs7OztJQTlJVyw0Q0FBb0M7Ozs7O0lBQUUsaURBQWtDOzs7OztJQUFFLDBDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJ1dHRvbkNvbXBvbmVudCB9IGZyb20gJy4vLi4vLi4vYnV0dG9uL2J1dHRvbi5jb21wb25lbnQnO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLCBBZnRlclZpZXdJbml0LCBWaWV3RW5jYXBzdWxhdGlvbiwgQ29udGVudENoaWxkLCBUZW1wbGF0ZVJlZlxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ09NTUEsIEVOVEVSLCBUIH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2tleWNvZGVzJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlLCBNYXRBdXRvY29tcGxldGVUcmlnZ2VyIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGgsIGRlYm91bmNlVGltZSwgZGlzdGluY3RVbnRpbENoYW5nZWQsIHN3aXRjaE1hcCwgZmlsdGVyLCBjYXRjaEVycm9yLCBmaW5hbGl6ZSB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9va3VwU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSwgUm93U2VsZWN0aW9uVHlwZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4uLy4uLy4uL2hlbHBlcnMvZ3JpZC9oZWxwZXInO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRUFjdGlvbiBhcyBBY3Rpb24sIEVBY3Rpb24gfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1iYXNlbG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmVcclxufSlcclxuZXhwb3J0IGNsYXNzIEJhc2Vsb29rdXBDb21wb25lbnQ8VD4gaW1wbGVtZW50cyBPbkluaXQsIEFmdGVyVmlld0luaXQge1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaElucHV0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0OiBFbGVtZW50UmVmPEhUTUxJbnB1dEVsZW1lbnQ+O1xyXG4gIEBWaWV3Q2hpbGQoJ2lucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0MjogTWF0QXV0b2NvbXBsZXRlVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdhdXRvJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdEF1dG9jb21wbGV0ZTogTWF0QXV0b2NvbXBsZXRlO1xyXG4gIEBWaWV3Q2hpbGQoJ2xvb2t1cGZvcm1maWVsZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBsb29rdXBmb3JtZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnZ3JpZFRlbXBsYXRlMScsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBncmlkVGVtcGxhdGUxOiBFbGVtZW50UmVmO1xyXG5cclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5TRUxFQ1Q7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgnc291cmNlcmVxdWVzdCcpIGNvZGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgY29kZUdyaWRTdGF0ZVJlcTogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdkZWZhdWx0dG9vbGJhcicpIGRlZmF1bHR0b29sYmFyOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoJ2N1c3RvbXRvb2xiYXInKSBjdXN0b210b29sYmFyOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCdjdXN0b21wYW5lbCcpIGN1c3RvbVBhbmVsID0gZmFsc2U7XHJcbiAgQElucHV0KCdvdmVycmlkZW1vZGFsJykgb3ZlcnJpZGVNb2RhbCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCdkaXNwbGF5Zm4nKSBkaXNwbGF5Rm46IChpbnB1dDogYW55KSA9PiAnJztcclxuICBASW5wdXQoKSBub2RlID0gJyc7XHJcbiAgQElucHV0KCdzZXRTZWxlY3Rpb25SZXN1bHQnKSBzZXRTZWxlY3Rpb25SZXN1bHQ6IChpbnB1dDogYW55KSA9PiBbe31dO1xyXG4gIEBJbnB1dCgnZ3JpZHN0YXRlcmVxdWVzdCcpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG5cclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PiA9IG5ldyBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PigpO1xyXG5cclxuICBAT3V0cHV0KCkgbG9va3VwRXZlbnQ6IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIHRoaXMuc2V0UmVzdWx0KHZhbCk7XHJcbiAgICB0aGlzLnJlc3VsdENoYW5nZS5lbWl0KHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIEBJbnB1dCgpIGlzUGFuZWxPcGVuID0gZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKSBpc1BhbmVsT3BlbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICB2aXNpYmxlID0gdHJ1ZTtcclxuICBzZWxlY3RhYmxlID0gdHJ1ZTtcclxuICByZW1vdmFibGUgPSB0cnVlO1xyXG4gIHNlcGFyYXRvcktleXNDb2RlczogbnVtYmVyW10gPSBbRU5URVIsIENPTU1BXTtcclxuICBsb29rdXBDdHJsID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgZmlsdGVyZWRPcHRpb25zOiBPYnNlcnZhYmxlPFRbXT47XHJcbiAgbG9va3VwVHlwZVZhbHVlcyA9IEVMb29rdXBUeXBlO1xyXG4gIGxvb2t1cE1vZGVWYWx1ZXMgPSBNb2RlO1xyXG4gIGNoaXB3aWR0aCA9IDI3MjtcclxuICBkaXNwbGF5VmFsdWUgPSAnJztcclxuICBoaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICBSb3dTZWxlY3Rpb25UeXBlVmFsdWVzID0gUm93U2VsZWN0aW9uVHlwZTtcclxuICBncmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGNhbGNSaWdodCA9IHVuZGVmaW5lZDtcclxuICBjYWxjQm90dG9tID0gdW5kZWZpbmVkO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGxvb2t1cFNlcnZpY2U6IExvb2t1cFNlcnZpY2UsIHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsIHByaXZhdGUgZ3JpZFNlcnZpY2U6IEdyaWRTZXJ2aWNlKSB7XHJcbiAgICBjb25zb2xlLmxvZygndGhpcy50eXBlJywgdGhpcy5sb29rdXBUeXBlKTtcclxuICB9XHJcblxyXG4gIEBDb250ZW50Q2hpbGQoVGVtcGxhdGVSZWYsIHsgc3RhdGljOiB0cnVlIH0pXHJcbiAgdGVtcGxhdGVSZWY6IFRlbXBsYXRlUmVmPGFueT47XHJcblxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IHRoaXMubG9va3VwVHlwZVZhbHVlcy5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5yZW1vdmFibGUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuY29uZmlndXJlRmlsdGVyZWRPcHRpb25zKCk7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLk9OTE9BRCk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuU0lOR0xFKSB7XHJcbiAgICAgIHRoaXMuY2FsY1dpZHRoKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRSZXNwb25zZSA9IChldikgPT4ge1xyXG4gICAgc3dpdGNoIChldi5ldmVudHR5cGUpIHtcclxuICAgICAgY2FzZSBFdmVudFR5cGUuQ0xJQ0s6XHJcbiAgICAgICAgLy8gdGhpcy5zZXRSZXN1bHQoZXYuZGF0YSk7XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSBldi5kYXRhO1xyXG4gICAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuID0gIXRoaXMuaXNQYW5lbE9wZW47XHJcbiAgICAgICAgYnJlYWs7XHJcblxyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlbiA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmlzUGFuZWxPcGVuID0gIXRoaXMuaXNQYW5lbE9wZW47XHJcbiAgICAgIHRoaXMuY2FsY0dyaWRXaWR0aCgpO1xyXG4gICAgfSwgMCk7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLlBBTkVMT1BFTik7XHJcbiAgfVxyXG5cclxuICBvcGVuUGFuZWxMaXN0ID0gKGV2ZW50KSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5zZWFyY2hJbnB1dDIub3BlblBhbmVsKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIGNhbGNXaWR0aCA9ICgpID0+IHtcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcmFkaXhcclxuICAgIGlmICh0aGlzLmxvb2t1cGZvcm1maWVsZCAmJiB0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50ICYmIHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGgpIHtcclxuICAgICAgdGhpcy5jaGlwd2lkdGggPSAodGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aCAtIDQyKTtcclxuICAgIH1cclxuICAgIC8vIGNvbnNvbGUubG9nKHRoaXMubXlEaXYubmF0aXZlRWxlbWVudC5pbm5lckhUTUwpO1xyXG4gIH1cclxuXHJcbiAgY2hpcG1vdXNlRW50ZXIgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnJlbW92YWJsZSA9IHRydWU7XHJcbiAgfVxyXG5cclxuICBjaGlwbW91c2VMZWF2ZSA9ICgpID0+IHtcclxuICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgdGhpcy5yZXN1bHQucHVzaCh2YWx1ZS50cmltKCkpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlKGNvZGU6IGFueSk6IHZvaWQge1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuTVVMVEk6XHJcbiAgICAgICAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKGNvZGUpO1xyXG4gICAgICAgIGlmIChpbmRleCA+PSAwKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdC5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0ge307XHJcbiAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5SRU1PVkUpO1xyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMucmVzdWx0ID0gKGV2ZW50Lm9wdGlvbi52YWx1ZSBhcyBUKTtcclxuICAgIHRoaXMuc2VhcmNoSW5wdXQubmF0aXZlRWxlbWVudC52YWx1ZSA9ICcnO1xyXG4gICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSB0cnVlO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgcGFuZWxPcGVuKCk6IHZvaWQge1xyXG4gICAgLy8vLyB0aGlzLmlzUGFuZWxPcGVuID0gdHJ1ZTtcclxuICAgIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIHBhbmVsQ2xvc2UoKTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIGxvb2t1cERpc3BsYXlGbiA9IChpdGVtOiBUKSA9PiB7XHJcbiAgICBpZiAodGhpcy5kaXNwbGF5Rm4pIHtcclxuICAgICAgdGhpcy5kaXNwbGF5VmFsdWUgPSB0aGlzLmRpc3BsYXlGbihpdGVtKTtcclxuICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheVZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcm93U2VsZWN0aW9uID0gKCkgPT4ge1xyXG4gICAgY29uc3Qgc2VsZWN0ZWRSb3dzID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93cy50b0pTKCk7XHJcbiAgICB0aGlzLnJlc3VsdCA9IHNlbGVjdGVkUm93cztcclxuICAgIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICB9XHJcblxyXG4gIGNhbGNHcmlkV2lkdGggPSAoKSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZFRlbXBsYXRlMSAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudCAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSB7XHJcbiAgICAgICAgdGhpcy5jYWxjUmlnaHQgPSAod2luZG93LmlubmVyV2lkdGggLSB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSA8IDg1MCA/XHJcbiAgICAgICAgICAwIDogdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdDtcclxuICAgICAgfVxyXG4gICAgICBpZiAodGhpcy5ncmlkVGVtcGxhdGUxICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50ICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkge1xyXG4gICAgICAgIHRoaXMuY2FsY0JvdHRvbSA9ICh3aW5kb3cuaW5uZXJIZWlnaHQpIC0gKHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkgPCAyNTAgP1xyXG4gICAgICAgICAgJzE1MHB4JyA6IHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCArICdweCc7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgX2ZpbHRlcih2YWw6IHN0cmluZyk6IE9ic2VydmFibGU8VFtdPiB7XHJcbiAgICByZXR1cm4gdGhpcy5sb29rdXBTZXJ2aWNlLmdldERhdGEodGhpcy5jb2RlUmVxdWVzdClcclxuICAgICAgLnBpcGUoXHJcbiAgICAgICAgbWFwKHJlc3BvbnNlID0+IHJlc3BvbnNlLmxpc3QuZmlsdGVyKG9wdGlvbiA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gdGhpcy5kaXNwbGF5Rm4ob3B0aW9uKTtcclxuICAgICAgICB9KSlcclxuICAgICAgKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0UmVzdWx0KHZhbCkge1xyXG4gICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkpIHtcclxuICAgICAgaWYgKCF0aGlzLnJlc3VsdFZhbHVlKSB7XHJcbiAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IFtdO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5zZXRTZWxlY3Rpb25SZXN1bHQpIHtcclxuICAgICAgbGV0IHVwZGF0ZWRFbGVtZW50OiBBcnJheTxhbnk+IHwge30gPSB0aGlzLnNldFNlbGVjdGlvblJlc3VsdCh2YWwpO1xyXG4gICAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSkge1xyXG4gICAgICAgIGlmICh1cGRhdGVkRWxlbWVudCAhPSBudWxsICYmIEFycmF5LmlzQXJyYXkodXBkYXRlZEVsZW1lbnQpKSB7XHJcbiAgICAgICAgICB1cGRhdGVkRWxlbWVudC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2goZWxlbWVudCk7XHJcbiAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKGVsZW1lbnQpO1xyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB1cGRhdGVkRWxlbWVudDtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICAgIGlmICh2YWwgJiYgdmFsLmNvbnN0cnVjdG9yID09PSBBcnJheSkge1xyXG4gICAgICAgICAgICB2YWwuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+ICh4LmlkID09PSBlbGVtZW50LmlkKSk7XHJcbiAgICAgICAgICAgICAgaWYgKCFmaWx0ZXJlZFZhbHVlIHx8IGZpbHRlcmVkVmFsdWUubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2goZWxlbWVudCk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbihlbGVtZW50KTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiB4LmlkID09PSB2YWwuaWQpO1xyXG4gICAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUpIHtcclxuICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2godmFsKTtcclxuICAgICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih2YWwpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHZhbCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjb25maWd1cmVGaWx0ZXJlZE9wdGlvbnMoKSB7XHJcblxyXG4gICAgaWYgKHRoaXMubW9kZSA9PT0gTW9kZS5TRUxFQ1QpIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLl9maWx0ZXIoJycpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLmxvb2t1cEN0cmwudmFsdWVDaGFuZ2VzLnBpcGUoXHJcbiAgICAgICAgZGVib3VuY2VUaW1lKDQwMCksXHJcbiAgICAgICAgZGlzdGluY3RVbnRpbENoYW5nZWQoKSxcclxuICAgICAgICBzd2l0Y2hNYXAoKHZhbHVlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gdGhpcy5fZmlsdGVyKHZhbHVlIHx8ICcnKTtcclxuICAgICAgICB9KSxcclxuICAgICAgICBmaW5hbGl6ZSgoKSA9PiB7IHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uT05SRUFEWSk7IH0pXHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=