/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/baselookup/baselookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ElementRef, ViewChild, Input, Output, EventEmitter, ViewEncapsulation, ContentChild, TemplateRef } from '@angular/core';
import { FormControl } from '@angular/forms';
import { COMMA, ENTER, T } from '@angular/cdk/keycodes';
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
                    this.setResult(ev.data);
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
                this.result = typeof (T);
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
            updatedElement.forEach((/**
             * @param {?} element
             * @return {?}
             */
            element => {
                this.resultValue.push(element);
                this.lookupDisplayFn(element);
            }));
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
                template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field class=\"example-chip-list\" #lookupformfield style>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list id=\"multichips\" #chipList aria-label=\"\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n          (removed)=\"remove(item)\" style=\"margin-bottom: 2%;\">\r\n          {{lookupDisplayFn(item)}}\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list #chipList aria-label=\"\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter() \" (mouseleave)=\"chipmouseLeave()\">\r\n        {{lookupDisplayFn(result)}}\r\n        <mat-icon matChipRemove class=\"\" *ngIf=\"removable\" [style.float]=\"'right'\">cancel</mat-icon>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input matInput *ngIf=\"displayValue ===''\" focus=\"true\" placeholder=\"Search....\" #searchInput\r\n        [formControl]=\"lookupCtrl\" class=\"mat-input-element\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" (click)=\"open($event)\" style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\">\r\n        <div class=\"mat-select-arrow\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{code['desc']}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input matInput *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\"\r\n    #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" (click)=\"openPanelList($event)\" style=\"right: 0; float: right;\r\n  position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n        <input matInput focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\"\r\n          #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n\r\n        <div class=\"mat-select-arrow-wrapper\" (click)=\"open($event)\" style=\"right: 0; width:4%; right: 0;float: right;\r\n        position: absolute; bottom: 10%;\">\r\n          <div class=\"mat-select-arrow\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{lookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input matInput focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\"\r\n      #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" (click)=\"openPanelList($event)\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\">\r\n      <div class=\"mat-select-arrow\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{lookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div style=\"padding: 15px;\">\r\n    <div class=\"lookupIcon\" style=\"padding: 0px 0px 10px 0px;\">\r\n      <span>\r\n        <assureclaims-common-button iconname=\"done\" (onclick)=\"rowSelection()\"></assureclaims-common-button>\r\n      </span>\r\n      <span class=\"closeIcon\" style=\"float: right;\" *ngIf=\"gridclose\">\r\n        <a target=\"_self\" (click)=\"isPanelOpen = !isPanelOpen\">\r\n          <svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\" xmlns=\"http://www.w3.org/2000/svg\">\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\">\r\n            </path>\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n          </svg>\r\n        </a>\r\n      </span>\r\n    </div>\r\n    <assureclaims-common-grid [gridid]=\"id\" [paging]=\"true\" [width]=\"gridwidth\" [resource]=\"resourceRequest\"\r\n      (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"true\">\r\n    </assureclaims-common-grid>\r\n  </div>\r\n</ng-template>\r\n\r\n\r\n<dxc-dialog *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div style=\"    color: #ffffff;\r\n  background-color: #175782 !important;\r\n  border-color: #175782 !important;\r\n  display: flex;\r\n  padding: 0% 1.2% 0% 1.2% !important;\">\r\n    <h4 class=\"modal-title\">{{label}}</h4>\r\n  </div>\r\n  <div>\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-dialog>\r\n",
                encapsulation: ViewEncapsulation.None,
                styles: [".example-chip-list{width:100%}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#d2d6dc}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-12px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}assureclaims-common-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQ0wsU0FBUyxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFDdkQsWUFBWSxFQUFpQixpQkFBaUIsRUFBRSxZQUFZLEVBQUUsV0FBVyxFQUMxRSxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUUsQ0FBQyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDeEQsT0FBTyxFQUFnQyxlQUFlLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUd2SCxPQUFPLEVBQUUsR0FBRyxFQUFhLFlBQVksRUFBRSxvQkFBb0IsRUFBRSxTQUFTLEVBQXNCLFFBQVEsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdILE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsU0FBUyxFQUFFLGdCQUFnQixFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFFOUUsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDNUUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxxQ0FBcUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsT0FBTyxJQUFJLE1BQU0sRUFBVyxNQUFNLDZDQUE2QyxDQUFDOzs7O0FBUXpGLE1BQU0sT0FBTyxtQkFBbUI7Ozs7OztJQWdFOUIsWUFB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O0lBbkUzQywwQ0FBeUc7O0lBQ3pHLDJDQUE0RTs7SUFDNUUsOENBQXVFOztJQUN2RSw4Q0FBK0Y7O0lBQy9GLDRDQUEyRjs7SUFFM0YsaUNBQXdCOztJQUN4Qix5Q0FBa0U7O0lBQ2xFLG1DQUF3Qzs7SUFDeEMsdUNBQXVEOztJQUN2RCxvQ0FBOEI7O0lBQzlCLGtDQUEwQjs7SUFDMUIsdUNBQXFDOztJQUNyQywwQ0FBOEM7O0lBQzlDLDhDQUFvRDs7SUFDcEQsK0NBQW9DOztJQUNwQyw2Q0FBd0Q7O0lBQ3hELDRDQUF1RDs7SUFDdkQsMENBQTBDOztJQUMxQyw0Q0FBOEM7O0lBQzlDLHdDQUFrRDs7SUFDbEQsbUNBQW1COztJQUNuQixpREFBc0U7O0lBQ3RFLCtDQUFzRDs7SUFHdEQsMkNBQzRFOztJQUU1RSwwQ0FBMkU7O0lBYzNFLDBDQUFZOztJQUNaLDBDQUE2Qjs7SUFFN0IsZ0RBQTBEOztJQUMxRCxzQ0FBZTs7SUFDZix5Q0FBa0I7O0lBQ2xCLHdDQUFpQjs7SUFDakIsaURBQThDOztJQUM5Qyx5Q0FBK0I7O0lBQy9CLDhDQUFpQzs7SUFDakMsK0NBQStCOztJQUMvQiwrQ0FBd0I7O0lBQ3hCLHdDQUFnQjs7SUFDaEIsMkNBQWtCOztJQUNsQiw4Q0FBd0I7O0lBQ3hCLHFEQUEwQzs7SUFDMUMsNkNBQTBCOztJQUMxQix3Q0FBc0I7O0lBQ3RCLHlDQUF1Qjs7SUFNdkIsMENBQzhCOztJQWlCOUIsZ0RBV0M7O0lBRUQsbUNBT0M7O0lBRUQsNENBSUM7O0lBRUQsd0NBTUM7O0lBRUQsNkNBRUM7O0lBRUQsNkNBRUM7O0lBbURELDhDQUtDOztJQUVELDJDQUtDOztJQUVELDRDQVlDOzs7OztJQTdJVyw0Q0FBb0M7Ozs7O0lBQUUsaURBQWtDOzs7OztJQUFFLDBDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJ1dHRvbkNvbXBvbmVudCB9IGZyb20gJy4vLi4vLi4vYnV0dG9uL2J1dHRvbi5jb21wb25lbnQnO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLCBBZnRlclZpZXdJbml0LCBWaWV3RW5jYXBzdWxhdGlvbiwgQ29udGVudENoaWxkLCBUZW1wbGF0ZVJlZlxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ09NTUEsIEVOVEVSLCBUIH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2tleWNvZGVzJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlLCBNYXRBdXRvY29tcGxldGVUcmlnZ2VyIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGgsIGRlYm91bmNlVGltZSwgZGlzdGluY3RVbnRpbENoYW5nZWQsIHN3aXRjaE1hcCwgZmlsdGVyLCBjYXRjaEVycm9yLCBmaW5hbGl6ZSB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9va3VwU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSwgUm93U2VsZWN0aW9uVHlwZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4uLy4uLy4uL2hlbHBlcnMvZ3JpZC9oZWxwZXInO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRUFjdGlvbiBhcyBBY3Rpb24sIEVBY3Rpb24gfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1iYXNlbG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmVcclxufSlcclxuZXhwb3J0IGNsYXNzIEJhc2Vsb29rdXBDb21wb25lbnQ8VD4gaW1wbGVtZW50cyBPbkluaXQsIEFmdGVyVmlld0luaXQge1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaElucHV0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0OiBFbGVtZW50UmVmPEhUTUxJbnB1dEVsZW1lbnQ+O1xyXG4gIEBWaWV3Q2hpbGQoJ2lucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0MjogTWF0QXV0b2NvbXBsZXRlVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdhdXRvJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdEF1dG9jb21wbGV0ZTogTWF0QXV0b2NvbXBsZXRlO1xyXG4gIEBWaWV3Q2hpbGQoJ2xvb2t1cGZvcm1maWVsZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBsb29rdXBmb3JtZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnZ3JpZFRlbXBsYXRlMScsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBncmlkVGVtcGxhdGUxOiBFbGVtZW50UmVmO1xyXG5cclxuICBASW5wdXQoJ2lkJykgaWQ6IHN0cmluZztcclxuICBASW5wdXQoJ2xvb2t1cHR5cGUnKSBsb29rdXBUeXBlOiBFTG9va3VwVHlwZSA9IEVMb29rdXBUeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ21vZGUnKSBtb2RlOiBNb2RlID0gTW9kZS5TRUxFQ1Q7XHJcbiAgQElucHV0KCdncmlkbW9kZScpIGdyaWRNb2RlOiBHcmlkTW9kZSA9IEdyaWRNb2RlLk1PREFsO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgna2V5Jykga2V5OiBzdHJpbmc7XHJcbiAgQElucHV0KCdyZXF1aXJlZCcpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgnc291cmNlcmVxdWVzdCcpIGNvZGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlcmVxdWVzdCcpIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgY29kZUdyaWRTdGF0ZVJlcTogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdkZWZhdWx0dG9vbGJhcicpIGRlZmF1bHR0b29sYmFyOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoJ2N1c3RvbXRvb2xiYXInKSBjdXN0b210b29sYmFyOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCdjdXN0b21wYW5lbCcpIGN1c3RvbVBhbmVsID0gZmFsc2U7XHJcbiAgQElucHV0KCdvdmVycmlkZW1vZGFsJykgb3ZlcnJpZGVNb2RhbCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnZGlzcGxheWZuJykgZGlzcGxheUZuOiAoaW5wdXQ6IGFueSkgPT4gJyc7XHJcbiAgQElucHV0KCkgbm9kZSA9ICcnO1xyXG4gIEBJbnB1dCgnc2V0U2VsZWN0aW9uUmVzdWx0Jykgc2V0U2VsZWN0aW9uUmVzdWx0OiAoaW5wdXQ6IGFueSkgPT4gW3t9XTtcclxuICBASW5wdXQoJ2dyaWRzdGF0ZXJlcXVlc3QnKSBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuXHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPFQgfCBBcnJheTxUPj4gPSBuZXcgRXZlbnRFbWl0dGVyPFQgfCBBcnJheTxUPj4oKTtcclxuXHJcbiAgQE91dHB1dCgpIGxvb2t1cEV2ZW50OiBFdmVudEVtaXR0ZXI8RUFjdGlvbj4gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnNldFJlc3VsdCh2YWwpO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICByZXN1bHRWYWx1ZTtcclxuICBASW5wdXQoKSBpc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG5cclxuICBAT3V0cHV0KCkgaXNQYW5lbE9wZW5DaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgdmlzaWJsZSA9IHRydWU7XHJcbiAgc2VsZWN0YWJsZSA9IHRydWU7XHJcbiAgcmVtb3ZhYmxlID0gdHJ1ZTtcclxuICBzZXBhcmF0b3JLZXlzQ29kZXM6IG51bWJlcltdID0gW0VOVEVSLCBDT01NQV07XHJcbiAgbG9va3VwQ3RybCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIGZpbHRlcmVkT3B0aW9uczogT2JzZXJ2YWJsZTxUW10+O1xyXG4gIGxvb2t1cFR5cGVWYWx1ZXMgPSBFTG9va3VwVHlwZTtcclxuICBsb29rdXBNb2RlVmFsdWVzID0gTW9kZTtcclxuICBjaGlwd2lkdGggPSAyNzI7XHJcbiAgZGlzcGxheVZhbHVlID0gJyc7XHJcbiAgaGlkZVRlbXBsYXRlQm94ID0gZmFsc2U7XHJcbiAgUm93U2VsZWN0aW9uVHlwZVZhbHVlcyA9IFJvd1NlbGVjdGlvblR5cGU7XHJcbiAgZ3JpZE1vZGVWYWx1ZXMgPSBHcmlkTW9kZTtcclxuICBjYWxjUmlnaHQgPSB1bmRlZmluZWQ7XHJcbiAgY2FsY0JvdHRvbSA9IHVuZGVmaW5lZDtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBsb29rdXBTZXJ2aWNlOiBMb29rdXBTZXJ2aWNlLCBwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogSGVscGVyLCBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSkge1xyXG4gICAgY29uc29sZS5sb2coJ3RoaXMudHlwZScsIHRoaXMubG9va3VwVHlwZSk7XHJcbiAgfVxyXG5cclxuICBAQ29udGVudENoaWxkKFRlbXBsYXRlUmVmLCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHRlbXBsYXRlUmVmOiBUZW1wbGF0ZVJlZjxhbnk+O1xyXG5cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuU0lOR0xFKSB7XHJcbiAgICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNvbmZpZ3VyZUZpbHRlcmVkT3B0aW9ucygpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5PTkxPQUQpO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gdGhpcy5sb29rdXBUeXBlVmFsdWVzLlNJTkdMRSkge1xyXG4gICAgICB0aGlzLmNhbGNXaWR0aCgpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50UmVzcG9uc2UgPSAoZXYpID0+IHtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIHRoaXMuc2V0UmVzdWx0KGV2LmRhdGEpO1xyXG4gICAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuID0gIXRoaXMuaXNQYW5lbE9wZW47XHJcbiAgICAgICAgYnJlYWs7XHJcblxyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlbiA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmlzUGFuZWxPcGVuID0gIXRoaXMuaXNQYW5lbE9wZW47XHJcbiAgICAgIHRoaXMuY2FsY0dyaWRXaWR0aCgpO1xyXG4gICAgfSwgMCk7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLlBBTkVMT1BFTik7XHJcbiAgfVxyXG5cclxuICBvcGVuUGFuZWxMaXN0ID0gKGV2ZW50KSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5zZWFyY2hJbnB1dDIub3BlblBhbmVsKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIGNhbGNXaWR0aCA9ICgpID0+IHtcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcmFkaXhcclxuICAgIGlmICh0aGlzLmxvb2t1cGZvcm1maWVsZCAmJiB0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50ICYmIHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGgpIHtcclxuICAgICAgdGhpcy5jaGlwd2lkdGggPSAodGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aCAtIDQyKTtcclxuICAgIH1cclxuICAgIC8vIGNvbnNvbGUubG9nKHRoaXMubXlEaXYubmF0aXZlRWxlbWVudC5pbm5lckhUTUwpO1xyXG4gIH1cclxuXHJcbiAgY2hpcG1vdXNlRW50ZXIgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnJlbW92YWJsZSA9IHRydWU7XHJcbiAgfVxyXG5cclxuICBjaGlwbW91c2VMZWF2ZSA9ICgpID0+IHtcclxuICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgdGhpcy5yZXN1bHQucHVzaCh2YWx1ZS50cmltKCkpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlKGNvZGU6IGFueSk6IHZvaWQge1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuTVVMVEk6XHJcbiAgICAgICAgY29uc3QgaW5kZXggPSB0aGlzLnJlc3VsdC5pbmRleE9mKGNvZGUpO1xyXG4gICAgICAgIGlmIChpbmRleCA+PSAwKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdC5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0gdHlwZW9mIChUKTtcclxuICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLlJFTU9WRSk7XHJcbiAgfVxyXG5cclxuICBzZWxlY3RlZChldmVudDogTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5yZXN1bHQgPSAoZXZlbnQub3B0aW9uLnZhbHVlIGFzIFQpO1xyXG4gICAgdGhpcy5zZWFyY2hJbnB1dC5uYXRpdmVFbGVtZW50LnZhbHVlID0gJyc7XHJcbiAgICB0aGlzLmxvb2t1cEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IHRydWU7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgfVxyXG5cclxuICBwYW5lbE9wZW4oKTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMuaXNQYW5lbE9wZW4gPSB0cnVlO1xyXG4gICAgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgcGFuZWxDbG9zZSgpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgbG9va3VwRGlzcGxheUZuID0gKGl0ZW06IFQpID0+IHtcclxuICAgIGlmICh0aGlzLmRpc3BsYXlGbikge1xyXG4gICAgICB0aGlzLmRpc3BsYXlWYWx1ZSA9IHRoaXMuZGlzcGxheUZuKGl0ZW0pO1xyXG4gICAgICByZXR1cm4gdGhpcy5kaXNwbGF5VmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByb3dTZWxlY3Rpb24gPSAoKSA9PiB7XHJcbiAgICBjb25zdCBzZWxlY3RlZFJvd3MgPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzLnRvSlMoKTtcclxuICAgIHRoaXMucmVzdWx0ID0gc2VsZWN0ZWRSb3dzO1xyXG4gICAgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgY2FsY0dyaWRXaWR0aCA9ICgpID0+IHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICBpZiAodGhpcy5ncmlkVGVtcGxhdGUxICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50ICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldExlZnQpIHtcclxuICAgICAgICB0aGlzLmNhbGNSaWdodCA9ICh3aW5kb3cuaW5uZXJXaWR0aCAtIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldExlZnQpIDwgODUwID9cclxuICAgICAgICAgIDAgOiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0O1xyXG4gICAgICB9XHJcbiAgICAgIGlmICh0aGlzLmdyaWRUZW1wbGF0ZTEgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0VG9wKSB7XHJcbiAgICAgICAgdGhpcy5jYWxjQm90dG9tID0gKHdpbmRvdy5pbm5lckhlaWdodCkgLSAodGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0VG9wKSA8IDI1MCA/XHJcbiAgICAgICAgICAnMTUwcHgnIDogdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0VG9wICsgJ3B4JztcclxuICAgICAgfVxyXG5cclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBfZmlsdGVyKHZhbDogc3RyaW5nKTogT2JzZXJ2YWJsZTxUW10+IHtcclxuICAgIHJldHVybiB0aGlzLmxvb2t1cFNlcnZpY2UuZ2V0RGF0YSh0aGlzLmNvZGVSZXF1ZXN0KVxyXG4gICAgICAucGlwZShcclxuICAgICAgICBtYXAocmVzcG9uc2UgPT4gcmVzcG9uc2UubGlzdC5maWx0ZXIob3B0aW9uID0+IHtcclxuICAgICAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlGbihvcHRpb24pO1xyXG4gICAgICAgIH0pKVxyXG4gICAgICApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRSZXN1bHQodmFsKSB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSkge1xyXG4gICAgICBpZiAoIXRoaXMucmVzdWx0VmFsdWUpIHtcclxuICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gW107XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGlmICh0aGlzLnNldFNlbGVjdGlvblJlc3VsdCkge1xyXG4gICAgICBsZXQgdXBkYXRlZEVsZW1lbnQ6IEFycmF5PGFueT4gPSB0aGlzLnNldFNlbGVjdGlvblJlc3VsdCh2YWwpO1xyXG4gICAgICB1cGRhdGVkRWxlbWVudC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaChlbGVtZW50KTtcclxuICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbihlbGVtZW50KTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgICBjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG4gICAgICAgICAgaWYgKHZhbCAmJiB2YWwuY29uc3RydWN0b3IgPT09IEFycmF5KSB7XHJcbiAgICAgICAgICAgIHZhbC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQpKTtcclxuICAgICAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgfHwgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApIHtcclxuICAgICAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+IHguaWQgPT09IHZhbC5pZCk7XHJcbiAgICAgICAgICAgIGlmICghZmlsdGVyZWRWYWx1ZSkge1xyXG4gICAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaCh2YWwpO1xyXG4gICAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHZhbCk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odmFsKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNvbmZpZ3VyZUZpbHRlcmVkT3B0aW9ucygpIHtcclxuXHJcbiAgICBpZiAodGhpcy5tb2RlID09PSBNb2RlLlNFTEVDVCkge1xyXG4gICAgICB0aGlzLmZpbHRlcmVkT3B0aW9ucyA9IHRoaXMuX2ZpbHRlcignJyk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmZpbHRlcmVkT3B0aW9ucyA9IHRoaXMubG9va3VwQ3RybC52YWx1ZUNoYW5nZXMucGlwZShcclxuICAgICAgICBkZWJvdW5jZVRpbWUoNDAwKSxcclxuICAgICAgICBkaXN0aW5jdFVudGlsQ2hhbmdlZCgpLFxyXG4gICAgICAgIHN3aXRjaE1hcCgodmFsdWUpID0+IHtcclxuICAgICAgICAgIHJldHVybiB0aGlzLl9maWx0ZXIodmFsdWUgfHwgJycpO1xyXG4gICAgICAgIH0pLFxyXG4gICAgICAgIGZpbmFsaXplKCgpID0+IHsgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5PTlJFQURZKTsgfSlcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbiJdfQ==