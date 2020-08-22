/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/baselookup/baselookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ElementRef, ViewChild, Input, Output, EventEmitter, ViewEncapsulation, ContentChild, TemplateRef } from '@angular/core';
import { FormControl } from '@angular/forms';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { MatAutocomplete, MatAutocompleteTrigger } from '@angular/material/autocomplete';
import { of } from 'rxjs';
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
        this.enableQuickLookup = true;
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
        debugger;
        /** @type {?} */
        let selectedOption = [];
        this.lookupType === ELookupType.MULTI ? selectedOption.push(event.option.value) : selectedOption = event.option.value;
        this.result = ((/** @type {?} */ (selectedOption)));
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
        // Add Querystring parms for Auto-complete
        if (!this.enableQuickLookup)
            return of(undefined)
                .pipe(finalize((/**
             * @return {?}
             */
            () => { })));
        /** @type {?} */
        let request = undefined;
        if (this.quickLookupRequest)
            request = Object.assign({}, this.quickLookupRequest);
        else
            request = Object.assign({}, this.codeRequest);
        if (val) {
            request.params = (!request.params) ? new HttpParams().set("LookupString", val) : request.params.append("LookupString", val);
        }
        this.lookupEvent.emit(EAction.AUTOCOMPLETEINIT);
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
                if (value !== null) {
                    return this._filter(value || '');
                }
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
                template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field class=\"example-chip-list\" #lookupformfield [class.disabled]=\"disabled\">\r\n    <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n        <div id=\"multichips\">\r\n            <mat-chip-list id=\"multichips\" #chipList aria-label=\"\">\r\n                <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\" style=\"margin-bottom: 2%;\">\r\n                    {{lookupDisplayFn(item)}}\r\n                    <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n                </mat-chip>\r\n            </mat-chip-list>\r\n        </div>\r\n    </ng-container>\r\n    <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n        <mat-chip-list #chipList aria-label=\"\">\r\n            <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\" [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter() \" (mouseleave)=\"chipmouseLeave()\">\r\n                {{lookupDisplayFn(result)}}\r\n                <mat-icon matChipRemove class=\"\" *ngIf=\"removable\" [style.float]=\"'right'\">cancel</mat-icon>\r\n            </mat-chip>\r\n            <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n            </ng-container>\r\n        </mat-chip-list>\r\n    </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n    </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n        <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n        </ng-container>\r\n    </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n    <ng-container [ngSwitch]=\"mode\">\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n            <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n            </ng-container>\r\n        </ng-container>\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n            <input [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n            <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n            <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\">\r\n                <div class=\"mat-select-arrow\"></div>\r\n            </div>\r\n            <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n                <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n                    {{lookupDisplayFn(code)}}\r\n                </mat-option>\r\n            </mat-autocomplete>\r\n        </ng-container>\r\n    </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n    <input [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" />\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"right: 0; float: right;\r\n  position: absolute;\">\r\n        <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n        <div class=\"mat-select-arrow\"></div>\r\n    </div>\r\n    <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{code['desc']}}\r\n        </mat-option>\r\n    </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n    <ng-container [ngSwitch]=\"mode\">\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n            <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n            </ng-container>\r\n        </ng-container>\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n            <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n                <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n\r\n                <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"right: 0;\r\n        width: 9%;\r\n        right: 0;\r\n        float: right;\r\n        position: absolute;\r\n        bottom: 5%;\">\r\n                    <div class=\"mat-select-arrow\"></div>\r\n                </div>\r\n                <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n                    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n                        {{lookupDisplayFn(code)}}\r\n                    </mat-option>\r\n                </mat-autocomplete>\r\n            </div>\r\n        </ng-container>\r\n    </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n    <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n        <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n        <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n        <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\">\r\n            <div class=\"mat-select-arrow\"></div>\r\n        </div>\r\n    </div>\r\n    <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{lookupDisplayFn(code)}}\r\n        </mat-option>\r\n    </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n    <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\" [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n        <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n            <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n        </div>\r\n    </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n    <div style=\"padding: 15px;height:100vh;\">\r\n        <div class=\"mb-2 mt-2 btnhieght\" *ngIf=\"defaulttoolbar\">\r\n            <assureclaims-common-button iconname=\"done\" (onclick)=\"rowSelection()\"></assureclaims-common-button>\r\n        </div>\r\n        <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n        <assureclaims-common-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\" [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\" [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n            [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"true\" [serversidesort]=\"true\">\r\n        </assureclaims-common-grid>\r\n    </div>\r\n</ng-template>\r\n<assureclaims-common-dialog #activationdialog *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\" isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n    <div class=\"modal-content\" style=\"position: inherit;\">\r\n        <div class=\"modal-header\">\r\n            <assureclaims-common-label [text]=\"label\"></assureclaims-common-label>\r\n        </div>\r\n    </div>\r\n    <div class=\"modal-body\">\r\n        <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n    </div>\r\n</assureclaims-common-dialog>",
                encapsulation: ViewEncapsulation.None,
                styles: [".example-chip-list{width:100%}.btnhieght{height:50px}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#d2d6dc}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}assureclaims-common-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.mat-select-arrow{width:0;height:0;border-left:7px solid transparent!important;border-right:7px solid transparent!important;border-top:7px solid!important;margin:0 4px}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.dialog{position:fixed;z-index:3300;right:0;bottom:0;top:54px!important;left:0}.outermodalpadding{padding:15px}"]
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
    lookupGridEvent: [{ type: Input, args: ['lookupGridEvent',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    enableQuickLookup: [{ type: Input, args: ['enablequicklookup',] }],
    quickLookupRequest: [{ type: Input, args: ['quicklookuprequest',] }],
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
    BaselookupComponent.prototype.lookupGridEvent;
    /** @type {?} */
    BaselookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    BaselookupComponent.prototype.enableQuickLookup;
    /** @type {?} */
    BaselookupComponent.prototype.quickLookupRequest;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQ0wsU0FBUyxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFDdkQsWUFBWSxFQUFpQixpQkFBaUIsRUFBRSxZQUFZLEVBQUUsV0FBVyxFQUMxRSxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUssTUFBTSx1QkFBdUIsQ0FBQztBQUN4RCxPQUFPLEVBQWdDLGVBQWUsRUFBRSxzQkFBc0IsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRXZILE9BQU8sRUFBYyxFQUFFLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdEMsT0FBTyxFQUFFLEdBQUcsRUFBYSxZQUFZLEVBQUUsb0JBQW9CLEVBQUUsU0FBUyxFQUFzQixRQUFRLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3SCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFDeEUsT0FBTyxFQUFFLFNBQVMsRUFBRSxnQkFBZ0IsRUFBa0IsTUFBTSxpQ0FBaUMsQ0FBQztBQUU5RixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUM1RSxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDdEQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSxPQUFPLElBQUksTUFBTSxFQUFFLE9BQU8sRUFBRSxNQUFNLDZDQUE2QyxDQUFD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QUEwRDs7SUFHMUQsMkNBQzRFOztJQUU1RSwwQ0FBMkU7O0lBYzNFLDBDQUFZOztJQUNaLDBDQUE2Qjs7SUFFN0IsZ0RBQTBEOztJQUMxRCxzQ0FBZTs7SUFDZix5Q0FBa0I7O0lBQ2xCLHdDQUFpQjs7SUFDakIsaURBQThDOztJQUM5Qyx5Q0FBK0I7O0lBQy9CLDhDQUFpQzs7SUFDakMsK0NBQStCOztJQUMvQiwrQ0FBd0I7O0lBQ3hCLHdDQUFnQjs7SUFDaEIsMkNBQWtCOztJQUNsQiw4Q0FBd0I7O0lBQ3hCLHFEQUEwQzs7SUFDMUMsNkNBQTBCOztJQUMxQix3Q0FBc0I7O0lBQ3RCLHlDQUF1Qjs7SUFDdkIsdUNBQWdCOztJQU1oQiwwQ0FDOEI7O0lBZ0M5QixnREFRQzs7SUFFRCwyQ0FZQzs7SUFFRCxtQ0FPQzs7SUFFRCw0Q0FJQzs7SUFFRCx3Q0FNQzs7SUFFRCw2Q0FFQzs7SUFFRCw2Q0FFQzs7SUFzREQsOENBS0M7O0lBRUQsMkNBV0M7O0lBRUQsNENBWUM7Ozs7O0lBaExXLDRDQUFvQzs7Ozs7SUFBRSxpREFBa0M7Ozs7O0lBQUUsMENBQWdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQnV0dG9uQ29tcG9uZW50IH0gZnJvbSAnLi8uLi8uLi9idXR0b24vYnV0dG9uLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsIEFmdGVyVmlld0luaXQsIFZpZXdFbmNhcHN1bGF0aW9uLCBDb250ZW50Q2hpbGQsIFRlbXBsYXRlUmVmXHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDT01NQSwgRU5URVIsIFQgfSBmcm9tICdAYW5ndWxhci9jZGsva2V5Y29kZXMnO1xyXG5pbXBvcnQgeyBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50LCBNYXRBdXRvY29tcGxldGUsIE1hdEF1dG9jb21wbGV0ZVRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9hdXRvY29tcGxldGUnO1xyXG5pbXBvcnQgeyBNYXRDaGlwSW5wdXRFdmVudCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2NoaXBzJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSwgb2YgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGgsIGRlYm91bmNlVGltZSwgZGlzdGluY3RVbnRpbENoYW5nZWQsIHN3aXRjaE1hcCwgZmlsdGVyLCBjYXRjaEVycm9yLCBmaW5hbGl6ZSB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9va3VwU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSwgUm93U2VsZWN0aW9uVHlwZSwgSUV2ZW50UmVzcG9uc2UgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLi8uLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgR3JpZFNlcnZpY2UgfSBmcm9tICcuLi8uLi8uLi9zZXJ2aWNlcy9ncmlkL2dyaWQuc2VydmljZSc7XHJcbmltcG9ydCB7IEVBY3Rpb24gYXMgQWN0aW9uLCBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEdyaWRDb21wb25lbnQgfSBmcm9tICcuLi8uLi9ncmlkL2dyaWQuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQWN0aW9uIGFzIEdyaWRBY3Rpb24gfSBmcm9tICcuLi8uLi9ncmlkL2dyaWRhY3Rpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLWJhc2Vsb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9iYXNlbG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9iYXNlbG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgZW5jYXBzdWxhdGlvbjogVmlld0VuY2Fwc3VsYXRpb24uTm9uZVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQmFzZWxvb2t1cENvbXBvbmVudDxUPiBpbXBsZW1lbnRzIE9uSW5pdCwgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoSW5wdXQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXQ6IEVsZW1lbnRSZWY8SFRNTElucHV0RWxlbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoSW5wdXQnLCB7IHJlYWQ6IE1hdEF1dG9jb21wbGV0ZVRyaWdnZXIsIHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXRBdXRvVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdpbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBzZWFyY2hJbnB1dDI6IE1hdEF1dG9jb21wbGV0ZVRyaWdnZXI7XHJcbiAgQFZpZXdDaGlsZCgnYXV0bycsIHsgc3RhdGljOiBmYWxzZSB9KSBtYXRBdXRvY29tcGxldGU6IE1hdEF1dG9jb21wbGV0ZTtcclxuICBAVmlld0NoaWxkKCdsb29rdXBmb3JtZmllbGQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgbG9va3VwZm9ybWZpZWxkOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2dyaWRUZW1wbGF0ZTEnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZ3JpZFRlbXBsYXRlMTogRWxlbWVudFJlZjtcclxuICAvL0BWaWV3Q2hpbGQoJ2xvb2t1cEdyaWQnLCB7IHN0YXRpYzogZmFsc2UgfSkgbG9va3VwR3JpZDogR3JpZENvbXBvbmVudDtcclxuXHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuU0VMRUNUO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ3NvdXJjZXJlcXVlc3QnKSBjb2RlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNvZGVHcmlkU3RhdGVSZXE6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGVmYXVsdHRvb2xiYXInKSBkZWZhdWx0dG9vbGJhcjogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdjdXN0b210b29sYmFyJykgY3VzdG9tdG9vbGJhcjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY3VzdG9tcGFuZWwnKSBjdXN0b21QYW5lbCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnb3ZlcnJpZGVtb2RhbCcpIG92ZXJyaWRlTW9kYWwgPSBmYWxzZTtcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnZGlzcGxheWZuJykgZGlzcGxheUZuOiAoaW5wdXQ6IGFueSkgPT4gJyc7XHJcbiAgQElucHV0KCkgbm9kZSA9ICcnO1xyXG4gIEBJbnB1dCgnc2V0U2VsZWN0aW9uUmVzdWx0Jykgc2V0U2VsZWN0aW9uUmVzdWx0OiAoaW5wdXQ6IGFueSwgcmVzdWx0OiBhbnkpID0+IFt7fV07XHJcbiAgQElucHV0KCdsb29rdXBHcmlkRXZlbnQnKSBsb29rdXBHcmlkRXZlbnQ6IChpbnB1dDogYW55KSA9PiBib29sZWFuO1xyXG4gIEBJbnB1dCgnZ3JpZHN0YXRlcmVxdWVzdCcpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZW5hYmxlcXVpY2tsb29rdXAnKSBlbmFibGVRdWlja0xvb2t1cDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdxdWlja2xvb2t1cHJlcXVlc3QnKSBxdWlja0xvb2t1cFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG5cclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PiA9IG5ldyBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PigpO1xyXG5cclxuICBAT3V0cHV0KCkgbG9va3VwRXZlbnQ6IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIHRoaXMuc2V0UmVzdWx0KHZhbCk7XHJcbiAgICB0aGlzLnJlc3VsdENoYW5nZS5lbWl0KHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIEBJbnB1dCgpIGlzUGFuZWxPcGVuID0gZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKSBpc1BhbmVsT3BlbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICB2aXNpYmxlID0gdHJ1ZTtcclxuICBzZWxlY3RhYmxlID0gdHJ1ZTtcclxuICByZW1vdmFibGUgPSB0cnVlO1xyXG4gIHNlcGFyYXRvcktleXNDb2RlczogbnVtYmVyW10gPSBbRU5URVIsIENPTU1BXTtcclxuICBsb29rdXBDdHJsID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgZmlsdGVyZWRPcHRpb25zOiBPYnNlcnZhYmxlPFRbXT47XHJcbiAgbG9va3VwVHlwZVZhbHVlcyA9IEVMb29rdXBUeXBlO1xyXG4gIGxvb2t1cE1vZGVWYWx1ZXMgPSBNb2RlO1xyXG4gIGNoaXB3aWR0aCA9IDMzMjtcclxuICBkaXNwbGF5VmFsdWUgPSAnJztcclxuICBoaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICBSb3dTZWxlY3Rpb25UeXBlVmFsdWVzID0gUm93U2VsZWN0aW9uVHlwZTtcclxuICBncmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGNhbGNSaWdodCA9IHVuZGVmaW5lZDtcclxuICBjYWxjQm90dG9tID0gdW5kZWZpbmVkO1xyXG4gIHNob3dHcmlkID0gdHJ1ZTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBsb29rdXBTZXJ2aWNlOiBMb29rdXBTZXJ2aWNlLCBwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogSGVscGVyLCBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSkge1xyXG4gICAgY29uc29sZS5sb2coJ3RoaXMudHlwZScsIHRoaXMubG9va3VwVHlwZSk7XHJcbiAgfVxyXG5cclxuICBAQ29udGVudENoaWxkKFRlbXBsYXRlUmVmLCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHRlbXBsYXRlUmVmOiBUZW1wbGF0ZVJlZjxhbnk+O1xyXG5cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuU0lOR0xFKSB7XHJcbiAgICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNvbmZpZ3VyZUZpbHRlcmVkT3B0aW9ucygpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5PTkxPQUQpO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gdGhpcy5sb29rdXBUeXBlVmFsdWVzLlNJTkdMRSkge1xyXG4gICAgICB0aGlzLmNhbGNXaWR0aCgpO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlcikge1xyXG4gICAgICB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIucGFuZWxDbG9zaW5nQWN0aW9ucy5zdWJzY3JpYmUoXHJcbiAgICAgICAgKHJlc3VsdCkgPT4ge1xyXG4gICAgICAgICAgbGV0IHNlbGVjdGVkT3B0aW9uID0gdW5kZWZpbmVkO1xyXG4gICAgICAgICAgaWYgKHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5hY3RpdmVPcHRpb24gJiYgdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmF1dG9jb21wbGV0ZSkge1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbiA9IHt9O1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbi5vcHRpb24gPSB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYWN0aXZlT3B0aW9uO1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbi5zb3VyY2UgPSB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYXV0b2NvbXBsZXRlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKHNlbGVjdGVkT3B0aW9uKSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWQoc2VsZWN0ZWRPcHRpb24pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KSA9PiB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBHcmlkRXZlbnQpIHtcclxuICAgICAgaWYgKHRoaXMubG9va3VwR3JpZEV2ZW50KGV2KSA9PSB0cnVlKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkUmVzcG9uc2UoZXYpO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmdyaWRSZXNwb25zZShldik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkUmVzcG9uc2UgPSAoZXYpID0+IHtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIC8vIHRoaXMuc2V0UmVzdWx0KGV2LmRhdGEpO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0gZXYuZGF0YTtcclxuICAgICAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9ICF0aGlzLmlzUGFuZWxPcGVuO1xyXG4gICAgICAgIGJyZWFrO1xyXG5cclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW4gPSAoZXZlbnQpID0+IHtcclxuICAgIHRoaXMuaGlkZVRlbXBsYXRlQm94ID0gZmFsc2U7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9ICF0aGlzLmlzUGFuZWxPcGVuO1xyXG4gICAgICB0aGlzLmNhbGNHcmlkV2lkdGgoKTtcclxuICAgIH0sIDApO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5QQU5FTE9QRU4pO1xyXG4gIH1cclxuXHJcbiAgb3BlblBhbmVsTGlzdCA9IChldmVudCkgPT4ge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuc2VhcmNoSW5wdXQyLm9wZW5QYW5lbCgpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBjYWxjV2lkdGggPSAoKSA9PiB7XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHJhZGl4XHJcbiAgICBpZiAodGhpcy5sb29rdXBmb3JtZmllbGQgJiYgdGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudCAmJiB0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoKSB7XHJcbiAgICAgIHRoaXMuY2hpcHdpZHRoID0gKHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGggLSA0Mik7XHJcbiAgICB9XHJcbiAgICAvLyBjb25zb2xlLmxvZyh0aGlzLm15RGl2Lm5hdGl2ZUVsZW1lbnQuaW5uZXJIVE1MKTtcclxuICB9XHJcblxyXG4gIGNoaXBtb3VzZUVudGVyID0gKCkgPT4ge1xyXG4gICAgdGhpcy5yZW1vdmFibGUgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgY2hpcG1vdXNlTGVhdmUgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnJlbW92YWJsZSA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgYWRkKGV2ZW50OiBNYXRDaGlwSW5wdXRFdmVudCk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXQgPSBldmVudC5pbnB1dDtcclxuICAgIGNvbnN0IHZhbHVlID0gZXZlbnQudmFsdWU7XHJcblxyXG4gICAgaWYgKCh2YWx1ZSB8fCAnJykudHJpbSgpKSB7XHJcbiAgICAgIHRoaXMucmVzdWx0LnB1c2godmFsdWUudHJpbSgpKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoaW5wdXQpIHtcclxuICAgICAgaW5wdXQudmFsdWUgPSAnJztcclxuICAgIH1cclxuICAgIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICB9XHJcblxyXG4gIHJlbW92ZShjb2RlOiBhbnkpOiB2b2lkIHtcclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgdGhpcy5sb29rdXBUeXBlVmFsdWVzLk1VTFRJOlxyXG4gICAgICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHQuaW5kZXhPZihjb2RlKTtcclxuICAgICAgICBpZiAoaW5kZXggPj0gMCkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICAgICAgICB0aGlzLnJlc3VsdCA9IHt9O1xyXG4gICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHRoaXMucmVzdWx0KTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uUkVNT1ZFKTtcclxuICB9XHJcblxyXG4gIHNlbGVjdGVkKGV2ZW50OiBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50KTogdm9pZCB7XHJcbiAgICBkZWJ1Z2dlcjtcclxuICAgIGxldCBzZWxlY3RlZE9wdGlvbjogQXJyYXk8VD4gfCBUID0gW107XHJcbiAgICB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gc2VsZWN0ZWRPcHRpb24ucHVzaChldmVudC5vcHRpb24udmFsdWUpIDogc2VsZWN0ZWRPcHRpb24gPSBldmVudC5vcHRpb24udmFsdWU7XHJcbiAgICB0aGlzLnJlc3VsdCA9IChzZWxlY3RlZE9wdGlvbiBhcyBUKTtcclxuICAgIHRoaXMuc2VhcmNoSW5wdXQubmF0aXZlRWxlbWVudC52YWx1ZSA9ICcnO1xyXG4gICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSB0cnVlO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgcGFuZWxPcGVuKCk6IHZvaWQge1xyXG4gICAgLy8vLyB0aGlzLmlzUGFuZWxPcGVuID0gdHJ1ZTtcclxuICAgIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIHBhbmVsQ2xvc2UoKTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIGxvb2t1cERpc3BsYXlGbiA9IChpdGVtOiBUKSA9PiB7XHJcbiAgICBpZiAodGhpcy5kaXNwbGF5Rm4pIHtcclxuICAgICAgdGhpcy5kaXNwbGF5VmFsdWUgPSB0aGlzLmRpc3BsYXlGbihpdGVtKTtcclxuICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheVZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcm93U2VsZWN0aW9uID0gKCkgPT4ge1xyXG4gICAgY29uc3Qgc2VsZWN0ZWRSb3dzID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93cy50b0pTKCk7XHJcbiAgICBpZiAoc2VsZWN0ZWRSb3dzID09IG51bGwgfHwgc2VsZWN0ZWRSb3dzLmxlbmd0aCA8PSAwKSB7XHJcbiAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uTk9TRUxFQ1RFRFJPVyk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5yZXN1bHQgPSBzZWxlY3RlZFJvd3M7XHJcbiAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gICAgICB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5jbGVhckdyaWRTZWxlY3RlZFJvdygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2FsY0dyaWRXaWR0aCA9ICgpID0+IHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICBpZiAodGhpcy5ncmlkVGVtcGxhdGUxICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50ICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldExlZnQpIHtcclxuICAgICAgICB0aGlzLmNhbGNSaWdodCA9ICh3aW5kb3cuaW5uZXJXaWR0aCAtIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldExlZnQpIDwgODUwID9cclxuICAgICAgICAgIDAgOiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0O1xyXG4gICAgICB9XHJcbiAgICAgIGlmICh0aGlzLmdyaWRUZW1wbGF0ZTEgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0VG9wKSB7XHJcbiAgICAgICAgdGhpcy5jYWxjQm90dG9tID0gKHdpbmRvdy5pbm5lckhlaWdodCkgLSAodGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0VG9wKSA8IDI1MCA/XHJcbiAgICAgICAgICAnMTUwcHgnIDogdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0VG9wICsgJ3B4JztcclxuICAgICAgfVxyXG5cclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBfZmlsdGVyKHZhbDogc3RyaW5nKTogT2JzZXJ2YWJsZTxUW10+IHtcclxuXHJcbiAgICAvLyBBZGQgUXVlcnlzdHJpbmcgcGFybXMgZm9yIEF1dG8tY29tcGxldGVcclxuICAgIGlmICghdGhpcy5lbmFibGVRdWlja0xvb2t1cClcclxuICAgICAgcmV0dXJuIG9mKHVuZGVmaW5lZClcclxuICAgICAgICAucGlwZShmaW5hbGl6ZSgoKSA9PiB7IH0pKTtcclxuICAgIGxldCByZXF1ZXN0ID0gdW5kZWZpbmVkO1xyXG4gICAgaWYgKHRoaXMucXVpY2tMb29rdXBSZXF1ZXN0KVxyXG4gICAgICByZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy5xdWlja0xvb2t1cFJlcXVlc3QpO1xyXG4gICAgZWxzZVxyXG4gICAgICByZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy5jb2RlUmVxdWVzdCk7XHJcbiAgICBpZiAodmFsKSB7XHJcbiAgICAgIHJlcXVlc3QucGFyYW1zID0gKCFyZXF1ZXN0LnBhcmFtcykgPyBuZXcgSHR0cFBhcmFtcygpLnNldChcIkxvb2t1cFN0cmluZ1wiLCB2YWwpIDogcmVxdWVzdC5wYXJhbXMuYXBwZW5kKFwiTG9va3VwU3RyaW5nXCIsIHZhbCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoRUFjdGlvbi5BVVRPQ09NUExFVEVJTklUKTtcclxuICAgIHJldHVybiB0aGlzLmxvb2t1cFNlcnZpY2UuZ2V0RGF0YShyZXF1ZXN0KVxyXG4gICAgICAucGlwZShcclxuICAgICAgICBtYXAocmVzcG9uc2UgPT4gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMubm9kZV0uZmlsdGVyKG9wdGlvbiA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gdGhpcy5kaXNwbGF5Rm4ob3B0aW9uKTtcclxuICAgICAgICB9KSlcclxuICAgICAgKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0UmVzdWx0KHZhbCkge1xyXG4gICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkpIHtcclxuICAgICAgaWYgKCF0aGlzLnJlc3VsdFZhbHVlKSB7XHJcbiAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IFtdO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5zZXRTZWxlY3Rpb25SZXN1bHQpIHtcclxuICAgICAgbGV0IHVwZGF0ZWRFbGVtZW50OiBBcnJheTxhbnk+IHwge30gPSB0aGlzLnNldFNlbGVjdGlvblJlc3VsdCh2YWwsIHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gICAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSkge1xyXG4gICAgICAgIGlmICh1cGRhdGVkRWxlbWVudCAhPSBudWxsICYmIEFycmF5LmlzQXJyYXkodXBkYXRlZEVsZW1lbnQpKSB7XHJcbiAgICAgICAgICB1cGRhdGVkRWxlbWVudC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2goZWxlbWVudCk7XHJcbiAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKGVsZW1lbnQpO1xyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB1cGRhdGVkRWxlbWVudDtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgICAgY2FzZSBFTG9va3VwVHlwZS5NVUxUSTpcclxuICAgICAgICAgIGlmICh2YWwgJiYgdmFsLmNvbnN0cnVjdG9yID09PSBBcnJheSkge1xyXG4gICAgICAgICAgICB2YWwuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+ICh4LmlkID09PSBlbGVtZW50LmlkKSk7XHJcbiAgICAgICAgICAgICAgaWYgKCFmaWx0ZXJlZFZhbHVlIHx8IGZpbHRlcmVkVmFsdWUubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2goZWxlbWVudCk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbihlbGVtZW50KTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiB4LmlkID09PSB2YWwuaWQpO1xyXG4gICAgICAgICAgICBpZiAoKCFmaWx0ZXJlZFZhbHVlKSB8fCAoZmlsdGVyZWRWYWx1ZSAmJiBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA8PSAwKSkge1xyXG4gICAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaCh2YWwpO1xyXG4gICAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHZhbCk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odmFsKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNvbmZpZ3VyZUZpbHRlcmVkT3B0aW9ucygpIHtcclxuXHJcbiAgICBpZiAodGhpcy5tb2RlID09PSBNb2RlLlNFTEVDVCkge1xyXG4gICAgICB0aGlzLmZpbHRlcmVkT3B0aW9ucyA9IHRoaXMuX2ZpbHRlcignJyk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmZpbHRlcmVkT3B0aW9ucyA9IHRoaXMubG9va3VwQ3RybC52YWx1ZUNoYW5nZXMucGlwZShcclxuICAgICAgICBkZWJvdW5jZVRpbWUoNDAwKSxcclxuICAgICAgICBkaXN0aW5jdFVudGlsQ2hhbmdlZCgpLFxyXG4gICAgICAgIHN3aXRjaE1hcCgodmFsdWUpID0+IHtcclxuICAgICAgICAgIGlmICh2YWx1ZSAhPT0gbnVsbCkge1xyXG4gICAgICAgICAgICByZXR1cm4gdGhpcy5fZmlsdGVyKHZhbHVlIHx8ICcnKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9KSxcclxuICAgICAgICBmaW5hbGl6ZSgoKSA9PiB7IHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uT05SRUFEWSk7IH0pXHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=